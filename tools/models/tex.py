"""Pictures for the men and the falcon. Faces: MakeHuman (CC0). Cloth and feathers are drawn here."""
import sys, io, numpy as np, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw, ImageFilter
SRC, OUT = sys.argv[1:3]; rnd = np.random.RandomState(7)
def glb(path):
    import json, struct
    b = open(path, 'rb').read(); n = struct.unpack_from('<I', b, 12)[0]; j = json.loads(b[20:20+n]); q = 20+n+8; out = {}
    for m in j['materials']:
        t = m.get('pbrMetallicRoughness', {}).get('baseColorTexture')
        if t: i = j['images'][j['textures'][t['index']]['source']]; v = j['bufferViews'][i['bufferView']]; o = q+v.get('byteOffset', 0); f = m['pbrMetallicRoughness'].get('baseColorFactor', [1, 1, 1, 1]); out[m['name']] = (Image.open(io.BytesIO(b[o:o+v['byteLength']])), f)
    return out
S = 1024
def tinted(im, f, gain=1):
    a = np.asarray(im.convert('RGBA')).astype('f4')/255; l = a[..., :3]**2.2*np.array(f[:3])*gain; a[..., :3] = np.clip(l, 0, 1)**(1/2.2); return Image.fromarray((a*255).astype('u1'))
def faces():
    for k, n in enumerate(['n1', 'n2', 'n3']):
        g = glb(SRC+'/'+n+'.glb'); print(n, {m: (i.size, [round(x, 2) for x in f]) for m, (i, f) in g.items()}); A = Image.new('RGBA', (S, S), (0, 0, 0, 0)); sk = tinted(*g['Skin']).resize((768, 768), Image.LANCZOS)
        if 'Skin details' in g: d = tinted(*g['Skin details']).resize((768, 768), Image.LANCZOS); sk = Image.alpha_composite(sk.convert('RGBA'), d)
        sk.putalpha(255); A.paste(sk, (0, 0))
        def at(im, u, v, w, h): im = im.resize((round(w*S), round(h*S)), Image.LANCZOS); A.paste(im, (round(u*S), round((1-v-h)*S)))
        e = tinted(*g['Eyes']); bg = Image.new('RGBA', e.size, (225, 215, 208, 255)); e = Image.alpha_composite(bg, e); at(e, .755, .755, .24, .24)
        for m, v in (('Eyelashes', .50), ('Eyebrows', .25)):
            i = tinted(*g[m]); r = np.asarray(i).copy(); al = r[..., 3:]/255.
            if k == 2 and m == 'Eyebrows': r[..., :3] = np.clip(r[..., :3]*.3+120, 0, 255)
            at(Image.fromarray(r), .755, v, .24, .24)
        i = tinted(*g['Beard']) if 'Beard' in g else None
        if i: at(i, .755, .13, .06, .06)
        # tassels
        t = np.zeros((round(.115*S), round(.24*S), 4), 'f4'); t[..., :3] = .93; h, w = t.shape[:2]
        for x in range(w): p = (x % 9)/9; L = .72+.25*rnd.rand(); t[:int(h*L), x, 3] = 1 if .2 < p < .85 else 0; t[:, x, :3] = .80+.15*math_sin(p)
        A.paste(Image.fromarray((np.clip(t, 0, 1)*255).astype('u1')), (round(.755*S), S-round(.005*S)-h)); A.save(OUT+'/face%d.png' % k)
