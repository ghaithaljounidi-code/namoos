# صورة عرض Google Play ‏1024x500: كثبان من اللعبة + صقر الأيقونة + الاسم
# python3 tools/store/banner.py Shots/Store/04_drive.png falcon_top.jpg font.ttf out.png
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
game, top, font, out = sys.argv[1:5]; W, H = 1024, 500
g = Image.open(game).convert('RGB'); k = 620 / g.height; g = g.resize((int(g.width*k), 620), Image.LANCZOS)
cx = int(g.width * .5); x = cx - 300; bg = g.crop((x, 40, x + W, 40 + H))
f = Image.open(top).convert('RGB').crop((187, 0, 1330, 788)); n = 640; f = f.resize((n, int(788*n/1143)), Image.LANCZOS)
f = f.resize((int(f.width*H/f.height), H), Image.LANCZOS); n = f.width
m = np.clip((np.arange(n) - 10) / (n * .27), 0, 1); m = (m*m*(3-2*m)*255).astype('uint8')
bg.paste(f, (W - n, 0), Image.fromarray(np.repeat(m[None], H, 0)))
a = np.asarray(bg).astype(float); d = np.clip(1 - np.arange(W)/560, 0, 1)[None, :, None] * .45
a = a*(1-d) + np.array([40, 12, 4])*d; bg = Image.fromarray(a.astype('uint8'))
def put(t, size, cx, cy, top, low):
    S = 2; ft = ImageFont.truetype(font, size*S, layout_engine=ImageFont.Layout.RAQM); q = Image.new('L', (W*S, H*S), 0)
    b = ft.getbbox(t, direction='rtl', language='ar'); ImageDraw.Draw(q).text((cx*S-(b[0]+b[2])/2, cy*S-(b[1]+b[3])/2), t, 255, ft, direction='rtl', language='ar'); q = q.resize((W, H), Image.LANCZOS); y0, y1 = q.getbbox()[1], q.getbbox()[3]
    bg.paste((24, 7, 2), (0, 4), q.filter(ImageFilter.MaxFilter(7)).filter(ImageFilter.GaussianBlur(6)))
    c = np.clip((np.arange(H)-y0)/(y1-y0), 0, 1)[:, None, None]; bg.paste(Image.fromarray(np.broadcast_to(np.array(top)*(1-c)+np.array(low)*c, (H, W, 3)).astype('uint8')), (0, 0), q)
put('ناموس', 150, 235, 120, [255, 252, 232], [226, 154, 74])
put('سباق الصقور', 48, 235, 225, [255, 246, 226], [255, 236, 200])
bg.save(out); print(bg.size)
