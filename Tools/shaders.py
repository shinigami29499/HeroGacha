"""Compiles our shaders with the compiler of Windows, every pass, against the real files of the pipeline and without opening Unity.
Usage: python Tools/shaders.py [name ...]   without names: all under Assets/Game. Says for every pass whether it compiles and how many instructions it has."""
import ctypes, glob, os, re, sys
from concurrent.futures import ProcessPoolExecutor
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
PACK = 'C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Data/Resources/PackageManager/BuiltInPackages/'
HEAD = '#define SHADER_API_D3D11 1\n#define SHADER_TARGET 45\n#define UNITY_COMPILER_FXC 1\n#define UNITY_VERSION 60006007\n#define SHADER_AVAILABLE_COMPUTE 1\n#define UNITY_UV_STARTS_AT_TOP 1\n#define UNITY_REVERSED_Z 1\n#define UNITY_NEAR_CLIP_VALUE 1.0\n#define UNITY_RAW_FAR_CLIP_VALUE 0.0\n#define FOG_LINEAR 1\n'

def expand(text, here, seen):
    out = []
    for line in text.replace('\r', '').split('\n'):
        m = re.match(r'\s*#\s*include(?:_with_pragmas)?\s*"([^"]+)"', line)
        if not m:
            if not re.match(r'\s*#\s*pragma', line): out.append(re.sub(r'^(\s*#\s*define\s+\w+)\(\s*\)', r'\1(_none)', line))          # this compiler knows no macro without a parameter
            continue
        want = m[1]; path = PACK + want[9:] if want.startswith('Packages/') else os.path.join(here, want)
        if not os.path.exists(path): path = PACK + '../../CGIncludes/' + want
        path = os.path.normpath(path)
        if path in seen: continue
        if not os.path.exists(path): out.append(f'// not found: {want}'); continue
        seen.add(path); out.append(expand(open(path, encoding='utf-8-sig').read(), os.path.dirname(path), seen))
    return '\n'.join(out)

def text_of(blob):
    table = ctypes.cast(ctypes.cast(blob, ctypes.POINTER(ctypes.c_void_p))[0], ctypes.POINTER(ctypes.c_void_p))
    at = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.c_void_p)(table[3])(blob); n = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.c_void_p)(table[4])(blob); return ctypes.string_at(at, n)

def check(path):
    d3d = ctypes.WinDLL('d3dcompiler_47.dll'); s = open(path, encoding='utf-8-sig').read(); said, bad = [], 0; name = os.path.basename(path)
    shared = '\n'.join(re.findall(r'HLSLINCLUDE(.*?)ENDHLSL', s, re.S))
    for k, code in enumerate(re.findall(r'HLSLPROGRAM(.*?)ENDHLSL', s, re.S)):
        for stage, kind in (('vertex', b'vs_5_0'), ('fragment', b'ps_5_0')):
            entry = re.search(r'#pragma\s+' + stage + r'\s+(\w+)', code)
            if not entry: continue
            whole = HEAD + f'#define SHADER_STAGE_{stage.upper()} 1\n' + expand(shared + code, os.path.dirname(path), set())
            whole = whole.encode(); out, err = ctypes.c_void_p(), ctypes.c_void_p()
            h = d3d.D3DCompile(whole, ctypes.c_size_t(len(whole)), None, None, None, entry[1].encode(), kind, 0x1000, 0, ctypes.byref(out), ctypes.byref(err))
            if h != 0: bad += 1; said.append(f'WRONG {name} pass {k} {stage}: ' + ' | '.join(l for l in text_of(err).decode().split('\n') if 'error' in l)[:700]); continue
            asm = ctypes.c_void_p(); raw = text_of(out); d3d.D3DDisassemble(raw, ctypes.c_size_t(len(raw)), 0, None, ctypes.byref(asm)); n = re.search(r'Approximately (\d+)', text_of(asm).decode()); said.append(f'ok {name} pass {k} {stage}: {n[1]}')
    return said, bad

if __name__ == '__main__':
    files = [f for f in glob.glob('Assets/Game/**/*.shader', recursive=True) if not sys.argv[1:] or os.path.basename(f)[:-7] in sys.argv[1:]]; wrong = 0
    with ProcessPoolExecutor(6) as pool:
        for said, bad in pool.map(check, files): wrong += bad; print('\n'.join(said))
    print(f'{len(files)} shaders, {wrong} WRONG'); sys.exit(wrong > 0)
