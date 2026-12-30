"""One silent watch over free memory and credit, for any tool (Claude, Codex, ...). No model runs, so it costs nothing.

    python -I .claude/scripts/watch.py start --tool claude|codex [--credit 15] [--limit 5h|week|both] [--ram 3]
    python -I .claude/scripts/watch.py status     what it reads now, and any warning
    python -I .claude/scripts/watch.py wait       ends at the next warning: run it in the background
    python -I .claude/scripts/watch.py stop

"start" leaves a hidden program running that outlives the chat's command. It says nothing until something is low:
available physical memory or commit headroom at or under --ram GiB (three minutes in a row), or credit left at or under --credit percent of the
limit of --tool named by --limit (both: the fuller one), as Orca reports them (Orca has to be open). Then it keeps the warning for "status" and "wait"
and shows one silent Windows notification. It stops no program. It ends by itself after a day. Windows.
"""
import ctypes, hashlib, json, os, shutil, subprocess, sys, tempfile, time

HERE = os.path.dirname(os.path.abspath(__file__))
NO_WINDOW = 0x08000000
DETACHED, NEW_GROUP, BREAKAWAY = 0x00000008, 0x00000200, 0x01000000


def folder():
    """One place for every checkout of a project, so a worktree sees the same watch."""
    out = subprocess.run(['git', '-C', HERE, 'rev-parse', '--path-format=absolute', '--git-common-dir'],
                         capture_output=True, text=True, creationflags=NO_WINDOW).stdout.strip() or HERE
    path = os.path.join(tempfile.gettempdir(), 'agent-watch-' + hashlib.sha1(out.lower().encode()).hexdigest()[:10])
    os.makedirs(path, exist_ok=True)
    return path


STATE = os.path.join(folder(), 'state.json')


def load():
    try:
        with open(STATE, encoding='utf-8') as f:
            return json.load(f)
    except (OSError, ValueError):
        return {}


def save(state):
    with open(STATE + '.new', 'w', encoding='utf-8') as f:
        json.dump(state, f)
    os.replace(STATE + '.new', STATE)


def alive(state):
    """Running means it wrote a sign of life lately: a process number alone can be another program's by now."""
    return bool(state.get('pid')) and time.time() - state.get('beat', 0) < 200


class Memory(ctypes.Structure):
    _fields_ = [('length', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [
        (name, ctypes.c_ulonglong) for name in ('total', 'available', 'commit_total', 'commit_available', 'virtual', 'virtual_free', 'extended')]


def memory():
    m = Memory()
    m.length = ctypes.sizeof(m)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m)):
        raise OSError('the memory cannot be read')
    return m.available / 2**30, m.commit_available / 2**30


def memory_text(available, commit, floor):
    return f"{available:.1f} GiB RAM available, {commit:.1f} GiB commit headroom (floor {floor:g} GiB)"


LIMITS = {'5h': ('session',), 'week': ('weekly',), 'both': ('session', 'weekly')}


def credit(tool, window):
    """Percent left of the watched limit of the tool (of two, the fuller one). Only numbers are kept: the same answer holds account names."""
    orca = os.environ.get('ORCA_CLI_COMMAND') or shutil.which('orca')
    out = subprocess.run([orca, 'account', 'list', '--json'], capture_output=True, timeout=90, creationflags=NO_WINDOW).stdout
    limits = json.loads(out.decode('utf-8'))['result']['rateLimits'][tool]
    if time.time() * 1000 - limits['updatedAt'] > 30 * 60 * 1000:
        raise ValueError('old reading')
    return 100 - max(limits[name]['usedPercent'] for name in LIMITS[window] if limits.get(name))


def named(state):
    return {'5h': ' of the 5-hour limit', 'week': ' of the week'}.get(state.get('window'), '')


def notify(text):
    script = ("$null=[Windows.UI.Notifications.ToastNotificationManager,Windows.UI.Notifications,ContentType=WindowsRuntime];"
              "$null=[Windows.Data.Xml.Dom.XmlDocument,Windows.Data.Xml.Dom.XmlDocument,ContentType=WindowsRuntime];"
              "$t=[Security.SecurityElement]::Escape($env:WATCH_TEXT);$x=New-Object Windows.Data.Xml.Dom.XmlDocument;"
              "$x.LoadXml(\"<toast><visual><binding template='ToastGeneric'><text>Agent watch</text><text>$t</text></binding></visual><audio silent='true'/></toast>\");"
              "[Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier('{1AC14E77-02E7-4E5D-B744-2EB1AE5198B7}\\WindowsPowerShell\\v1.0\\powershell.exe').Show([Windows.UI.Notifications.ToastNotification]::new($x))")
    subprocess.run(['powershell', '-NoProfile', '-NonInteractive', '-Command', script], capture_output=True, timeout=60,
                   env=dict(os.environ, WATCH_TEXT=text), creationflags=NO_WINDOW)


