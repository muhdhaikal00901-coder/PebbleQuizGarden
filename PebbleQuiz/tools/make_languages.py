#!/usr/bin/env python3
"""Turns tools/translations/*.txt into the game's question files, language files and lettering.

You only need this after changing Thai, Chinese, Hindi or Tamil text, or adding a language.
Run:  pip install fonttools uharfbuzz pythainlp
      python tools/make_languages.py

Translation lines follow the order of data/en/<topic>.txt:
  question | fun fact                                  when the answers are pictures or numbers
  question | right | wrong | wrong | wrong | fun fact  when the answers are words
"""
import glob, os, re, struct
import uharfbuzz as hb
from fontTools.ttLib import TTFont
from fontTools.pens.recordingPen import DecomposingRecordingPen

os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
TOPICS = ['animals', 'shapes', 'space', 'body', 'food']     # "words" teaches English, so it stays in English
LANGS = ['en', 'ms', 'id', 'zh', 'th', 'hi', 'ta']
THAI, HINDI, TAMIL = r'\u0E00-\u0E7F', r'\u0900-\u097F\u200C\u200D', r'\u0B80-\u0BFF'
SCRIPTS = [('thai', THAI, 1.0), ('hindi', HINDI, 1.06), ('tamil', TAMIL, 0.90)]
ZWSP = '\u200b'     # marks where a line may break in Thai, which has no spaces between words

def is_number(s): return re.fullmatch(r'[\d,]+', s)

def thai_breaks(s):
    from pythainlp.tokenize import word_tokenize
    s = s.replace(' ๆ', '\u00a0ๆ')
    return re.sub('[' + THAI + ']+', lambda m: ZWSP.join(word_tokenize(m.group(), engine='newmm')), s)

def read_translation(lang):
    parts, cur = {}, None
    for line in open(f'tools/translations/{lang}.txt', encoding='utf-8'):
        line = line.rstrip('\n')
        m = re.fullmatch(r'\[(\w+)\]', line)
        if m: cur = m.group(1); parts[cur] = []
        elif line.strip(): parts.setdefault(cur or 'ui', []).append(line)
    return parts

for lang in LANGS:
    parts = read_translation(lang)
    fix = thai_breaks if lang == 'th' else (lambda s: s)
    open(f'lang/{lang}.txt', 'w', encoding='utf-8').write('\n'.join(fix(l) if not l.startswith('name=') else l for l in parts['ui']) + '\n')
    if lang == 'en': continue
    os.makedirs(f'data/{lang}', exist_ok=True)
    for t in TOPICS:
        en = [l.rstrip('\n').split('|') for l in open(f'data/en/{t}.txt', encoding='utf-8') if l[0] != '#' and l.strip()]
        assert len(en) == len(parts[t]), f'{lang} {t}: {len(parts[t])} lines, English has {len(en)}'
        out = ['# level|question|picture (or -)|right answer|wrong|wrong|wrong|fun fact']
        for e, line in zip(en, parts[t]):
            p = fix(line).split('|')
            same = e[3][0] == ':' or all(is_number(x) for x in e[3:7])
            assert len(p) == (2 if same else 6), f'{lang} {t}: {line}'
            out.append('|'.join([e[0], p[0], e[2]] + (e[3:7] if same else p[1:5]) + [p[-1]]))
        open(f'data/{lang}/{t}.txt', 'w', encoding='utf-8').write('\n'.join(out) + '\n')

# ---- English text for Google Translate ----
# Some English lines translate badly (a "puppy" is just "baby dog" in many languages), so these replace them.
SWAP = {
 'What is a baby dog called?': 'What does a dog use most to find things?|Its nose|Its tail|Its claws|Its teeth|Dogs can smell much better than people.',
 'What is a baby cat called?': 'What helps a cat to feel its way in the dark?|Its whiskers|Its tail|Its claws|Its teeth|Whiskers tell a cat if a gap is wide enough.',
 'What is a baby cow called?': 'What do cows eat most?|Grass|Meat|Fish|Eggs|Cows chew their food again and again.',
 'What is a group of lions called?': 'Which lion has a big mane?|The male lion|The female lion|The baby lion|Every lion|Lions live in big family groups.',
 'What is a group of fish swimming together called?': 'What covers the body of a fish?|Scales|Feathers|Wool|Hair|Scales protect the fish like armour.',
 'What is a dried plum called?': 'Which plant can sugar be made from?|Sugar cane|Bamboo|Chilli|Spinach|Sugar can also be made from sugar beet.',
 'What do we call the first meal of the day?': 'What do we call the first meal of the day?|Breakfast|Lunch|Dinner|Supper|Breakfast gives you energy to start the day.',
}
UI_SWAP = {'title1': 'Pebble', 'leave.note': 'The snail will wait for you here.', 'play': 'Start game', 'again': 'Play again', 'words': 'English words', 'sums': 'Arithmetic',
 'shapes': 'Colours and shapes', 'space': 'Space and sky', 'lv3': 'Flower', 'of': '{0} / {1}', 'row': '{0} correct in a row', 'run': 'Most correct in a row: {0}',
 'kind': 'Good try!|Almost!|Not quite right!', 'say': 'plus|minus|times|divided by|equals|how much', 'n.count': '{0}', 'stay': 'Stay here', 'leave': 'Leave the game',
 'things': '|'.join(f'How many {x} can you see?' for x in ['apples', 'ladybirds', 'strawberries', 'stars', 'fish', 'ducks', 'balloons', 'cookies'])}
