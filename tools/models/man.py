"""The men: bodies from the CC0 MakeHuman data (exported once with ara3d, tools/models/people), thobe and ghutra are ours, folded by a cloth simulation."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
from mathutils.kdtree import KDTree
ROLES = ['skin', 'hair', 'thobe', 'ghutra', 'agal', 'sole', 'strap', 'glove', 'button', 'cap']
BONES = ['Body', 'Head', 'ArmR', 'ForeR', 'ArmL', 'ForeL', 'LegR', 'ShinR', 'LegL', 'ShinL']
SRC = sys.argv[1]; OUT = sys.argv[2]; TEX = sys.argv[3]
M = Matrix(((-1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))   # Blender person looking at -y -> Unity numbers

def group(n):
    s = 'L' if n.startswith('Left') else 'R'
    if n in ('Head', 'HeadTop_End', 'Jaw', 'LeftEye', 'RightEye'): return 1
    if 'ForeArm' in n or 'Hand' in n: return 5 if s == 'L' else 3
    if n in ('LeftArm', 'RightArm'): return 4 if s == 'L' else 2
    if 'UpLeg' in n: return 8 if s == 'L' else 6
    if n in ('LeftLeg', 'RightLeg') or 'Foot' in n or 'Toe' in n: return 9 if s == 'L' else 7
    return 0
def person(path):
    bpy.ops.import_scene.gltf(filepath=path); arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][-1]; o = [c for c in bpy.data.objects if c.type == 'MESH' and not c.name.startswith('Icosphere') and not c.name.startswith('person')][-1]
    J = {b.name: M @ (arm.matrix_world @ b.head_local) for b in arm.data.bones}; J['tipR'] = M @ (arm.matrix_world @ arm.data.bones['RightHandMiddle1'].head_local)
    gi = [group(g.name) for g in o.vertex_groups]; W = np.zeros((len(o.data.vertices), 10))
    for v in o.data.vertices:
        for g in v.groups: W[v.index, gi[g.group]] += g.weight
    W /= np.maximum(W.sum(1, keepdims=True), 1e-6)
    me = o.data; mw = o.matrix_world.copy(); o.modifiers.clear(); o.parent = None; o.matrix_world = Matrix(); me.transform(M @ mw); me.flip_normals(); a = me.attributes.new('bw', 'FLOAT', 'POINT') if False else None
    for k in range(10): t = me.attributes.new('w%d' % k, 'FLOAT', 'POINT'); t.data.foreach_set('value', W[:, k].astype('f4'))
    for x in [x for x in bpy.data.objects if x is not o and x.name != 'person' and (x.type == 'ARMATURE' or x.name.startswith('Icosphere'))]: bpy.data.objects.remove(x)
    o.name = 'person'; return o, J
def weights(o):
    n = len(o.data.vertices); W = np.zeros((n, 10), 'f4')
    for k in range(10):
        a = o.data.attributes.get('w%d' % k)
        if a: b = np.zeros(n, 'f4'); a.data.foreach_get('value', b); W[:, k] = b
    return W
def pack(W):
    i = np.argsort(-W, 1)[:, :2]; a = W[np.arange(len(W)), i[:, 0]]; b = W[np.arange(len(W)), i[:, 1]]; return np.stack([i[:, 0], i[:, 1], np.round(b/np.maximum(a+b, 1e-6)*255)], 1).astype('u1')
def pick(o, names, name):
    """New object from some materials."""
    c = o.copy(); c.data = o.data.copy(); bpy.context.scene.collection.objects.link(c); c.name = name; idx = [i for i, m in enumerate(c.data.materials) if m.name.split('.')[0] in names]; bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index not in idx], context='FACES'); bm.to_mesh(c.data); bm.free(); return c
def soft(o):
    me = o.data
    if 'custom_normal' in me.attributes: me.attributes.remove(me.attributes['custom_normal'])
    if 'sharp_edge' in me.attributes: me.attributes.remove(me.attributes['sharp_edge'])
    if 'sharp_face' in me.attributes: me.attributes.remove(me.attributes['sharp_face'])
    me.polygons.foreach_set('use_smooth', [True]*len(me.polygons)); return o
def thin(o, n):
    m = o.modifiers.new('t', 'TRIANGULATE'); bake(o); k = len(o.data.polygons)
    if k > n: m = o.modifiers.new('d', 'DECIMATE'); m.ratio = n/k; bake(o)
    return o

def thobe(o, J, body):
    """The tailored robe, let out below the chest and in the sleeves, then left to hang."""
    t = pick(o, ['Thobe (white robe)', 'Thobe'], 'thobe'); neck = J['Neck'].y; soft(t); bm = bmesh.new(); bm.from_mesh(t.data); lows = {}
    for f in bm.faces: lows[f.material_index] = min(lows.get(f.material_index, 9), f.calc_center_median().y)
    tops = {i: max(f.calc_center_median().y for f in bm.faces if f.material_index == i) for i in lows}; up = [i for i in lows if tops[i] > 1.4 and lows[i] < 1.3]; sk = [i for i in lows if lows[i] < .15 and tops[i] > .8]; seam = (min(lows[i] for i in up)+max(tops[i] for i in sk))/2
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in up and f.calc_center_median().y < seam and abs(f.calc_center_median().x) < .25 or f.material_index in sk and f.calc_center_median().y > seam-.012], context='FACES'); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004)
    edge = [e for e in bm.edges if e.is_boundary and abs((e.verts[0].co.y+e.verts[1].co.y)/2-seam) < .06 and abs(e.verts[0].co.x) < .25]; bmesh.ops.bridge_loops(bm, edges=edge)
    bm.verts.index_update(); seen = set(); big = []
    for v in bm.verts:
        if v in seen: continue
        st = [v]; seen.add(v); c = []
        while st:
            x = st.pop(); c.append(x)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y not in seen: seen.add(y); st.append(y)
        big.append(c)
    big.sort(key=len); print('robe pieces', [len(c) for c in big]); keep = bm.copy(); far = [c for c in big[:-1] if min(v.co.y for v in c) > 1.0]; ids = {v.index for c in far for v in c}; bmesh.ops.delete(bm, geom=[v for c in big[:-1] for v in c], context='VERTS')
    keep.verts.ensure_lookup_table(); bmesh.ops.delete(keep, geom=[v for v in keep.verts if v.index not in ids], context='VERTS'); keep.normal_update(); nk = neck
    for v in keep.verts:
        if v.co.y < 1.3: v.co += v.normal*.0045
    trim = obj('trim', keep, 'thobe'); trim.data.materials.clear(); trim.data.materials.append(mat('thobe'))
    bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > .022], cuts=1, use_grid_fill=True); bmesh.ops.triangulate(bm, faces=bm.faces); bm.normal_update(); cz = J['Hips'].z
    A = {s: (J[s+'Arm'], J[s+'ForeArm'], J[s+'Hand']) for s in ('Left', 'Right')}
    for v in bm.verts:
        arm = abs(v.co.x) > .19 and v.co.y > .98; y = v.co.y
        if arm:
            q = min(1, max(0, (abs(v.co.x)-.20)/.10))*min(1, max(0, (min((v.co-A[s][2]).length for s in A)-.09)/.10)); v.co += v.normal*.013*q
        else:
            q = min(1, max(0, (1.40-y)/.45)); d = Vector((v.co.x, 0, v.co.z-cz)); an = math.atan2(d.x, d.z); d.normalize(); low = min(1, max(0, (1.0-y)/.8)); v.co += d*(q*.020+low*(.022+.013*math.sin(an*9+.8)+.008*math.sin(an*17)))
    bm.to_mesh(t.data); bm.free(); t.data.materials.clear(); t.data.materials.append(mat('thobe')); g = t.vertex_groups.new(name='pin')
    for v in t.data.vertices:
        y = v.co.y; near = min((v.co-J[s+'Hand']).length for s in ('Left', 'Right')); w = min(1, max(0, (y-(neck-.22))/.08)) if abs(v.co.x) < .20 else .35
        if near < .10: w = .85
        if w > .02: g.add([v.index], w, 'REPLACE')
    solid = body.copy(); solid.data = body.data.copy(); bpy.context.scene.collection.objects.link(solid); solid.modifiers.new('c', 'COLLISION'); solid.collision.thickness_outer = .006; solid.collision.cloth_friction = 10
    simulate(t, 30, mass=.30, bend=.25, quality=8, tension=20); bpy.data.objects.remove(solid)
    m = t.modifiers.new('s', 'SMOOTH'); m.factor = .4; m.iterations = 3; bake(t); thin(t, 9000); return merge('thobe', [t, thin(trim, 900)])
def simulate(o, frames, mass=.3, bend=.1, quality=8, tension=15, shrink=0, selfhit=False, stiffpin=1.0):
    sc = bpy.context.scene; sc.frame_start = 1; sc.frame_end = frames+1; sc.gravity = (0, -9.81, 0); m = o.modifiers.new('cloth', 'CLOTH'); s = m.settings; s.quality = quality; s.mass = mass; s.tension_stiffness = tension; s.compression_stiffness = tension*.6; s.shear_stiffness = 4; s.bending_stiffness = bend; s.air_damping = 2.2; s.tension_damping = 12; s.compression_damping = 12; s.shear_damping = 10; s.shrink_min = shrink; s.vertex_group_mass = 'pin'
    if o.data.shape_keys and 'flat' in o.data.shape_keys.key_blocks: s.rest_shape_key = o.data.shape_keys.key_blocks['flat']
    s.pin_stiffness = stiffpin; c = m.collision_settings; c.collision_quality = 4; c.distance_min = .005; c.use_self_collision = selfhit; c.self_distance_min = .004; m.point_cache.frame_start = 1; m.point_cache.frame_end = frames+1
    for f in range(1, frames+2): sc.frame_set(f)
    bake(o); sc.frame_set(1)

def robe_weights(t, J, body):
    """Cloth follows the body near it; the skirt follows the legs softly."""
    W = weights(body); k = KDTree(len(body.data.vertices)); [k.insert(v.co, v.index) for v in body.data.vertices]; k.balance(); R = np.zeros((len(t.data.vertices), 10), 'f4'); hip = J['LeftUpLeg'].y
    for v in t.data.vertices:
        for co, i, d in k.find_n(v.co, 6): R[v.index] += W[i]/(d+.01)
        r = R[v.index]; r /= r.sum()
        if v.co.y < hip+.02 and r[2:6].sum() < .5:
            q = min(1, max(0, (hip+.02-v.co.y)/.62)); q = q*q*(3-2*q)*.62; s = min(1, max(0, (v.co.x+.16)/.32)); r[:] = 0; r[0] = 1-q; r[6] = q*s; r[8] = q*(1-s)
    return R

def limits(W, n):
    """Two bones and their share; leg pairs next to the middle keep the body."""
    return pack(W)

# ---- ghutra ---------------------------------------------------------------------------------------------------------
def drape(J, solids, wrap, crown):
    """A folded square laid on the head as an open bell, then left to fall. For the tied ways the taken ends are cut and sewn on as bands."""
    n = 104; bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); fl = bm.verts.layers.float_vector.new('flat'); grid = {}; c = crown; fz = .118; H = .84; ry = .119; rx, rz = .0935, .112; m = n/2; F = {}
    for j in range(n//2+1):
        for i in range(-n//2, n//2+1):
            if abs(i) > n//2-j: continue
            x = i/m*H; z = fz-j/m*H; d = math.hypot(x, z); a = math.atan2(x, z); ex = 1/math.sqrt((math.sin(a)/rx)**2+(math.cos(a)/rz)**2); arc = ex*1.36
            if d < arc: q = d/arc*math.pi/2; p = Vector((math.sin(a)*math.sin(q)*ex, math.cos(q)*ry, math.cos(a)*math.sin(q)*ex)); f = 0
            else:
                f = d-arc; e = math.atan2(math.sqrt(max(0, d*d-fz*fz)), fz) if abs(a) > .3 else abs(a); e = min(e, 1.55); k = (abs(a)-e)/(math.pi-e) if abs(a) > e else 0; aa = math.copysign(.86+(math.pi-.86)*max(0, min(1, k)), a) if f > 0 else a
                mixf = min(1, f/.05); aa = a+(aa-a)*mixf; h = f if f < .07 else .07; o = max(0, f-.07); st = min(1, max(0, (abs(aa)-.86)/1.1)); st = st*st*(3-2*st); slope = .62+.18*st; w = ex+h*.12+o*slope; p = Vector((math.sin(aa)*w, -h-o*math.sqrt(1-slope*slope), math.cos(aa)*w+o*.10*(1-st)))
            grid[i, j] = bm.verts.new(c+p); grid[i, j][fl] = (x, 0, z); F[i, j] = (f, a)
    def cut(k):
        f, a = F[k]; s = 1 if a > 0 else -1; return f > .085 and abs(k[0]) > k[1]*1.25 and (wrap == 2 or wrap in (1, 4) and s > 0)
    for (i, j) in list(grid):
        for tri in (((i, j), (i+1, j), (i, j+1)), ((i+1, j), (i+1, j+1), (i, j+1))):
            if all(k in grid for k in tri) and not all(cut(k) for k in tri):
                f = bm.faces.new([grid[k] for k in tri])
                for l, (a, b) in zip(f.loops, tri): l[uv].uv = ((a/m*H)/1.22+.5, (b/m*H)/1.22)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS'); bm.normal_update()
    if sum((f.normal.y*f.calc_area() for f in bm.faces if f.calc_center_median().y > c.y)) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    o = obj('ghutra', bm, 'ghutra'); g = o.vertex_groups.new(name='pin')
    for v in o.data.vertices:
        h = v.co.y-c.y
        if h > .020: g.add([v.index], 1, 'REPLACE')
        elif h > -.035 and v.co.z > c.z-.02: g.add([v.index], .6, 'REPLACE')
    A = o.data.attributes['flat'].data; o.shape_key_add(name='Basis'); fk = o.shape_key_add(name='flat'); fk.value = 0
    for v in o.data.vertices: fk.data[v.index].co = A[v.index].vector
    for s in solids: s.modifiers.new('c', 'COLLISION'); s.collision.thickness_outer = .007; s.collision.cloth_friction = 35; s.collision.damping = .7
    simulate(o, 52, mass=.18, bend=.035, quality=9, tension=14, selfhit=True)
    for s in solids: s.modifiers.clear()
    k = o.modifiers.new('s', 'SMOOTH'); k.factor = .4; k.iterations = 2; bake(o); soft(o); V = lambda *p: c+Vector(p)
    if wrap == 1: B = [band([V(.090, -.045, .055), V(.106, .005, .035), V(.109, .052, .020), V(.076, .093, .008), V(.03, .1165, .0), V(-.03, .1165, -.005), V(-.076, .093, -.005), V(-.110, .05, -.005), V(-.122, -.05, .0), V(-.135, -.14, .015), V(-.140, -.215, .055), V(-.138, -.30, .092), V(-.135, -.42, .100)], [.03, .05, .06, .065, .065, .063, .06, .058, .06, .065, .07, .078, .085], c)]
    elif wrap == 2: B = [band([V(s*.088, -.050, .050), V(s*.106, .010, .035), V(s*.108, .060, .020+q), V(s*.070, .100, .005+q), V(s*.01, .118+q, -.01), V(-s*.055, .106, -.03), V(-s*.088, .080, -.050)], [.03, .048, .055, .058, .055, .045, .025], c) for s, q in ((1, 0), (-1, .008))]
    elif wrap == 4: B = [band([V(.092, -.01, .040), V(.098, -.055, .060), V(.070, -.088, .112), V(.0, -.098, .140), V(-.070, -.088, .112), V(-.103, -.070, .045), V(-.108, -.060, -.03), V(-.070, -.06, -.115)], [.025, .040, .050, .054, .050, .042, .04, .03], c+Vector((0, -.09, 0)))]
    else: B = []
    if wrap == 4: B.append(band([V(.10, -.13, .02), V(.075, -.165, .105), V(0, -.178, .135), V(-.08, -.165, .105), V(-.115, -.15, .02), V(-.07, -.15, -.09), V(.06, -.15, -.09), V(.10, -.13, .02)], [.035, .042, .046, .042, .035, .032, .032, .035], c+Vector((0, -.16, 0)), 1.8))
    return merge('ghutra', [o]+B) if B else o

def spline(P, n):
    out = []; k = len(P)-1
    for i in range(n):
        t = i/(n-1)*k; a = min(int(t), k-1); u = t-a; p0, p1, p2, p3 = P[max(a-1, 0)], P[a], P[a+1], P[min(a+2, k)]; out.append((p1*2+(p2-p0)*u+(p0*2-p1*5+p2*4-p3)*u*u+(p1*3-p0-p2*3+p3)*u**3)*.5)
    return out
def band(way, half, centre, puff=1.0):
    """Gathered cloth along a way, lying on the head: folds run along it."""
    n = 46; T = 20; P = spline(way, n); hw = [x.x for x in spline([Vector((h, 0, 0)) for h in half], n)]; bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); g = []; run = 0
    for i in range(n):
        t = (P[min(i+1, n-1)]-P[max(i-1, 0)]).normalized(); o = P[i]-centre; o = (o-t*o.dot(t)).normalized(); s = t.cross(o); row = []
        for j in range(T):
            b = 2*math.pi*j/T; x = math.cos(b); y = math.sin(b); fold = .0045*math.sin(x*8.5+i*.09)+.0025*math.sin(x*15-i*.13); thick = (.0075*puff*(1-abs(x)**3*.8)+(fold if y > 0 else 0)*(1-x*x*.6)); row.append(bm.verts.new(P[i]+s*x*hw[i]+o*(y*thick+.004)-o*x*x*hw[i]*.36))
        run += (P[i]-P[max(i-1, 0)]).length; g.append((row, run))
    for (a, u), (b, w) in zip(g, g[1:]):
        for j in range(T):
            f = bm.faces.new((a[j], b[j], b[(j+1) % T], a[(j+1) % T]))
            for l, (jj, r) in zip(f.loops, ((j, u), (j, w), (j+1, w), (j+1, u))): q = abs(jj/T*2-1); l[uv].uv = (r/1.22+.1, q*.16+.20)
    bm.faces.new(g[0][0]); bm.faces.new(g[-1][0]); return outward(obj('band', bm, 'ghutra'))

def fringe(o):
    """Short tassels on the open edges."""
    bm = bmesh.new(); bm.from_mesh(o.data); uv = bm.loops.layers.uv.active; P = []
    out = bmesh.new(); ou = out.loops.layers.uv.new('uv')
    for e in bm.edges:
        if not e.is_boundary: continue
        l = e.link_loops[0]; u = [l[uv].uv, l.link_loop_next[uv].uv]
        if max(u[0].y, u[1].y) < .02: continue
        a, b = l.vert.co, l.link_loop_next.vert.co; f = e.link_faces[0]; m = (a+b)/2; d = (m-f.calc_center_median()).normalized()*.55+Vector((0, -.75, 0)); d = d.normalized()*.030; q = [out.verts.new(p) for p in (a, b, b+d, a+d)]; g = out.faces.new(q); k = (hash((round(m.x, 3), round(m.y, 3))) % 4)/4
        for lo, t in zip(g.loops, ((k, 1), (k+.25, 1), (k+.25, 0), (k, 0))): lo[ou].uv = (.755+t[0]*.24, .005+t[1]*.115)
    bm.free(); return obj('fringe', out, 'hair', False)

def turban(c):
    P = []; rnd = np.random.RandomState(4)
    for q in range(5):
        tilt = Matrix.Rotation(math.radians((1 if q % 2 else -1)*(13-q)), 3, 'Z') @ Matrix.Rotation(math.radians(-6+(q % 3)*5), 3, 'X'); R = .112-.005*q; h = .008+q*.0145; bm = bmesh.new(); S, T = 72, 18; uv = bm.loops.layers.uv.new('uv'); ph = rnd.rand()*6; g = []
        for i in range(S):
            a = 2*math.pi*i/S; tw = a*1.0+ph; w = .030*(1+.12*math.sin(a*3+ph)); row = []
            for j in range(T): b = 2*math.pi*j/T; r = w*(1+.16*math.sin(b*5+tw*4)+.07*math.sin(b*9-tw*7)); p = Vector((math.sin(a)*(R*.90+math.cos(b)*r*.72), math.sin(b)*r*1.05, math.cos(a)*(R*1.08+math.cos(b)*r*.72))); row.append(bm.verts.new(c+tilt @ p+Vector((0, h+.040, 0))))
            g.append(row)
        for i in range(S):
            for j in range(T):
                f = bm.faces.new((g[i][j], g[(i+1) % S][j], g[(i+1) % S][(j+1) % T], g[i][(j+1) % T]))
                for l, (a, b) in zip(f.loops, ((i, j), (i+1, j), (i+1, j+1), (i, j+1))): l[uv].uv = (a/S*.62+q*.09, .2+b/T*.14+a/S*.25)
        P.append(outward(obj('t', bm, 'ghutra')))
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('uv'); g = [[bm.verts.new(c+Vector((.055+(i-4)*.017*(1+j*.05)+.01*math.sin(j*.6), .0-j*.030, -.128-.012*math.sin(i*1.7+j*.35)-.010*j+.0009*j*j))) for i in range(9)] for j in range(13)]
    for j in range(12):
        for i in range(8):
            f = bm.faces.new((g[j][i], g[j+1][i], g[j+1][i+1], g[j][i+1]))
            for l, (a, b) in zip(f.loops, ((i, j), (i, j+1), (i+1, j+1), (i+1, j))): l[uv].uv = (a*.02, .5-b*.03)
    P.append(obj('t', bm, 'ghutra')); bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=12, radius=1)
    for v in bm.verts: v.co = c+Vector((v.co.x*.090, v.co.z*.118+.01, v.co.y*.108))
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.y < c.y+.045], context='VERTS'); P.append(outward(obj('t', bm, 'ghutra'))); return merge('turban', P)

def agal(c, tilt=-5, out=0.0):
    P = []; R = Matrix.Rotation(math.radians(tilt), 3, 'X')
    for q in range(2):
        pts = [c+R @ Vector((math.sin(a)*(.0965+out), q*.0205, math.cos(a)*(.1145+out)))+Vector((0, .040, -.002)) for a in [i*2*math.pi/56 for i in range(56)]]; bm = bmesh.new(); S, T = 56, 10; g = []
        for i in range(S):
            t = (pts[(i+1) % S]-pts[i-1]).normalized(); u = Vector((0, 1, 0)); s = t.cross(u).normalized(); u = s.cross(t); g.append([bm.verts.new(pts[i]+(s*math.cos(2*math.pi*j/T)+u*math.sin(2*math.pi*j/T))*.0108*(1+.05*((i+j) % 2))) for j in range(T)])
        for i in range(S):
            for j in range(T): bm.faces.new((g[i][j], g[(i+1) % S][j], g[(i+1) % S][(j+1) % T], g[i][(j+1) % T]))
        P.append(outward(obj('a', bm, 'agal')))
    return merge('agal', P)

def small(o, n):
    c = o.copy(); c.data = o.data.copy(); bpy.context.scene.collection.objects.link(c); return thin(c, n)

if __name__ == '__main__':
    parts = []; info = open(OUT.replace('.bytes', '_joints.txt'), 'w'); quick = 'quick' in sys.argv
    for f, src in enumerate(['n1', 'n2', 'n3']):
        fresh(); o, J = person(SRC+'/'+src+'.glb'); o.name = 'dressed'
        for m in o.data.materials: print(m.name, end=' ')
        nude, J = person(SRC+'/'+src+'b.glb'); whole = pick(nude, ['Skin'], 'whole'); top = max(v.co.y for v in whole.data.vertices); crown = Vector((0, top-.108, 0)); hd = [v.co for v in whole.data.vertices if v.co.y > top-.12]; crown.z = (max(p.z for p in hd if p.y > top-.09)+min(p.z for p in hd))/2; hw = max(p.x for p in hd); print('top', top, 'crown', crown, 'half width', hw, 'depth', (max(p.z for p in hd if p.y > top-.09)-min(p.z for p in hd))/2)
        robe = thobe(o, J, whole)
        # what can be seen: head, neck, hands, feet
        W = weights(whole); see = pick(nude, ['Skin'], 'see'); wh = J['LeftHand'], J['RightHand']; bm = bmesh.new(); bm.from_mesh(see.data); neck = J['Neck'].y
        bmesh.ops.delete(bm, geom=[q for q in bm.faces if not (q.calc_center_median().y > neck-.11 and abs(q.calc_center_median().x) < .13 or q.calc_center_median().y < .34 or min((q.calc_center_median()-h).length for h in wh) < .26 and abs(q.calc_center_median().x) > .34)], context='FACES'); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS'); bm.to_mesh(see.data); bm.free()
        see.data.materials.clear(); see.data.materials.append(mat('skin')); hair = pick(o, ['Beard', 'Eyebrows', 'Eyelashes', 'Eyes', 'Mustache'], 'hair')
        names = [m.name.split('.')[0] for m in hair.data.materials]; box4 = {'Beard': (.755, .13, .06, .06), 'Mustache': (.755, .13, .06, .06), 'Eyebrows': (.755, .25, .24, .24), 'Eyelashes': (.755, .50, .24, .24), 'Eyes': (.755, .755, .24, .24)}; uvl = hair.data.uv_layers.active.data; ev = set()
        for p in hair.data.polygons:
            n = names[p.material_index]; b = box4[n]
            for l in p.loop_indices: u = uvl[l].uv; uvl[l].uv = (b[0]+(u.x % 1.0001)*b[2], b[1]+(u.y % 1.0001)*b[3])
        eyes = pick(hair, ['Eyes'], 'eyes'); eyes.data.materials.clear(); eyes.data.materials.append(mat('skin'))
        hs = pick(hair, [n for n in names if n != 'Eyes' and n in box4], 'hs'); hs.data.materials.clear(); hs.data.materials.append(mat('hair'))
        for l in see.data.uv_layers.active.data: l.uv = (l.uv.x*.75, .25+l.uv.y*.75)
        thin(see, 9500); brow = pick(hair, ['Eyebrows', 'Eyelashes'], 'brow'); brow.data.materials.clear(); brow.data.materials.append(mat('hair')); thin(brow, 900); bd0 = pick(hair, ['Beard', 'Mustache'], 'beard'); bd0.data.materials.clear(); bd0.data.materials.append(mat('hair')); thin(bd0, 3600); bpy.data.objects.remove(hs); hs = merge('hair', [brow, bd0]) if len(bd0.data.polygons) else brow; shoe = pick(o, ['Sandal soles', 'Sandal straps'], 'shoe'); ns = [m.name for m in shoe.data.materials]; [shoe.data.materials.__setitem__(i, mat('sole' if 'soles' in n else 'strap')) for i, n in enumerate(ns)]; thin(shoe, 1100)
        # buttons, collar line and the glove
        fr = [v.co for v in robe.data.vertices if abs(v.co.x) < .012 and v.co.z > 0]; bt = []
        for i in range(4):
            y = neck-.070-i*.052; z = max([p.z for p in fr if abs(p.y-y) < .02] or [.12]); bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=6, radius=.0065); [setattr(v, 'co', Vector((v.co.x, v.co.y+y, v.co.z*.5+z+.002))) for v in bm.verts]; bt.append(outward(obj('b', bm, 'button')))
        bt = merge('buttons', bt); T = [tree([whole, robe])]
        R = {'skin': see, 'eyes': eyes, 'hair': hs, 'shoe': shoe, 'robe': robe, 'button': bt}
        def put(n, ob, trees, W=None, reach=.22):
            d = data(ob if n[:6] == 'fringe' else soft(ob), ROLES); d['A'] = occlusion(d['P'], d['N'], trees, reach); W = weights(ob) if W is None else W; W = W/np.maximum(W.sum(1, keepdims=True), 1e-6); d['W'] = pack(W[d['src']]); parts.append((n, d))
        for n, ob in R.items():
            w = robe_weights(ob, J, whole) if n == 'robe' else np.tile(np.eye(10, dtype='f4')[0], (len(ob.data.vertices), 1)) if n == 'button' else None
            put(n+str(f), ob, T if n != 'eyes' else [], w)
            if n in ('skin', 'hair', 'robe', 'shoe'): lo = small(ob, dict(skin=1300, hair=700, robe=1500, shoe=160)[n]); put(n+str(f)+'_far', lo, T if n != 'eyes' else [], robe_weights(lo, J, whole) if n == 'robe' else None)
        JJ = [Vector(), J['Head'], J['RightArm'], J['RightForeArm'], J['LeftArm'], J['LeftForeArm'], J['RightUpLeg'], J['RightLeg'], J['LeftUpLeg'], J['LeftLeg'], J['RightHand'], crown]
        info.flush(); info.write(' '.join('%.4f %.4f %.4f' % tuple(p) for p in JJ)+'\n')
        gl = pick(nude, ['Skin'], 'gl'); bm = bmesh.new(); bm.from_mesh(gl.data); h = J['RightHand']; e = J['RightForeArm']; bmesh.ops.delete(bm, geom=[q for q in bm.faces if (q.calc_center_median()-h).dot((h-e).normalized()) < -.045 or (q.calc_center_median()-h).length > .30], context='FACES'); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS'); bm.normal_update()
        ax = (h-e).normalized()
        for v in bm.verts: t = (v.co-h).dot(ax); v.co += v.normal*(.0042 if t > -.01 else .0042+(-.01-t)*.10)
        bm.to_mesh(gl.data); bm.free(); gl.data.materials.clear(); gl.data.materials.append(mat('glove')); m = gl.modifiers.new('s', 'SMOOTH'); m.factor = .5; m.iterations = 3; bake(gl); thin(gl, 1500); w = np.zeros((len(gl.data.vertices), 10), 'f4'); w[:, 3] = 1; put('glove'+str(f), gl, T, w)
        # head cloth is sewn for every face
        def solid(ob):
            c = ob.copy(); c.data = ob.data.copy(); bpy.context.scene.collection.objects.link(c); return c
        bd = pick(o, ['Beard', 'Skin'], 'bd') if f != 1 else solid(whole)
        for k in range(5):
            if k == 3: g = turban(crown); tri = 5200
            else:
                S = [solid(whole), solid(robe)]; g = drape(J, S, k, crown); [bpy.data.objects.remove(s) for s in S]; tri = 6200 if k != 3 else 5200
            hg = {}
            if k != 3: fr = fringe(g)
            thin(g, tri); w = np.zeros((len(g.data.vertices), 10), 'f4')
            def headw(ob):
                w = np.zeros((len(ob.data.vertices), 10), 'f4')
                for v in ob.data.vertices: t = min(1, max(0, (v.co.y-(neck-.10))/.16)); t = t*t*(3-2*t); w[v.index, 1] = .12+.88*t; w[v.index, 0] = .88*(1-t)
                return w
            tt = T+[tree([g])]; put('cloth%d%d' % (f, k), g, tt, headw(g), .16); lo = small(g, 1100); put('cloth%d%d_far' % (f, k), lo, tt, headw(lo), .16)
            if k != 3: put('fringe%d%d' % (f, k), fr, [], headw(fr))
        a = agal(crown); w = np.zeros((len(a.data.vertices), 10), 'f4'); w[:, 1] = 1; put('agal%d' % f, a, [tree([a])], w, .05)
        if quick: break
    info.close(); write(OUT, parts)
