# الأيقونة: يجمع نصفي صورة الصقر ويكتب عليها اسم اللعبة
# python3 tools/store/icon.py top.jpg bottom.jpg font.ttf out.png
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
top, bot, font, out = sys.argv[1:5]
a, b = (Image.open(p).convert('RGB') for p in (top, bot))
A, B = (np.asarray(i).astype(float) for i in (a, b))
dark = A[200:600].mean((0, 2)) > 24
xs = np.where(dark[:1450])[0]; x0, x1 = xs[0] + 1, xs[-1]
H = A.shape[0]
best = min(range(300, 420), key=lambda o: np.abs(A[o:H-4, x0:x1] - B[:H-4-o, x0:x1]).mean())
print('columns', x0, x1, 'offset', best, 'error', np.abs(A[best:H-4, x0:x1] - B[:H-4-best, x0:x1]).mean())
w = x1 - x0; full = np.vstack([A[:best+200, x0:x1], B[200:H-1, x0:x1]]).astype('uint8')
im = Image.fromarray(full); s = min(im.size); print('source', im.size)
im = im.crop((0, 0, s, s)).resize((1024, 1024), Image.LANCZOS)
# ظل غامق تحت الاسم
g = np.clip((np.arange(1024) - 520) / 330, 0, 1) ** 1.1 * .86
px = np.asarray(im).astype(float); px = px * (1 - g)[:, None, None] + np.array([26, 8, 4]) * g[:, None, None]
im = Image.fromarray(px.astype('uint8'))
S = 2; name = 'ناموس'; size = 100
def box(n): return ImageFont.truetype(font, n, layout_engine=ImageFont.Layout.RAQM).getbbox(name, direction='rtl', language='ar')
bx = box(1000); size = int(1000 * min(690 * S / (bx[2]-bx[0]), 340 * S / (bx[3]-bx[1]))); bx = box(size)
f = ImageFont.truetype(font, size, layout_engine=ImageFont.Layout.RAQM)
m = Image.new('L', (1024*S, 1024*S), 0)
pos = (512*S - (bx[0]+bx[2])/2, 892*S - bx[3])
ImageDraw.Draw(m).text(pos, name, 255, f, direction='rtl', language='ar')
m = m.resize((1024, 1024), Image.LANCZOS); y0, y1 = m.getbbox()[1], m.getbbox()[3]; print('name box', m.getbbox())
sh = m.filter(ImageFilter.MaxFilter(13)).filter(ImageFilter.GaussianBlur(9)).point(lambda v: min(255, int(v*1.5)))
im.paste((22, 6, 2), (0, 6), sh)
im.paste((74, 34, 6), (0, 5), m)
t = np.clip((np.arange(1024) - y0) / (y1 - y0), 0, 1)
gold = np.stack([np.interp(t, [0, .5, 1], c) for c in ([255, 252, 232], [246, 208, 150], [205, 122, 52])], 1)
im.paste(Image.fromarray(np.repeat(gold[:, None], 1024, 1).astype('uint8')), (0, 0), m)
im.save(out); print(im.size, im.mode)
