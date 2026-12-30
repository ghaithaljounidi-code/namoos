"""Palms, acacia, shrubs, stones, camel, prey birds and mud houses. Leaves are cards with a picture (plants.png)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
from mathutils import noise
from falcon import body_mesh, quill, ball
ROLES = ['bark', 'bark2', 'leafA', 'leafB', 'dry', 'date', 'rock', 'rock2', 'fur', 'fur2', 'hoof', 'black', 'saddle', 'saddle2', 'mud', 'gyps', 'wood', 'door', 'teal', 'dark', 'brass', 'back', 'dk', 'belly', 'leg', 'pback', 'pdk', 'pbelly', 'beak']
CELL = dict(frond=(0, 0, .25, 1), spray=(.25, .625, .375, .375), brush=(.625, .625, .375, .375), twig=(.25, .25, .375, .375), tuft=(.625, .25, .375, .375))
class Cards:
    """Collects leaf cards; normals point away from a heart so that a crown is lit as one round thing."""
    def __init__(s): s.P = []; s.U = []; s.T = []; s.R = []; s.N = []
    def strip(s, pts, sides, cell, role, heart, fold=0, up=.35):
        x0, y0, w, h = CELL[cell]; n = len(pts); cols = 3 if fold else 2; b = len(s.P)
        for i, (p, q) in enumerate(zip(pts, sides)):
            for j in range(cols):
                u = j/(cols-1); v = p+q*(u*2-1)-Vector((0, 1, 0))*(abs(u*2-1)*fold*q.length); s.P.append(v); s.U.append((x0+w*(.01+.98*u), y0+h*(.005+.99*i/(n-1)))); s.R.append(role); s.N.append(((v-heart).normalized()+Vector((0, up, 0))).normalized())
        for i in range(n-1):
            for j in range(cols-1): a = b+i*cols+j; s.T += [(a, a+cols, a+1), (a+1, a+cols, a+cols+1)]
    def card(s, root, d, side, l, w, cell, role, heart, up=.35): d, side = d.normalized(), side.normalized(); s.strip([root+d*l*t for t in (0, .5, 1)], [side*w/2]*3, cell, role, heart, 0, up)
    def data(s, shade=None): n = len(s.P); return dict(P=np.array([tuple(p) for p in s.P], 'f4'), N=np.array([tuple(p) for p in s.N], 'f4'), U=np.array(s.U, 'f4'), R=np.array([ROLES.index(x) for x in s.R], 'u1'), T=np.array(s.T, 'u4'), A=np.ones(n) if shade is None else np.array([shade(p) for p in s.P]))
def solid(o, reach=.4, floor=0, tone=.10, trees=None):
    d = data(o, ROLES); d['A'] = occlusion(d['P'], d['N'], trees or [tree([o])], reach, floor)*np.array([1-tone+tone*2*noise.noise(Vector(p)*2.3) if tone else 1 for p in d['P']]); return d
def join(*ds):
    o = 0; out = {k: [] for k in 'PNURAT'}
    for d in ds:
        for k in 'PNURA': out[k].append(d[k])
        out['T'].append(d['T']+o); o += len(d['P'])
    return {k: np.concatenate(v) for k, v in out.items()}
def trunk(pts, rad, role, seg=12):
    bm = bmesh.new(); g = []
    for i, (p, r) in enumerate(zip(pts, rad)):
        t = (pts[min(i+1, len(pts)-1)]-pts[max(i-1, 0)]).normalized(); q = Vector((0, 1, 0)).rotation_difference(t); g.append([bm.verts.new(p+q @ Vector((math.cos(2*math.pi*k/seg)*r, 0, math.sin(2*math.pi*k/seg)*r))) for k in range(seg)])
    for a, b in zip(g, g[1:]):
        for k in range(seg): bm.faces.new((a[k], b[k], b[(k+1) % seg], a[(k+1) % seg]))
    bm.faces.new(g[-1]); return outward(obj('trunk', bm, role))
def palm(seed, far=False):
    r = np.random.RandomState(seed); tall = 6.4+r.rand()*2.4; lean = r.uniform(-.8, .8); n = 14; path = [Vector((lean*(i/n)**2, tall*i/n, .15*math.sin(i*.5))) for i in range(n+1)]; rad = [.29-.09*(i/n)+(.10 if i == 0 else 0) for i in range(n+1)]; P = [trunk(path, rad, 'bark', 7 if far else 12)]
    if not far:   # old leaf bases, a spiral of tilted wedges
        bm = bmesh.new(); m = int(tall*17)
        for i in range(m):
            f = i/m; y = f*n; k = min(int(y), n-1); c = path[k].lerp(path[k+1], y-k); R = rad[k]+(rad[k+1]-rad[k])*(y-k); a = i*2.39996; o = Vector((math.cos(a), 0, math.sin(a))); s = Vector((-math.sin(a), 0, math.cos(a))); w = .115; b = c+o*(R-.03)
            v = [bm.verts.new(p) for p in (b-s*w-Vector((0, .10, 0)), b+s*w-Vector((0, .10, 0)), b+s*w*.55+o*.095+Vector((0, .10, 0)), b-s*w*.55+o*.095+Vector((0, .10, 0)), b+s*w*.5+Vector((0, .13, 0)), b-s*w*.5+Vector((0, .13, 0)))]
            for q in ((0, 1, 2, 3), (3, 2, 4, 5), (1, 4, 2), (0, 3, 5)): bm.faces.new([v[j] for j in q])
        bm.normal_update(); o = obj('scales', bm, 'bark2', False); P.append(o)
    top = path[-1]; C = Cards(); heart = top-Vector((0, 1.0, 0)); layers = ((9, 1.15, .95), (11, .62, 1), (11, .12, 1), (9, -.35, .92)) if not far else ((7, .85, 1), (8, .10, 1))
    for q, (cnt, el, ln) in enumerate(layers):
        for i in range(cnt):
            a = 2*math.pi*(i+.5*(q % 2))/cnt+r.uniform(-.14, .14); e = el+r.uniform(-.12, .12); L = 3.5*ln*r.uniform(.9, 1.08); d = Vector((math.cos(a)*math.cos(e), math.sin(e), math.sin(a)*math.cos(e))); s = Vector((-math.sin(a), 0, math.cos(a))); seg = 4 if far else 7; pts = []; sd = []; p = top+Vector((d.x*.12, .05, d.z*.12)); v = d.copy(); tw = r.uniform(-.25, .25)
            for j in range(seg+1): pts.append(p.copy()); sd.append((s*math.cos(tw)+Vector((0, 1, 0))*math.sin(tw))*(.50 if not far else .62)*(1.0 if j else .7)); p = p+v*(L/seg); v = (v-Vector((0, .30*(7/seg)*(.55+j/seg), 0))).normalized()
            C.strip(pts, sd, 'frond', 'leafA' if (i+q) % 3 else 'leafB', heart, .35)
    if not far:
        for i in range(12): a = i*.5236+r.uniform(-.1, .1); d = Vector((math.cos(a)*.42, -1, math.sin(a)*.42)); C.strip([top+Vector((math.cos(a)*.18, -.05, math.sin(a)*.18))+d*t*1.5 for t in (0, .5, 1)], [Vector((-math.sin(a), 0, math.cos(a)))*.34]*3, 'frond', 'dry', top, .3)
        for i in range(5):
            a = i*1.2566+.4; c = top+Vector((math.cos(a)*.62, -.72, math.sin(a)*.62)); P.append(tube(round_path([top, top+Vector((math.cos(a)*.52, .06, math.sin(a)*.52)), c+Vector((0, .3, 0))], .2), .016, 'date', 6))
            for j in range(26): q = Vector((r.normal()*.085, -r.rand()*.5+.28, r.normal()*.085)); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=1, radius=.040); [setattr(v, 'co', Vector((v.co.x, v.co.y*1.45, v.co.z))+c+q) for v in bm.verts]; P.append(obj('d', bm, 'date'))
    o = merge('palm', P); return join(solid(o, .3), C.data(lambda p: min(1, .45+.42*(p-top).length/1.6)))
def samr(seed, far=False):
    r = np.random.RandomState(seed); P = []; C = Cards(); heart = Vector((0, 2.9, 0)); ends = []
    def limb(p, d, l, w, k):
        pts = [p]; v = d.normalized()
        for _ in range(4): v = (v+Vector((r.uniform(-.22, .22), r.uniform(-.06, .16), r.uniform(-.22, .22)))).normalized(); pts.append(pts[-1]+v*l/4)
        if not far or k < 2: P.append(trunk(pts, [w*(1-.13*i) for i in range(5)], 'bark', 8 if k < 2 and not far else 5))
        if k == 3: ends.append(pts[-1]); return
        for i in range(3 if k else 4): a = i*2*math.pi/(3 if k else 4)+r.uniform(-.4, .4); limb(pts[-1 if i else 3], v*.55+Vector((math.cos(a)*.75, .28 if k < 2 else .02, math.sin(a)*.75)), l*(.80 if k else .72), w*.52, k+1)
    limb(Vector(), Vector((r.uniform(-.12, .12), 1, r.uniform(-.12, .12))), 1.75, .20, 0)
    for e in ends:
        for i in range(2 if far else 4): a = r.rand()*6.283; el = r.uniform(-.05, .42); w = 1.75 if far else 1.35; C.card(e-Vector((math.cos(a), 0, math.sin(a)))*w*.42-Vector((0, .15, 0)), Vector((math.cos(a), el, math.sin(a))), Vector((-math.sin(a), r.uniform(-.35, .35), math.cos(a))), w, w, 'spray', 'leafA' if i % 2 else 'leafB', heart, .9)
    o = merge('samr', P); return join(solid(o, .5), C.data(lambda p: min(1, max(.42, .55+(p.y-3.3)*.55))))
def shrub(seed, cell, n, size, lift=0.0, roles=('leafA', 'leafB'), wide=.35, stems=0):
    r = np.random.RandomState(seed); C = Cards(); P = []
    for i in range(n):
        a = i*2.39996; q = wide*math.sqrt((i+.5)/n); t = r.uniform(.05, .55)*(1 if q > .1 else .3); d = Vector((math.cos(a)*t, 1, math.sin(a)*t)); l = size*r.uniform(.8, 1.15); b = r.rand()*6.283; C.card(Vector((math.cos(a)*q, lift*r.rand()-.04, math.sin(a)*q)), d, Vector((math.cos(b), 0, math.sin(b))), l, l*(.95 if cell != 'tuft' else .8), cell, roles[i % 2], Vector((0, -.3, 0)), .7)
    d = C.data(lambda p: min(1, .38+p.y/size*.8))
    for i in range(stems): a = i*2*math.pi/stems; e = Vector((math.cos(a)*.55, 1.1, math.sin(a)*.55)); P.append(trunk([Vector((math.cos(a)*.05, -.05, math.sin(a)*.05)), e*.5+Vector((r.uniform(-.1, .1), 0, r.uniform(-.1, .1))), e], [.055, .04, .02], 'bark', 6))
    return join(solid(merge('s', P), .3), d) if P else d
def stones(seed):
    r = np.random.RandomState(seed); P = []
    for k, (x, z, s) in enumerate(((0, 0, 1.25), (1.45, .5, .62), (-1.0, 1.0, .42), (.5, -1.25, .30))):
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=4 if k == 0 else 3, radius=1); f = Vector(r.rand(3)*50); cuts = [(Vector(r.normal(size=3)).normalized(), r.uniform(.62, .85)) for _ in range(9)]
        for v in bm.verts:
            p = v.co.copy()
            for n, h in cuts: e = p.dot(n)-h; p = p-n*max(0, e)*.92
            p *= 1+.10*noise.noise(p*1.7+f)+.045*noise.noise(p*5+f)+.02*noise.noise(p*13+f); v.co = Vector((x+p.x*s, max(-.25, p.y*s*.72+s*.32), z+p.z*s*.9))
        o = obj('r', bm, 'rock')
        o.data.materials.append(mat('rock2'))
        for q in o.data.polygons: q.material_index = 1 if q.normal.y > .72 else 0
        P.append(o)
    return solid(merge('stone', P), .7, 0, .22)
def camel(far=False):
    P = []
    def blob(pts, rad, flat=1.0):
        bm = bmesh.new(); g = []; S = 18
        for i, (p, w) in enumerate(zip(pts, rad)):
            p = Vector(p); t = (Vector(pts[min(i+1, len(pts)-1)])-Vector(pts[max(i-1, 0)])).normalized(); X = Vector((1, 0, 0)); Y = t.cross(X).normalized(); rx, ry = w if isinstance(w, tuple) else (w, w); g.append([bm.verts.new(p+X*math.cos(2*math.pi*k/S)*rx+Y*math.sin(2*math.pi*k/S)*ry) for k in range(S)])
        for a, b in zip(g, g[1:]):
            for k in range(S): bm.faces.new((a[k], b[k], b[(k+1) % S], a[(k+1) % S]))
        bm.faces.new(g[0]); bm.faces.new(g[-1]); P.append(outward(obj('b', bm, 'fur')))
    blob([(0, 1.42, -.98), (0, 1.46, -.86), (0, 1.48, -.62), (0, 1.46, -.25), (0, 1.40, .12), (0, 1.36, .46), (0, 1.40, .74), (0, 1.44, .90)], [(.05, .06), (.18, .24), (.27, .36), (.34, .43), (.36, .47), (.31, .43), (.21, .30), (.10, .14)])
    blob([(0, 1.62, -.62), (0, 1.86, -.42), (0, 2.13, -.16), (0, 2.16, -.02), (0, 1.92, .22), (0, 1.64, .46)], [(.10, .10), (.20, .17), (.13, .12), (.12, .11), (.20, .17), (.10, .10)])
    blob([(0, 1.40, .72), (0, 1.26, 1.00), (0, 1.26, 1.26), (0, 1.46, 1.50), (0, 1.76, 1.62), (0, 2.02, 1.66), (0, 2.16, 1.70)], [(.19, .27), (.155, .22), (.125, .175), (.105, .14), (.09, .115), (.085, .105), (.09, .10)])
    blob([(0, 2.15, 1.56), (0, 2.19, 1.66), (0, 2.20, 1.78), (0, 2.15, 1.94), (0, 2.10, 2.08), (0, 2.08, 2.17), (0, 2.07, 2.205)], [(.05, .06), (.095, .105), (.10, .105), (.075, .078), (.062, .066), (.060, .062), (.035, .04)])
    for s in (-1, 1):
        blob([(s*.17, 1.62, .60), (s*.21, 1.28, .60), (s*.20, .98, .54), (s*.18, .66, .58), (s*.18, .60, .585), (s*.18, .32, .565), (s*.18, .13, .56), (s*.18, .05, .60)], [(.07, .13), (.115, .17), (.085, .115), (.060, .070), (.062, .072), (.042, .047), (.050, .058), (.075, .095)])
        blob([(s*.16, 1.62, -.66), (s*.22, 1.30, -.66), (s*.20, 1.00, -.56), (s*.17, .72, -.74), (s*.17, .64, -.78), (s*.17, .36, -.74), (s*.17, .13, -.70), (s*.17, .05, -.665)], [(.08, .16), (.145, .23), (.10, .14), (.058, .075), (.060, .080), (.042, .048), (.050, .058), (.075, .095)])
        blob([(s*.080, 2.27, 1.63), (s*.105, 2.33, 1.62), (s*.115, 2.38, 1.615)], [(.022, .030), (.028, .036), (.006, .008)])
    blob([(0, 1.52, -.97), (0, 1.30, -1.06), (0, 1.02, -1.07), (0, .92, -1.06)], [.035, .022, .020, .012])
    o = merge('camel', P); m = o.modifiers.new('r', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = .021; bake(o); m = o.modifiers.new('s', 'SMOOTH'); m.factor = .5; m.iterations = 7; bake(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = (1100 if far else 6500)/(2*len(o.data.polygons)); bake(o); me = o.data; me.materials.clear(); [me.materials.append(mat(n)) for n in ('fur', 'fur2', 'hoof')]
    if 'sharp_face' in me.attributes: me.attributes.remove(me.attributes['sharp_face'])
    for p in me.polygons:
        p.use_smooth = True; c = p.center; p.material_index = 2 if c.y < .045 else 1 if c.y > 1.93+.10*noise.noise(c*9) and abs(c.z+.1) < .5 else 0
    E = [o]
    for s in (-1, 1): E.append(ball((s*.088, 2.215, 1.795), (.016, .020, .022), 'black', 10, 6)); E.append(ball((s*.024, 2.115, 2.195), (.007, .010, .007), 'black', 6, 4))
    if not far:
        # blanket with a wooden saddle, and a halter
        bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); T = tree([o]); g = []
        R = np.zeros((29, 49)); O = lambda z: Vector((0, 1.5, z))
        ang = [math.radians(-28+i*236/48) for i in range(49)]
        for j in range(29):
            for i, a in enumerate(ang): d = Vector((math.cos(a), math.sin(a), 0)); h = T.ray_cast(O(-.62+j*.041)+d*1.4, -d, 1.4); R[j, i] = (h[0]-O(-.62+j*.041)).dot(d) if h[0] else .3
        R0 = R.copy(); pad = np.pad(R, 1, mode='edge'); R = np.max([pad[1+y:30+y, 1+x:50+x] for y in (-1, 0, 1) for x in (-1, 0, 1)], 0)
        for _ in range(5): pad = np.pad(R, 1, mode='edge'); R = np.maximum((pad[:-2, 1:-1]+pad[2:, 1:-1]+pad[1:-1, :-2]+pad[1:-1, 2:])/4, R0)   # cloth bridges the hollows
        for j in range(29): g.append([bm.verts.new(O(-.62+j*.041)+Vector((math.cos(a), math.sin(a), 0))*(R[j, i]+.022)) for i, a in enumerate(ang)])
        for j in range(28):
            for i in range(48): f = bm.faces.new((g[j][i], g[j+1][i], g[j+1][i+1], g[j][i+1])); f.material_index = 1 if (i % 12 in (0, 1, 2)) != (j in (0, 1, 26, 27)) else 0
        b = obj('blanket', bm); b.data.materials.append(mat('saddle')); b.data.materials.append(mat('saddle2')); outward(b); E.append(b)
        E += [tube(round_path([(0, 2.10, 1.95), (.075, 2.14, 1.95), (0, 2.225, 1.95), (-.075, 2.14, 1.95), (0, 2.08, 1.95)], .03), .008, 'saddle', 6), tube([(.07, 2.12, 1.94), (.10, 2.22, 1.68), (0, 2.31, 1.62), (-.10, 2.22, 1.68), (-.07, 2.12, 1.94)], .007, 'saddle', 6)]
    d = solid(merge('camel', E), .45, 0, .08); P2 = d['P']; q = np.clip((P2[:, 2]-.95)/.3, 0, 1)*np.clip((1.75-P2[:, 1])/.35, 0, 1)*np.clip((1.75-P2[:, 2])/.2, 0, 1); fur = np.isin(d['R'], (ROLES.index('fur'), ROLES.index('fur2'))); d['A'] = d['A']*np.where(fur, 1-.38*q-.25*np.clip((1.05-P2[:, 1])/.2, 0, 1)*(P2[:, 2] < -1.0), 1); d['P'] = P2-np.array((0, .02, 0), 'f4'); return d
def cone(rings):
    bm = bmesh.new(); bm.loops.layers.uv.new('uv'); g = [[bm.verts.new((math.cos(k*math.pi/5)*q, y+math.sin(k*math.pi/5)*q, z)) for k in range(10)] for z, y, q in rings]
    for a, b in zip(g, g[1:]):
        for k in range(10): bm.faces.new((a[k], a[(k+1) % 10], b[(k+1) % 10], b[k]))
    return bm
def prey(kind):
    """0 rock dove, 1 sandgrouse, 2 houbara. About 0.8 long; the game scales it."""
    h = kind == 2; neck = .11 if h else .06
    def coat(a, t):
        s = math.sin(math.radians(a))
        if t > .76 and not h: return 'pdk'
        if s < -.25: return 'pbelly'
        return 'pdk' if kind and int(t*43+a*.02) % 6 == 0 else 'pback'
    B = [body_mesh([(-.36, .02, .05, .020, .018), (-.24, .01, .085, .055, .050), (-.08, 0, .130, .100, .105), (.06, .005, .142, .115, .125), (.17, .03, .110, .095, .100), (.245, neck, .062 if h else .078, .066, .068), (.31, neck+.045, .056 if h else .066, .058, .056), (.36, neck+.05, .050, .046, .044), (.40, neck+.045, .022, .020, .020)], 24, coat, (3, 4)), outward(obj('bk', cone([(.385, neck+.044, .016), (.42, neck+.042, .012), (.45, neck+.034, .007), (.465, neck+.026, .001)]), 'beak'))]
    for s in (-1, 1):
        B.append(ball((s*.048, neck+.062, .335), (.008, .011, .011), 'black', 8, 6)); B.append(tube([(s*.05, -.06, -.06), (s*.05, -.085, -.26 if h else -.18)], .009, 'leg', 6))
        if h: [B.append(quill((s*.045, .13, .27+i*.012), (s*.35, -.55, -.75), (0, .7, -.7), .19, .045, 2, .3, role='dk' if i else 'belly')) for i in range(4)]
    for i in range(7): k = (i-3)/3; a = k*.42; B.append(quill((k*.03, .012-abs(k)*.006, -.22), (math.sin(a), 0, -math.cos(a)), (math.cos(a), 0, math.sin(a)), .27, .075, 3, .03, role='back' if i % 2 else 'dk'))
    b = data(merge('prey', B), ROLES); W = []; R = lambda a: math.radians(a)
    for j in range(15):
        f = j/14; a = R(4+78*f**1.4); d = Vector((math.sin(a), 0, -math.cos(a))); x = min(.36, f*.42); W.append(quill((x, -.001*j, .03-.05*max(0, f-.6)), d, (math.cos(a), 0, math.sin(a)), .20+.17*f, .072, 0 if f > .5 else 1, .04, role='dk' if f > .45 else 'back'))
    for q, (l, n, y) in enumerate(((.14, 10, .006), (.08, 10, .010))):
        for j in range(n): f = j/(n-1); a = R(6+45*f); W.append(quill((f*.36, y, .045), (math.sin(a), 0, -math.cos(a)), (math.cos(a), 0, math.sin(a)), l, .055, 2, .02, role='back' if (j+q) % 3 else 'belly' if h else 'back'))
    W.append(tube([(-.02, 0, .03), (.18, .003, .055), (.38, 0, .035)], .016, 'back', 8)); return b, data(merge('w', W), ROLES)

def house(w, d, h, tower, seed):
    """Mud house with gypsum trim. The door looks to +z."""
    r = np.random.RandomState(seed); P = []; f = Vector(r.rand(3)*40)
    def mud(cx, cy, cz, sx, sy, sz, role='mud', r0=.09, cell=.55, lean=.03):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
        for v in bm.verts: k = 1-lean*(v.co.y > 0); v.co = Vector((v.co.x*sx*k, v.co.y*sy, v.co.z*sz*k))
        o = obj('m', bm, role); bevel(o, min(r0, min(sx, sy, sz)*.3), 2); bm = bmesh.new(); bm.from_mesh(o.data)
        for ax, L in ((0, sx), (1, sy), (2, sz)):
            for i in range(1, int(L/cell)): n = Vector([1 if k == ax else 0 for k in range(3)]); bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=n*(-L/2+i*L/int(L/cell)), plane_no=n)
        for v in bm.verts: p = v.co+Vector((cx, cy, cz)); v.co = p+Vector((noise.noise(p*.8+f), noise.noise(p*.9+f*2)*.4, noise.noise(p*.8+f*3)))*min(.055, min(sx, sy, sz)*.08)
        bm.to_mesh(o.data); bm.free(); P.append(o); return o
    mud(0, h/2-.15, 0, w, h+.3, d); H = h
    for s in (-1, 1):   # parapet with worn steps
        n = max(3, int(w/1.25))
        for i in range(n+1): x = -w*.47+w*.94*i/n; mud(x, H+.20, s*d*.465, .62, .50, .30, 'gyps', .07, 9); mud(x, H+.50, s*d*.465, .32, .30, .26, 'gyps', .06, 9)
        n = max(3, int(d/1.25))
        for i in range(1, n): z = -d*.465+d*.93*i/n; mud(s*w*.47, H+.20, z, .30, .50, .62, 'gyps', .07, 9); mud(s*w*.47, H+.50, z, .26, .30, .32, 'gyps', .06, 9)
        mud(0, H-.02, s*d*.485, w*.98, .14, .16, 'gyps', .04, 1.2)
        for i in range(int(w/.75)): x = -w*.44+w*.88*i/(int(w/.75)-1); o = tube([(x, H-.62, s*(d/2-.3)), (x+r.uniform(-.02, .02), H-.63, s*(d/2+.30+r.uniform(0, .10)))], .062, 'wood', 8); P.append(o)
    z = d/2-.02
    def arch(x, y, ww, hh, role, zz, t):   # pointed panel
        pts = [(-ww/2, 0), (ww/2, 0), (ww/2, hh*.72)]+[(ww/2*math.cos(a)**.9 if math.cos(a) > 0 else 0, hh*.72+hh*.28*math.sin(a)) for a in np.linspace(.15, math.pi/2, 7)]; pts += [(-px, py) for px, py in reversed(pts[2:-1])]; bm = bmesh.new(); q = bm.faces.new([bm.verts.new((x+px, y+py, zz+t)) for px, py in pts]); bm.normal_update()
        if q.normal.z < 0: q.normal_flip()
        o = obj('a', bm, role); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = t+.1; m.offset = -1; bake(o); P.append(bevel(o, .015, 2))
    # carved door in a gypsum frame
    mud(0, 1.55, z+.05, 2.7, 3.3, .20, 'gyps', .05, .8, 0); P.append(box(0, 1.36, z+.165, 1.78, 2.72, .07, 'dark', .01))
    for s in (-1, 1):
        P.append(box(s*.435, 1.34, z+.20, .82, 2.62, .07, 'door', .012))
        for i in range(4):
            y = .38+i*.64; P.append(box(s*.435, y, z+.245, .60, .46, .03, 'door', .012)); P.append(box(s*.435, y, z+.262, .34, .24, .03, 'wood', .012))
            for q in (-1, 1): P.append(ball((s*.435+q*.35, y+.32, z+.245), (.030, .030, .020), 'brass', 8, 5))
    P.append(box(0, 1.34, z+.255, .11, 2.62, .05, 'wood', .015)); P.append(lathe([(0, .085), (.02, .085), (.02, .055), (0, .055)], lambda k: 'brass', 16)); [setattr(v, 'co', Vector((v.co.z+.17, v.co.y+1.45, v.co.x+z+.27))) for v in P[-1].data.vertices]; outward(P[-1])
    for i in range(9): P.append(box(-1.1+i*.275, 3.0, z+.17, .13, .13, .05, 'mud', .01, Matrix.Rotation(math.pi/4, 3, 'Z')))
    for s in (-1, 1):
        x = s*w*.33; arch(x, .95, 1.30, 1.95, 'gyps', z, .10); arch(x, 1.05, 1.02, 1.62, 'dark', z, .125); P.append(box(x, 1.55, z+.15, 1.0, 1.0, .04, 'teal', .01))
        for i in range(6): P.append(box(x-.42+i*.168, 1.58, z+.185, .035, 1.05, .035, 'wood', .006))
        for i in range(4): P.append(box(x, 1.16+i*.28, z+.195, .98, .035, .035, 'wood', .006))
        for k in (-1, 1):
            for i in range(max(1, int(d/3))): zz = -d/2+d*(i+1)/(int(d/3)+1); P.append(box(k*(w/2-.01), 2.5, zz, .10, .75, .42, 'dark', .02)) if s > 0 else None
    mud(w*.34, .28, d/2+.42, 2.3, .56, .85, 'gyps', .10, .5)
    P.append(box(w*.34-.5, .60, d/2+.42, .75, .10, .62, 'saddle', .04)); P.append(lathe([(0, .0), (0, .17), (.16, .27), (.34, .24), (.46, .13), (.52, .15), (.54, .13), (.46, .10)], lambda k: 'gyps', 20, 'y')); [setattr(v, 'co', v.co+Vector((-w*.34-.85, 0, d/2+.42))) for v in P[-1].data.vertices]; outward(P[-1])
    if tower:   # wind tower, open on four sides
        X, Z = -w*.27, -d*.20; mud(X, h+1.35, Z, 2.7, 2.9, 2.7)
        for i in (-1, 1):
            for j in (-1, 1): mud(X+i*1.12, h+3.75, Z+j*1.12, .42, 2.2, .42, 'mud', .05, .8, 0)
            mud(X+i*.38, h+3.75, Z+1.14, .16, 2.2, .20, 'gyps', .03, 1, 0); mud(X+i*.38, h+3.75, Z-1.14, .16, 2.2, .20, 'gyps', .03, 1, 0); mud(X+1.14, h+3.75, Z+i*.38, .20, 2.2, .16, 'gyps', .03, 1, 0); mud(X-1.14, h+3.75, Z+i*.38, .20, 2.2, .16, 'gyps', .03, 1, 0)
            P.append(box(X, h+3.75, Z, 3.0 if i < 0 else .1, 2.2, .1 if i < 0 else 3.0, 'dark', 0, Matrix.Rotation(math.pi/4, 3, 'Y')))
            for q in (h+2.75, h+4.0): P.append(tube([(X+i*.8, q, Z-1.75), (X+i*.8, q, Z+1.75)], .05, 'wood', 8)); P.append(tube([(X-1.75, q+.12, Z+i*.8), (X+1.75, q+.12, Z+i*.8)], .05, 'wood', 8))
        mud(X, h+5.0, Z, 2.95, .42, 2.95, 'gyps', .07, .8)
        for i in range(4):
            for t in (-1, 0, 1): a = i*math.pi/2; q = Matrix.Rotation(a, 3, 'Y') @ Vector((t*1.05, 0, 1.28)); mud(X+q.x, h+5.38, Z+q.z, .36, .40, .36, 'gyps', .07, 9)
    return solid(merge('house', P), .75, 0, .07)
HOUSES = [(12, 9, 5, 1), (9, 8, 4.4, 0), (10, 9, 5.4, 1), (8, 7, 4, 0), (9, 7, 4.6, 0), (8, 8, 4.2, 0), (10, 8, 4.2, 0), (8, 7, 3.8, 0)]
if __name__ == '__main__':
    parts = []; want = sys.argv[2:]
    def put(n, fn):
        if want and not any(n.startswith(x) for x in want): return
        fresh(); d = fn(); parts.append((n, d)) if not isinstance(d, tuple) else parts.extend([(n, d[0]), (n+'_wing', d[1])])
    for i in range(3): put('palm%d' % i, lambda: palm(5+i)); put('palm%d_far' % i, lambda: palm(5+i, True))
    for i in range(2): put('samr%d' % i, lambda: samr(3+i)); put('samr%d_far' % i, lambda: samr(3+i, True)); put('bush%d' % i, lambda: shrub(20+i, 'twig', 11, 1.05)); put('ghada%d' % i, lambda: shrub(30+i, 'brush', 15, 1.35, .55, ('leafA', 'leafB'), .55, 7)); put('stone%d' % i, lambda: stones(40+i))
    put('grass', lambda: shrub(50, 'tuft', 9, .85, 0, ('leafA', 'leafB'), .42)); put('camel', camel); put('camel_far', lambda: camel(True))
    for i in range(3): put('prey%d' % i, lambda: prey(i))
    for i, (w, d, h, t) in enumerate(HOUSES): put('house%d' % i, lambda: house(w, d, h, t, 60+i))
    write(sys.argv[1], parts)
