# Reads PixelFont.cs and writes glyphs.js: the game's 5x7 pixel font as data for the HTML mockups.
import re, sys, json
src = open(sys.argv[1], encoding='utf-8').read()
glyphs = {}
for m in re.finditer(r"""Add\('(\\u[0-9A-Fa-f]{4}|\\'|[^'])',\s*((?:"[.#]+",?\s*)+)\)""", src):
    sym = m.group(1)
    if sym == "\\'":
        sym = "'"
    elif sym.startswith('\\u'):
        sym = chr(int(sym[2:], 16))
    rows = re.findall(r'"([.#]+)"', m.group(2))
    cols = [x for x in range(5) if any(x < len(r) and r[x] == '#' for r in rows)]
    a, b = (cols[0], cols[-1]) if cols else (0, 0)
    glyphs[sym] = [r[a:b + 1].ljust(b - a + 1, '.') for r in rows]
marks = {}
for m in re.finditer(r"\{\s*'\\u([0-9A-Fa-f]{4})',\s*new\[\]\s*\{([^}]*)\}\s*\}", src):
    marks[chr(int(m.group(1), 16))] = re.findall(r'"([.#]+)"', m.group(2))
open(sys.argv[2], 'w', encoding='utf-8').write(
    '// Generated from Assets/_Project/Scripts/UI/Common/PixelFont.cs by make_glyphs.py. Do not edit.\n'
    'const GLYPHS = ' + json.dumps(glyphs, ensure_ascii=False) + ';\n'
    'const ABOVE_MARKS = ' + json.dumps(marks, ensure_ascii=False) + ';\n')
print(len(glyphs), 'glyphs', len(marks), 'marks')
