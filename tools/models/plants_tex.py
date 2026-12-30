"""plants.png: 0 palm frond (left quarter, tip at the top), 1 acacia spray, 2 needle brush, 3 dry twig bush, 4 grass tuft. Drawn here."""
import sys, numpy as np, math
from PIL import Image, ImageDraw, ImageFilter
r = np.random.RandomState(11); S = 2048; A = Image.new('RGBA', (S, S), (0, 0, 0, 0))
def cell(x, y, w, h, draw, tone):
    im = Image.new('RGBA', (w, h), tone+(0,)); d = ImageDraw.Draw(im); draw(d, w, h)
    a = np.asarray(im).astype('f4'); A.paste(Image.fromarray(a.clip(0, 255).astype('u1')), (x, y))
def leaf(d, x, y, a, l, w, c):
    dx, dy = math.sin(a), -math.cos(a); q = []
    for t, k in ((0, .35), (.25, 1), (.6, .8), (1, .02)): q.append((x+dx*l*t+dy*w*k, y+dy*l*t-dx*w*k))
    for t, k in ((1, -.02), (.6, -.8), (.25, -1), (0, -.35)): q.append((x+dx*l*t+dy*w*k, y+dy*l*t-dx*w*k))
    d.polygon(q, fill=c+(255,)); d.line([(x, y), (x+dx*l*.9, y+dy*l*.9)], fill=tuple(int(v*.78) for v in c)+(255,), width=max(1, int(w*.35)))
def g(b): v = int(b); return (v, v, v)
def frond(d, w, h):
    n = 92
    for i in range(n):
        t = i/n; y = h*(.97-t*.93); L = w*.50*(math.sin(min(1, t*1.25+.12)*math.pi*.5) if t < .7 else 1-(t-.7)*1.9)
        for s in (-1, 1): a = s*(1.05-t*.62+r.uniform(-.05, .05)); leaf(d, w/2, y+r.uniform(-4, 4), a, L*r.uniform(.88, 1.02)/max(.55, abs(math.sin(a))), w*.0125, g(r.uniform(165, 235)))
    d.polygon([(w/2-w*.020, h), (w/2+w*.020, h), (w/2+2, h*.03), (w/2-2, h*.03)], fill=(236, 226, 190, 255))
def spray(d, w, h):
    def branch(x, y, a, l, k):
        e = (x+math.sin(a)*l, y-math.cos(a)*l); d.line([(x, y), e], fill=(120, 96, 74, 255), width=max(2, 5-k*2))
        if k < 2:
            for i in range(5): t = .25+i*.17; branch(x+(e[0]-x)*t, y+(e[1]-y)*t, a+(-1 if i % 2 else 1)*r.uniform(.5, 1.1), l*.52, k+1)
        for i in range(int(l/7)):
            t = r.rand(); px, py = x+(e[0]-x)*t, y+(e[1]-y)*t
            for s in (-1, 1): leaf(d, px, py, a+s*r.uniform(.7, 1.5), r.uniform(11, 20), 3.6, g(r.uniform(150, 240)))
    for i in range(7): branch(w/2, h*.98, (i-3)*.30+r.uniform(-.06, .06), h*r.uniform(.55, .70), 0)
def brush(d, w, h):
    for i in range(420): t = r.rand()**.7; x = w/2+r.uniform(-1, 1)*w*.16*t; y = h*(1-t*.62); a = r.uniform(-.75, .75); l = h*r.uniform(.12, .30); d.line([(x, y), (x+math.sin(a)*l, y-math.cos(a)*l)], fill=g(r.uniform(140, 235))+(255,), width=4)
def twig(d, w, h):
    def b(x, y, a, l, k):
        if k > 4 or l < 9: return
        e = (x+math.sin(a)*l, y-math.cos(a)*l); d.line([(x, y), e], fill=g(150+k*16)+(255,), width=max(3, 8-k*2)); [b(e[0], e[1], a+r.uniform(-.75, .75), l*r.uniform(.62, .82), k+1) for _ in range(3)]
        if k > 1:
            for _ in range(3): leaf(d, e[0], e[1], a+r.uniform(-1.6, 1.6), r.uniform(10, 18), 4, g(r.uniform(170, 240)))
    for i in range(9): b(w/2+(i-4)*5, h*.99, (i-4)*.23, h*r.uniform(.20, .27), 0)
def tuft(d, w, h):
    for i in range(85): x = w/2+r.normal()*w*.07; a = (x-w/2)/w*3+r.uniform(-.22, .22); leaf(d, x, h, a, h*r.uniform(.45, .92), 4.5, g(r.uniform(150, 240)))
cell(0, 0, 512, 2048, frond, (190, 190, 190)); cell(512, 0, 768, 768, spray, (190, 190, 190)); cell(1280, 0, 768, 768, brush, (190, 190, 190)); cell(512, 768, 768, 768, twig, (190, 190, 190)); cell(1280, 768, 768, 768, tuft, (190, 190, 190))
A.resize((1024, 1024), Image.LANCZOS).save(sys.argv[1])
