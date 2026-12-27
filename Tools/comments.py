"""Finds code that a // comment in the middle of a line has switched off. Prints nothing if all is well. Run it from the project folder."""
import re, glob

def comment(line):
    text = False; i = 0
    while i < len(line) - 1:
        if text and line[i] == '\\': i += 2; continue
        if line[i] == '"': text = not text
        if not text and line[i:i + 2] == '//': return line[i:]
        i += 1
    return ''

for f in sorted(glob.glob('Assets/Game/*.cs') + glob.glob('Assets/UI/*.cs') + glob.glob('Assets/Editor/*.cs')):
    for n, line in enumerate(open(f, encoding='utf8'), 1):
        if line.strip().startswith('//'): continue
        c = comment(line.rstrip())
        if re.search(r'\b(if|for|foreach|while) \(.*[;{]|\w\([^()]*(\([^()]*\)[^()]*)*\);|\w = [^;]+;\s*$|\}\s*$', c): print(f'{f}:{n}: {c[:200]}')