def run():
    state = load()
    me, started, low, next_credit = state['token'], time.time(), 0, 0
    while time.time() - started < 24 * 3600:
        state = load()
        if state.get('token') != me:
            return                                  # stopped, or another one has taken over
        state['pid'], state['beat'] = os.getpid(), time.time()
        warnings = state.setdefault('warnings', {})
        new = []
        try:
            available, commit = memory()
            floor = state['ram_floor']
            headroom = min(available, commit)
            low = low + 1 if headroom <= floor else 0
            if low >= 3 and 'ram' not in warnings:
                warnings['ram'] = f"LOW MEMORY: {memory_text(available, commit, floor)}. Close idle sessions; start nothing heavy."
                new.append(warnings['ram'])
            elif headroom > floor + 1:
                warnings.pop('ram', None)
        except OSError:
            low = 0
        if time.time() >= next_credit:
            next_credit = time.time() + 300
            try:
                state['credit'] = credit(state['tool'], state.get('window', 'both'))
                if state['credit'] <= state['credit_floor'] and 'credit' not in warnings:
                    warnings['credit'] = f"CREDIT CRITICAL: {state['credit']:.0f}% of {state['tool']} left{named(state)} (floor {state['credit_floor']:g}). Wrap up now."
                    new.append(warnings['credit'])
                elif state['credit'] > state['credit_floor'] + 5:
                    warnings.pop('credit', None)
            except Exception:
                state['credit'] = None
        if load().get('token') != me:
            return
        save(state)
        for text in new:
            try:
                notify(text)
            except Exception:
                pass
        time.sleep(60)


def report(state):
    if not alive(state):
        return 'No watch is running.'
    left = 'not readable (Orca closed, or no figures for this tool)' if state.get('credit') is None else f"{state['credit']:.0f}% left"
    floor = state['ram_floor']
    try:
        available, commit = memory()
        ram = memory_text(available, commit, floor)
        if min(available, commit) <= floor:
            ram = 'LOW MEMORY: ' + ram
    except OSError as error:
        ram = f"RAM status unavailable: {error}"
    line = f"Watching: {ram}; {state['tool']} credit {left}{named(state)} (floor {state['credit_floor']:g})."
    return ' '.join([line] + [message for key, message in state.get('warnings', {}).items() if key != 'ram'])


def option(name, fallback):
    return sys.argv[sys.argv.index(name) + 1] if name in sys.argv else fallback


def main():
    command = sys.argv[1] if len(sys.argv) > 1 else 'status'
    state = load()
    if command == '_run':
        run()
    elif command == 'start':
        wanted = {'tool': option('--tool', 'claude'), 'credit_floor': float(option('--credit', 15)), 'ram_floor': float(option('--ram', 3)),
                  'window': option('--limit', 'both')}
        if wanted['window'] not in LIMITS:
            sys.exit('--limit takes 5h, week or both')
        if not (alive(state) and all(state.get(k) == v for k, v in wanted.items())):
            save(dict(wanted, token=f'{os.getpid()}-{time.time()}', warnings={}))
            python = os.path.join(os.path.dirname(sys.executable), 'pythonw.exe')
            args = [python if os.path.exists(python) else sys.executable, '-I', os.path.abspath(__file__), '_run']
            quiet = dict(stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, close_fds=True)
            try:
                subprocess.Popen(args, creationflags=DETACHED | NEW_GROUP | BREAKAWAY, **quiet)
            except OSError:                         # the tool's process group does not allow leaving it
                subprocess.Popen(args, creationflags=DETACHED | NEW_GROUP, **quiet)
            for _ in range(60):
                time.sleep(1)
                if alive(load()) and 'credit' in load():
                    break
        print(report(load()))
    elif command == 'status':
        print(report(state))
    elif command == 'wait':
        seen = set()
        while alive(load()):
            warnings = load().get('warnings', {})
            if set(warnings) - seen:
                print(' '.join(warnings.values()))
                return
            time.sleep(30)
        print('The watch has stopped. Start it again.')
    elif command == 'stop':
        save({})
        print('The watch is stopped.')
    else:
        print(__doc__)


if __name__ == '__main__':
    main()