KEEP = {'name', 'title1', 'of', 'n.count'}      # never translated
os.makedirs('data/google', exist_ok=True)
ui = [l.rstrip('\n').split('=', 1) for l in open('lang/en.txt', encoding='utf-8') if l.strip()]
ui = [(k, UI_SWAP.get(k, v)) for k, v in ui]
open('data/google/ui.txt', 'w', encoding='utf-8').write('\n'.join(f'{k}={v}' for k, v in ui) + '\n')
texts = [p for k, v in ui if k not in KEEP for p in v.split('|')]
for t in TOPICS:
    out = []
    for l in open(f'data/en/{t}.txt', encoding='utf-8'):
        if l[0] == '#' or not l.strip(): continue
        p = l.rstrip('\n').split('|')
        if p[1] in SWAP: n = SWAP[p[1]].split('|'); p = [p[0], n[0], p[2]] + n[1:]
        out.append('|'.join(p)); texts += [x for x in [p[1]] + p[3:8] if x[0] != ':' and not is_number(x)]
    open(f'data/google/{t}.txt', 'w', encoding='utf-8').write('\n'.join(out) + '\n')
texts = list(dict.fromkeys(texts))
import json, zlib
version = format(zlib.crc32('\n'.join(texts).encode()), '08x')
open('data/google/texts.txt', 'w', encoding='utf-8').write(version + '\n' + '\n'.join(texts) + '\n')
codes = re.findall(r'new Info\("([\w-]+)"', open('src/Lang.cs', encoding='utf-8').read())
gs_file = open('tools/Code.template.gs', encoding='utf-8').read().replace('/*VERSION*/', json.dumps(version)).replace('/*LANGUAGES*/', json.dumps([{'zh': 'zh-CN'}.get(c, c) for c in codes if c != 'en']))
open('google-translate/Code.gs', 'w', encoding='utf-8').write(gs_file.replace('/*TEXTS*/', json.dumps(texts, ensure_ascii=False, indent=1)))
print(len(texts), 'texts for Google,', sum(map(len, texts)), 'characters')

# ---- lettering ----
text = ''.join(open(f, encoding='utf-8').read() for f in glob.glob('data/*/*.txt') + glob.glob('lang/*.txt'))

def outline(font, glyphs, name, scale):
    pen = DecomposingRecordingPen(glyphs); glyphs[name].draw(pen)
    k = scale * 1000 / font['head'].unitsPerEm
    pts, cur = [], None
    for op, a in pen.value:
        if op == 'moveTo': pts.append((*a[0], 0)); cur = a[0]
        elif op == 'lineTo': pts.append((*a[0], 1)); cur = a[0]
        elif op == 'curveTo': pts += [(*p, 3) for p in a]; cur = a[-1]
        elif op == 'qCurveTo':
            off = a[:-1]; last = a[-1]
            if last is None:    # a curve with no fixed point
                off = a[:-1]; start = ((off[-1][0] + off[0][0]) / 2, (off[-1][1] + off[0][1]) / 2); pts.append((*start, 0)); cur = last = start
            for i, q in enumerate(off):
                e = last if i == len(off) - 1 else ((q[0] + off[i + 1][0]) / 2, (q[1] + off[i + 1][1]) / 2)
                pts += [(cur[0] + 2 / 3 * (q[0] - cur[0]), cur[1] + 2 / 3 * (q[1] - cur[1]), 3), (e[0] + 2 / 3 * (q[0] - e[0]), e[1] + 2 / 3 * (q[1] - e[1]), 3), (*e, 3)]; cur = e
        elif op == 'closePath' and pts: x, y, t = pts[-1]; pts[-1] = (x, y, t | 128)
    b = struct.pack('<hH', round(glyphs[name].width * k), len(pts))
    return b + b''.join(struct.pack('<hhB', round(x * k), round(y * k), t) for x, y, t in pts)