def math_sin(p): return float(np.sin(p*np.pi))
def cloths():
    """A quarter of the square; the game mirrors it."""
    N = 1024; y, x = np.mgrid[0:N, 0:N]; weave = .93+.05*((x//2+y//2) % 2)+.03*rnd.rand(N, N)
    for k, (bg, fg) in enumerate([((250, 249, 245), (243, 242, 236)), ((247, 240, 236), (178, 22, 30)), ((244, 242, 238), (28, 26, 28)), ((224, 198, 152), (168, 124, 74))]):
        im = Image.new('L', (N, N), 0); d = ImageDraw.Draw(im); c = 16
        for j in range(N//c+1):
            for i in range(N//c+1):
                X, Y = i*c, j*c; e = min(i, j)
                if e in (3, 13): continue
                if e in (4, 12): (d.rectangle([X, Y+5, X+c, Y+10], fill=255) if j <= i and j == e else d.rectangle([X+5, Y, X+10, Y+c], fill=255)); continue
                if 4 < e < 12:   # border: running zigzag
                    if j < i: d.line([(X, Y+3), (X+c/2, Y+c-4), (X+c, Y+3)], fill=255, width=6)
                    else: d.line([(X+3, Y), (X+c-4, Y+c/2), (X+3, Y+c)], fill=255, width=6)
                    continue
                d.rectangle([X+2, Y+2, X+12, Y+12], fill=255); d.point([(X+7, Y+7), (X+6, Y+7), (X+7, Y+6), (X+6, Y+6)], fill=0); d.line([(X+11, Y+11), (X+18, Y+18)], fill=255, width=4)
        m = np.asarray(im.filter(ImageFilter.GaussianBlur(.6))).astype('f4')[..., None]/255
        if k == 0: m = m*.55
        a = np.array(bg)*(1-m)+np.array(fg)*m; a = a*weave[..., None]; Image.fromarray(np.clip(a, 0, 255).astype('u1')).save(OUT+'/cloth%d.png' % k)
def feathers():
    """Top half: flight feathers with bars (alpha). Bottom half: small body feathers, tiling. Grey, coloured in the game."""
    A = np.zeros((512, 1024, 4), 'f4'); H, W = 256, 256
    for k in range(4):   # 0 primary, 1 secondary, 2 covert, 3 tail; the tip is at the top
        y, x = np.mgrid[0:H, 0:W]; v = 1-y/(H-1); u = x/(W-1)*2-1; shaft = [-.45, -.25, 0, 0][k]; wide = np.minimum(1, (v*9+.25))*np.sqrt(np.clip(1-np.clip((v-[.55, .72, .60, .80][k])/[.45, .28, .40, .20][k], 0, 1)**2.2, 0, 1)); a = (np.abs(u) < wide*.96).astype('f4'); notch = (np.sin(v*47+np.sign(u-shaft)*2+rnd.rand()*6) > .985) & (np.abs(u) > .5); a[notch] = 0
        s = u-shaft; barb = .5+.5*np.sin((v*1.0+np.abs(s)*.42)*330); g = .86+.12*barb-.10*np.abs(s); bar = .5+.5*np.sin((v+np.abs(s)*.13)*2*np.pi*[7, 6, 2.5, 6.5][k]+.6); m = np.clip((bar-.50)*7, 0, 1)*[1, 1, .35, 1][k]; g = g*(1-m*.52); g[np.abs(s) < .025+.02*(1-v)] = .55 if k != 2 else .45; edge = np.clip((np.abs(u)/np.maximum(wide, .01)-.80)*6, 0, 1); g = g+(1-g)*edge*[.25, .25, .75, .3][k]; tip = np.clip((v-.93)*14, 0, 1); g = g+(1-g)*tip*.7
        A[0:H, k*W:(k+1)*W, :3] = g[..., None]; A[0:H, k*W:(k+1)*W, 3] = a
    B = np.ones((256, 1024)); N = 16; yy, xx = np.mgrid[0:256, 0:1024]
    for r in range(17, -2, -1):
        for c in range(-1, 33):
            cx = (c+.5*(r % 2))*32; cy = r*16; x = xx-cx; y = yy-cy; L = 30; w = 17; v = y/L; ok = (y >= 0) & (y < L) & (np.abs(x) < w*np.sqrt(np.clip(1-np.clip(v-.25, 0, 1)**2*1.75, 0, 1))); s = .70+.16*v+.05*np.sin(np.abs(x)*1.2+y*.9)+.22*np.clip((np.hypot(x/w, np.clip(v-.25, 0, 1)*1.32)-.78)*6, 0, 1); s = np.where(np.abs(x) < 1.1, s-.16, s); B = np.where(ok, s, B)
    A[256:] = A[:256][::-1]*0+A[:256]; Image.fromarray((np.clip(A[:256], 0, 1)*255).astype('u1')).save(OUT+'/feather.png')
    B = np.clip(B[:, :512], 0, 1); B = np.vstack([B, B]); Image.fromarray((B*255).astype('u1')).convert('RGB').save(OUT+'/plume.png'); C = np.stack([B]*3, -1); im = Image.new('L', (512, 512), 0); d = ImageDraw.Draw(im)
    for r in range(8):
        for c in range(8): x = c*64+32*(r % 2)+rnd.randint(-5, 6); y = r*64+20+rnd.randint(-5, 6); w = 8+rnd.randint(0, 5); d.polygon([(x, y-10), (x+w*.6, y+8), (x+w, y+20), (x, y+30), (x-w, y+20), (x-w*.6, y+8)], fill=255)
    m = np.asarray(im.filter(ImageFilter.GaussianBlur(1.6))).astype('f4')[..., None]/255; C = C*(1-m*.80*np.array([.72, .86, 1.0])); Image.fromarray((np.clip(C, 0, 1)*255).astype('u1')).save(OUT+'/streak.png')
faces(); cloths(); feathers()
