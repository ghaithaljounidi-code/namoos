from look import *
D = read('../../Assets/Resources/Models/falcon.bytes'); A = '../../Assets/Resources/Art/feather.png'; fresh()
def pal(back, dark, front, mark): return [(back, .75, 0), (dark, .75, 0), (front, .85, 0), (mark, .85, 0), ('e3a917', .45, 0), ('0c0a09', .4, 0), ('120b07', .05, 0), ('ffffff', .2, 0), ('2a2d31', .3, 0), ('7a1f1a', .5, 0), ('d8a63c', .5, 0), (back, .7, 0), (front, .8, 0), (dark, .75, 0), (front, .85, 0), (back, .75, 0), (front, .85, 0)]
T = {**{k: A for k in (11, 12, 15, 16)}, **{k: A.replace('feather', 'plume') for k in (0, 1, 2, 3, 13)}, 14: A.replace('feather', 'streak')}
def put(n, at, p, Rm=None, mirror=False):
    d = {k: v.copy() for k, v in D[n].items()}; P = d['P'].copy(); N = d['N']/127.
    if mirror: P[:, 0] *= -1; N[:, 0] *= -1; d['T'] = d['T'][:, ::-1]
    if Rm is not None: R = np.array(Rm); P = P @ R.T; N = N @ R.T
    d['P'] = P+np.array(at); d['N'] = N*127; place(d, n, p, tex=T)
def ry(a): a = math.radians(a); return np.array(((math.cos(a), 0, math.sin(a)), (0, 1, 0), (-math.sin(a), 0, math.cos(a))))
def rx(a): a = math.radians(a); return np.array(((1, 0, 0), (0, math.cos(a), -math.sin(a)), (0, math.sin(a), math.cos(a))))
def rz(a): a = math.radians(a); return np.array(((math.cos(a), -math.sin(a), 0), (math.sin(a), math.cos(a), 0), (0, 0, 1)))
p = pal('6d4a30', '3a2417', 'efe0c4', '6b4a30'); mode = sys.argv[1]
if mode == 'fly':
    G = rx(-10); 
    def q(n, at, R=np.eye(3), m=False): put(n, G @ np.array(at)+np.array((0, 1.5, 0)), p, G @ R, m)
    q('body', (0, 0, 0)); q('head', (0, .095, .60)); q('eyes', (0, .095, .60)); q('tail', (0, .025, -.50))
    for s in (1, -1): A1 = rz(s*14); q('arm', (s*.13, .085, .22), A1, s < 0); q('hand', np.array((s*.13, .085, .22))+A1 @ np.array((s*.52, 0, .02)), A1 @ rz(s*-4), s < 0)
    s = stage(1500, 900, (1.5, 2.7, 2.6), (0, 1.5, -.05), 44, (48, 0, 35), 48, False)
else:
    t = -56; G = rx(t); 
    def q(n, at, R=np.eye(3), m=False): put(n, G @ np.array(at)+np.array((0, .605, 0)), p, G @ R, m)
    q('body', (0, 0, 0)); q('head', (0, .115, .57), rx(-t)); q('eyes' if mode == 'sit' else 'hood', (0, .115, .57), rx(-t)); q('tail', (0, .025, -.50), rx(12))
    q('legs', (0, -.14, -.16), rx(-t))
    q('closed', (0, 0, 0)); q('closed', (0, 0, 0), np.eye(3), True)
    s = stage(1100, 1100, (1.9, 1.15, 1.7) if mode == 'sit' else (1.5, 1.2, 2.3), (0, .72, 0), 58)
s.render.filepath = sys.argv[2]; bpy.ops.render.render(write_still=True)