shapes, letters, runs = [], {}, {}
latin = TTFont('tools/fonts/latin.ttf'); gs, cm = latin.getGlyphSet(), latin.getBestCmap()
for c in sorted(cm):
    if 32 <= c < 0x3000 and c != 0xAD: letters[c] = len(shapes); shapes.append(outline(latin, gs, cm[c], 1))
for extra in ['latin-ext', 'vietnamese', 'latin-ext2']:     # accents for Google Translate languages such as Vietnamese and Polish
    f = TTFont(f'tools/fonts/{extra}.ttf'); gs, cm = f.getGlyphSet(), f.getBestCmap()
    for c in sorted(cm):
        if 0x100 <= c < 0x2000 and c not in letters and not 0x300 <= c < 0x370: letters[c] = len(shapes); shapes.append(outline(f, gs, cm[c], 1))
cn = TTFont('tools/fonts/chinese.ttf'); gs, cm = cn.getGlyphSet(), cn.getBestCmap()
for c in sorted({ord(ch) for ch in text if ord(ch) >= 0x2E80}):
    assert c in cm, f'Chinese font has no {chr(c)}'
    letters[c] = len(shapes); shapes.append(outline(cn, gs, cm[c], .94))
for name, chars, scale in SCRIPTS:
    path = f'tools/fonts/{name}.ttf'
    f = TTFont(path); gs, order = f.getGlyphSet(), f.getGlyphOrder()
    font = hb.Font(hb.Face(hb.Blob.from_file_path(path))); k = scale * 1000 / f['head'].unitsPerEm
    used = {}
    for run in sorted(set(re.findall('[' + chars + ']+', text))):
        buf = hb.Buffer(); buf.add_str(run); buf.guess_segment_properties(); hb.shape(font, buf)
        items = []
        for info, pos in zip(buf.glyph_infos, buf.glyph_positions):
            assert info.codepoint, f'{name} font cannot write {run}'
            if info.codepoint not in used: used[info.codepoint] = len(shapes); shapes.append(outline(f, gs, order[info.codepoint], scale))
            items.append((used[info.codepoint], round(pos.x_offset * k), round(pos.y_offset * k), round(pos.x_advance * k)))
        runs[run] = items
with open('assets/letters.bin', 'wb') as o:
    o.write(struct.pack('<H', len(shapes))); o.write(b''.join(shapes))
    o.write(struct.pack('<H', len(letters)));
    for c, i in letters.items(): o.write(struct.pack('<HH', c, i))
    o.write(struct.pack('<H', len(runs)))
    for r, items in runs.items():
        u = r.encode('utf-16-le'); o.write(struct.pack('<BB', len(u) // 2, len(items)) + u)
        for it in items: o.write(struct.pack('<Hhhh', *it))
print(len(shapes), 'shapes,', len(letters), 'letters,', len(runs), 'joined words,', os.path.getsize('assets/letters.bin') // 1024, 'KB')

# ---- lists of files for the two ways to build ----
def esc(p): return p.replace('/', '\\')
res = [('assets/letters.bin', 'letters.bin'), ('assets/game.ico', 'game.ico')]
res += [(f, 'data.' + f[5:].replace(os.sep, '.').replace('/', '.')) for f in sorted(glob.glob('data/*/*.txt'))]
res += [(f, 'lang.' + os.path.basename(f)) for f in sorted(glob.glob('lang/*.txt'))]
res += [(f, 'icon.' + os.path.basename(f)) for f in sorted(glob.glob('assets/icons/*.png'))]
res = [(f.replace(os.sep, '/'), n) for f, n in res]
rsp = ['-optimize+', '-codepage:65001', '-r:System.dll', '-r:System.Core.dll', '-r:System.Drawing.dll', '-r:System.Windows.Forms.dll', '-win32icon:assets/game.ico']
rsp += [f'-res:{f},{n}' for f, n in res] + [f.replace(os.sep, '/') for f in sorted(glob.glob('src/*.cs'))]
open('files.rsp', 'w', newline='\r\n').write('\n'.join(rsp) + '\n')
proj = open('PebbleQuiz.csproj', encoding='utf-8').read()
block = '  <ItemGroup>\n' + ''.join(f'    <EmbeddedResource Include="{esc(f)}"><LogicalName>{n}</LogicalName></EmbeddedResource>\n' for f, n in res) + '  </ItemGroup>\n'
proj = re.sub(r'  <ItemGroup>\n    <EmbeddedResource.*?</ItemGroup>\n', lambda m: block, proj, flags=re.S)
open('PebbleQuiz.csproj', 'w', encoding='utf-8').write(proj)
