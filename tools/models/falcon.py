"""The falcon: a sculpted body with small feathers in the picture, and real separate feathers on wings and tail. Same joints as the game uses."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
ROLES = ['back', 'dark', 'front', 'mark', 'yellow', 'black', 'eye', 'white', 'beak', 'main', 'trim', 'flight', 'under', 'cheek', 'streak', 'cback', 'cfront']
def body_mesh(rings, seg, role, uvs=(3, 6), name='b'):
    """rings: z, y, rx, ry(top), ry(bottom)."""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); g = []; N = []
    zs = [r[0] for r in rings]; dense = 44
    def at(t):
        k = t*(len(rings)-1); a = min(int(k), len(rings)-2); u = k-a; P = [Vector(rings[i][:3]+(0,)) if False else np.array(rings[max(0, min(len(rings)-1, i))], 'f8') for i in (a-1, a, a+1, a+2)]
        return (P[1]*2+(P[2]-P[0])*u+(P[0]*2-P[1]*5+P[2]*4-P[3])*u*u+(P[1]*3-P[0]-P[2]*3+P[3])*u**3)*.5
    for i in range(dense):
        t = i/(dense-1); z, y, rx, rt, rb = at(t); rx, rt, rb = max(rx, .002), max(rt, .002), max(rb, .002); row = []
        for k in range(seg): a = 2*math.pi*k/seg; s = math.sin(a); row.append(bm.verts.new((math.cos(a)*rx, y+s*(rt if s > 0 else rb), z)))
        g.append((row, t))
    names = []
    for (a, t), (b, w) in zip(g, g[1:]):
        for k in range(seg):
            f = bm.faces.new((a[k], a[(k+1) % seg], b[(k+1) % seg], b[k])); n = role(360*(k+.5)/seg, (t+w)/2)
            if n not in names: names.append(n)
            f.material_index = names.index(n)
            for l, (kk, tt) in zip(f.loops, ((k, t), (k+1, t), (k+1, w), (k, w))): l[uv].uv = (kk/seg*uvs[0], .5*((1-tt)*uvs[1] % 1) if False else -1-(1-tt)*uvs[1])
    for r in (g[0][0], g[-1][0]):
        f = bm.faces.new(r)
        for l in f.loops: l[uv].uv = (.1, -1)
    o = obj(name, bm); [o.data.materials.append(mat(n)) for n in names]; return outward(o)
def quill(root, d, side, ln, w, kind, bend=.05, curl=0.0, role='flight', n=7):
    """One feather: a bent card, both faces, with its picture. kind: 0 primary 1 secondary 2 covert 3 tail."""
    root, d, side = Vector(root), Vector(d).normalized(), Vector(side).normalized(); up = d.cross(side).normalized()
    if up.y < 0: up.negate()
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv')
    for face in (0, 1):
        g = []
        for i in range(n+1):
            t = i/n; q = root+d*ln*t-up*(bend*ln*t*t)+side*(curl*ln*t*t); g.append([bm.verts.new(q+side*(x*w/2)-up*(abs(x)*w*.07)+up*(.0011 if face == 0 else -.0011)) for x in (-1, 0, 1)])
        for i in range(n):
            for j in (0, 1):
                vs = (g[i][j], g[i][j+1], g[i+1][j+1], g[i+1][j]); us = ((j, i), (j+1, i), (j+1, i+1), (j, i+1)); f = bm.faces.new(vs); f.normal_update(); flip = (f.normal.dot(up) > 0) != (face == 0)
                for l in f.loops: a, b = us[vs.index(l.vert)]; l[uv].uv = ((kind+.02+a/2*.96)/4, .01+b/n*.98)
                f.material_index = face
                if flip: f.normal_flip()
    o = obj('q', bm); o.data.materials.append(mat(role)); o.data.materials.append(mat('under' if role == 'flight' else role)); return o
def ball(c, r, role, u=16, v=10):
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=1); uv = bm.loops.layers.uv.new('uv')
    for x in bm.verts: x.co = Vector((x.co.x*r[0]+c[0], x.co.z*r[1]+c[1], x.co.y*r[2]+c[2]))
    return outward(obj('ball', bm, role))
def build():
    P = {}
    def coat(a, t):
        s = math.sin(math.radians(a))
        if s > .02: return 'back'
        if t > .74: return 'front'
        return 'streak'
    P['body'] = body_mesh([(-.60, .030, .030, .022, .020), (-.52, .022, .075, .050, .052), (-.40, .010, .112, .086, .088), (-.26, .0, .145, .115, .120), (-.10, -.004, .176, .140, .150), (.06, .0, .194, .155, .172), (.20, .010, .190, .155, .172), (.32, .034, .164, .142, .150), (.42, .062, .134, .122, .124), (.50, .084, .112, .104, .102), (.58, .095, .098, .092, .092)], 40, coat, (3, 3.6))
    def face(a, t):
        s = math.sin(math.radians(a)); side = abs(math.cos(math.radians(a)))
        if s > (.12 if t < .45 else .02): return 'dark'
        if .52 < t < .72 and side > .42: return 'cheek'    # the moustache mark
        return 'front'
    H = body_mesh([(-.15, -.035, .100, .092, .088), (-.08, -.012, .122, .112, .108), (0, .004, .132, .120, .116), (.07, .006, .126, .112, .106), (.13, -.002, .104, .090, .086), (.175, -.014, .074, .062, .062), (.200, -.020, .052, .044, .046)], 36, face, (3.4, 1.5))
    B = [H]
    # beak: cere, hook with a tooth, lower half
    def horn(rings, role):
        bm = bmesh.new(); bm.loops.layers.uv.new('uv'); g = [[bm.verts.new((math.cos(2*math.pi*k/16)*rx, y+math.sin(2*math.pi*k/16)*ry, z)) for k in range(16)] for z, y, rx, ry in rings]
        for a, b in zip(g, g[1:]):
            for k in range(16): bm.faces.new((a[k], a[(k+1) % 16], b[(k+1) % 16], b[k]))
        bm.faces.new(g[0]); bm.faces.new(g[-1]); return outward(obj('horn', bm, role))
    B.append(horn([(.170, -.012, .055, .046), (.195, -.012, .047, .042), (.218, -.014, .040, .037), (.224, -.016, .036, .034)], 'yellow')); B.append(horn([(.215, -.014, .036, .034), (.238, -.018, .031, .031), (.258, -.028, .025, .027), (.273, -.044, .018, .022), (.281, -.063, .010, .015), (.283, -.082, .003, .006)], 'beak')); B.append(horn([(.185, -.046, .030, .012), (.220, -.050, .024, .011), (.244, -.052, .014, .007)], 'beak'))
    for s in (-1, 1): B.append(ball((s*.020, -.003, .222), (.0055, .0055, .005), 'black', 8, 6))
    E = []
    for s in (-1, 1):
        c = Vector((s*.094, .030, .088)); n = Vector((s*.90, .10, .42)).normalized(); q = n.to_track_quat('Z', 'Y')
        def disc(r, off, role, h=.4): bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=10, radius=1); bm.loops.layers.uv.new('uv'); [setattr(v, 'co', c+n*off+q @ Vector((v.co.x*r, v.co.y*r, v.co.z*r*h))) for v in bm.verts]; return outward(obj('d', bm, role))
        E += [disc(.0345, .008, 'yellow', .38), disc(.0265, .013, 'eye', .62)]; g = c+n*.0285+Vector((-s*.002, .010, .004)); E.append(ball(g, (.0042, .0042, .0042), 'white', 8, 6))
        bm = bmesh.new(); bm.loops.layers.uv.new('uv'); br = [c+Vector((-s*.020, .022, .050)), c+Vector((s*.006, .032, .020)), c+Vector((s*.014, .030, -.012)), c+Vector((s*.012, .016, -.042))]; B.append(tube(br, .0075, 'dark', 8))
    pv = Vector((0, -.015, .180))
    for o in B[1:6]:
        for v in o.data.vertices: v.co = pv+Vector(((v.co.x-pv.x)*.84, (v.co.y-pv.y)*.80, (v.co.z-pv.z)*.74))
    P['head'] = merge('head', B); P['eyes'] = merge('eyes', E)
    # hood
    def cap(a, t): return 'trim' if int(a//15) % 6 == 0 else 'main'
    hd = body_mesh([(-.165, -.030, .108, .102, .098), (-.09, -.010, .133, .124, .118), (0, .006, .145, .132, .126), (.08, .008, .138, .123, .114), (.14, -.002, .112, .097, .090), (.182, -.012, .070, .060, .056)], 48, cap, (0, 0)); X = [hd]
    for s in (-1, 1): X.append(ball((s*.112, .026, .078), (.030, .042, .042), 'main'))
    X.append(ball((0, .150, -.01), (.016, .028, .016), 'trim')); [X.append(quill((0, .165, -.01), (math.sin(i*1.05)*.55, 1, math.cos(i*1.05)*.55), (math.cos(i*1.05), 0, -math.sin(i*1.05)), .085, .026, 2, .25, role='trim')) for i in range(6)]
    X += [tube([(s*.02, -.02, -.16), (s*.05, -.05, -.24), (s*.06, -.10, -.27)], .006, 'trim', 6) for s in (-1, 1)]; P['hood'] = merge('hood', X)
    # tail: twelve feathers, the middle pair on top
    T = []
    for i in range(12):
        k = (i-5.5)/5.5; a = k*math.radians(17); T.append(quill((k*.030, -.010*abs(k), .06), (math.sin(a), 0, -math.cos(a)), (math.cos(a), 0, math.sin(a)), .54-abs(k)*.030, .088, 3, .03))
    for i in range(7): k = (i-3)/3; a = k*math.radians(18); T.append(quill((k*.045, .018-.012*abs(k), .10), (math.sin(a), -.02, -math.cos(a)), (math.cos(a), 0, math.sin(a)), .25, .085, 2, .06, role='cback')); T.append(quill((k*.045, -.028+.010*abs(k), .10), (math.sin(a), .03, -math.cos(a)), (math.cos(a), 0, math.sin(a)), .23, .085, 2, -.03, role='cfront'))
    P['tail'] = merge('tail', T)
    # right wing (+x); the game mirrors it. arm: shoulder to wrist .52, hand: wrist to tip
    X = Vector((1, 0, 0)); Bk = Vector((0, 0, -1)); W = []
    def limb(sec, role):
        bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); g = [[bm.verts.new((x, y+math.sin(2*math.pi*k/16)*ry, z+math.cos(2*math.pi*k/16)*rz)) for k in range(16)] for x, y, z, rz, ry in sec]; ns = []
        for i, (a, b) in enumerate(zip(g, g[1:])):
            for k in range(16):
                f = bm.faces.new((a[k], a[(k+1) % 16], b[(k+1) % 16], b[k])); n = role if math.sin(2*math.pi*(k+.5)/16) > -.05 else 'under2'
                if n not in ns: ns.append(n)
                f.material_index = ns.index(n)
                for l, (kk, ii) in zip(f.loops, ((k, i), (k+1, i), (k+1, i+1), (k, i+1))): l[uv].uv = (ii*.16, -1-kk/16*1.4)
        bm.faces.new(g[0]); bm.faces.new(g[-1]); o = obj('limb', bm); [o.data.materials.append(mat('front' if n == 'under2' else n)) for n in ns]; return outward(o)
    W.append(limb([(-.06, -.005, -.03, .085, .040), (.03, 0, -.02, .100, .044), (.14, .004, .0, .088, .034), (.27, .006, .018, .070, .026), (.40, .004, .025, .055, .021), (.52, 0, .020, .042, .017), (.56, 0, .012, .020, .010)], 'back'))
    def fan(L, n, x0, x1, a0, a1, l0, l1, w0, w1, kind, y, role, z=-.03, bend=.05, curl=0, dy=0):
        for j in range(n):
            f = j/(n-1); q = math.radians(a0+(a1-a0)*f); d = Vector((math.sin(q), 0, -math.cos(q))); s = Vector((math.cos(q), 0, math.sin(q))); L.append(quill((x0+(x1-x0)*f, y-j*.0012+dy*f, z+.02*f), d, s, l0+(l1-l0)*f, w0+(w1-w0)*f, kind, bend, curl, {'back': 'cback', 'front': 'cfront'}.get(role, role)))
    fan(W, 4, -.02, .10, -6, 0, .30, .36, .13, .12, 1, .006, 'flight'); fan(W, 11, .10, .53, 0, 13, .37, .40, .105, .092, 1, .002, 'flight')
    fan(W, 13, -.02, .53, -4, 12, .22, .21, .085, .072, 2, .016, 'back', .0, .10); fan(W, 13, .0, .52, -4, 12, .145, .13, .075, .062, 2, .026, 'back', .012, .14); fan(W, 13, .0, .50, -4, 12, .085, .075, .066, .055, 2, .031, 'back', .030, .20)
    fan(W, 11, .0, .52, -4, 12, .20, .19, .088, .076, 2, -.018, 'front', .0, -.05); fan(W, 11, .0, .52, -4, 12, .12, .11, .080, .068, 2, -.024, 'front', .015, -.08); P['arm'] = merge('arm', W); W = []
    W.append(limb([(-.05, 0, -.005, .042, .018), (.06, 0, .0, .038, .015), (.18, 0, -.008, .028, .011), (.30, 0, -.028, .016, .007), (.36, 0, -.045, .005, .004)], 'back'))
    for j in range(10):
        f = j/9; q = math.radians(16+66*f**1.05); d = Vector((math.sin(q), 0, -math.cos(q))); s = Vector((math.cos(q), 0, math.sin(q))); ln = [.41, .435, .47, .51, .555, .60, .64, .665, .665, .60][j]; W.append(quill((.0+f*.31, -.002-j*.0016, -.018-.03*f), d, s, ln, .098-.040*f, 0, .035, -.03))
    fan(W, 9, .0, .30, 18, 74, .235, .26, .075, .046, 2, .012, 'back', -.005, .08); fan(W, 8, .0, .27, 20, 70, .14, .15, .062, .040, 2, .019, 'back', .008, .10); fan(W, 8, .0, .28, 20, 72, .20, .21, .072, .046, 2, -.014, 'front', -.003, -.05); P['hand'] = merge('hand', W)
    # the closed wing lies on the flank: rows of feathers like roof tiles, the long ones cross over the tail
    C = []; flank = [(.36, .150, .135), (.20, .200, .160), (.02, .205, .162), (-.16, .188, .150), (-.34, .150, .120), (-.52, .110, .085), (-.75, .070, .06), (-1.0, .03, .04)]
    def on(z, a, lift):
        for (z0, x0, y0), (z1, x1, y1) in zip(flank, flank[1:]):
            if z >= z1: t = (z0-z)/(z0-z1); break
        else: t = 1
        x, y = x0+(x1-x0)*t, y0+(y1-y0)*t; q = math.radians(a); return Vector((math.cos(q)*(x+lift), .0+math.sin(q)*(y+lift), z))
    def tile(z, a, ln, w, kind, lift, role, da=0):
        p, e = on(z, a, lift), on(z-ln, a+da, lift*.8); q = math.radians(a); side = Vector((-math.sin(q), math.cos(q), 0)); d = e-p; o = quill(p, d, side, d.length, w, kind, 0, 0, role)
        if role == 'flight': o.data.materials[1] = o.data.materials[0]
        mid = on(z-ln*.5, a+da*.5, lift)-(p+e)*.5
        for v in o.data.vertices: t = min(1, max(0, (v.co-p).dot(d)/d.length_squared)); v.co += mid*(4*t*(1-t))
        C.append(o)
    for i in range(8): tile(-.10-i*.012, 6+i*7.5, .70-i*.030, .060, 0, .010+i*.0015, 'flight', 14-i*1.2)
    for i in range(9): tile(.10-i*.018, -14+i*10, .42, .092, 1, .022+i*.0012, 'flight', 9-i)
    for k, (z, n, a0, st, ln, w) in enumerate(((.10, 9, -24, 12, .24, .088), (.18, 9, -26, 12, .20, .080), (.25, 9, -28, 12, .17, .076), (.31, 8, -26, 13, .15, .074), (.36, 7, -20, 14, .13, .070))):
        for i in range(n): tile(z-.02*abs(i-n/2+.5)/n, a0+i*st+(6 if k % 2 else 0), ln, w, 2, .034+k*.004-(.010 if k > 3 else 0), 'cback')
    P['closed'] = merge('closed', C)
    # legs: feathered thigh, scaled shank, four toes with claws
    L = []
    for s in (-1, 1):
        x = s*.085; bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); g = [[bm.verts.new((x+math.cos(2*math.pi*k/16)*r, y, math.sin(2*math.pi*k/16)*r*1.12)) for k in range(16)] for y, r in ((.12, .035), (.06, .066), (-.02, .088), (-.10, .080), (-.17, .055), (-.215, .034), (-.225, .020))]
        for i, (a, b) in enumerate(zip(g, g[1:])):
            for k in range(16):
                f = bm.faces.new((a[k], a[(k+1) % 16], b[(k+1) % 16], b[k]))
                for l, (kk, ii) in zip(f.loops, ((k, i), (k+1, i), (k+1, i+1), (k, i+1))): l[uv].uv = (kk/16*1.2, -1-ii*.32)
        L.append(outward(obj('th', bm, 'streak')))
        L.append(lathe([(-.21, .0), (-.21, .021), (-.24, .020), (-.30, .019), (-.365, .021), (-.385, .026), (-.40, .018), (-.402, 0)], lambda k: 'yellow', 14, 'y')); [setattr(v, 'co', v.co+Vector((x, 0, 0))) for v in L[-1].data.vertices]; L[-1].data.uv_layers.new(name='uv'); outward(L[-1])
        L.append(lathe([(-.27, .020), (-.27, .029), (-.315, .029), (-.315, .020)], lambda k: 'main', 16, 'y')); [setattr(v, 'co', v.co+Vector((x, 0, 0))) for v in L[-1].data.vertices]; outward(L[-1]); L.append(tube([(x+.024*math.sin(a), -.29, .024*math.cos(a)+.006) for a in (0, .1)], .004, 'trim', 6))
        for a, ln in ((-34, .115), (0, .135), (34, .110), (178, .085)):
            q = math.radians(a+s*4); D = Vector((math.sin(q), 0, math.cos(q))); b0 = Vector((x, -.388, 0)); pts = [b0, b0+D*ln*.35+Vector((0, .010, 0)), b0+D*ln*.7+Vector((0, .002, 0)), b0+D*ln+Vector((0, -.006, 0))]
            for i, (p, w) in enumerate(zip(pts, pts[1:])): L.append(tube([p, w], .0125-.002*i, 'yellow', 8)); L.append(ball(w, (.0135-.002*i, .012-.002*i, .0135-.002*i), 'yellow', 8, 6))
            e = pts[-1]; bm = bmesh.new(); cu = [(0, .004, .0085), (.018, .006, .0070), (.034, -.004, .0048), (.043, -.020, .0012)]; g = [[bm.verts.new(e+D*u+Vector((0, h, 0))+(D.cross(Vector((0, 1, 0)))*math.cos(k*math.pi/4)+Vector((0, 1, 0))*math.sin(k*math.pi/4))*r) for k in range(8)] for u, h, r in cu]
            for a1, b1 in zip(g, g[1:]):
                for k in range(8): bm.faces.new((a1[k], a1[(k+1) % 8], b1[(k+1) % 8], b1[k]))
            L.append(outward(obj('claw', bm, 'beak')))
        L.append(tube([(x+s*.02, -.30, -.02), (x+s*.035, -.36, -.05), (x+s*.03, -.50, -.045), (x+s*.02, -.60, -.03)], .0045, 'trim', 6))
    P['legs'] = merge('legs', L); return P
if __name__ == '__main__':
    fresh(); P = build(); parts = []
    for n, o in P.items():
        d = data(o, ROLES); T = [] if n in ('eyes',) else [tree([o])]; d['A'] = np.clip(occlusion(d['P'], d['N'], T, .07 if n in ('tail', 'arm', 'hand', 'closed') else .10)*.75+.25, 0, 1); parts.append((n, d))
    write(sys.argv[1], parts)
