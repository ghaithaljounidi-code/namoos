"""Shared helpers. Models are authored in Unity numbers (x right, y up, z forward); a face looks along cross(b-a, c-a)."""
import bpy, bmesh, math, struct, numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

def fresh():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def mat(name):
    return bpy.data.materials.get(name) or bpy.data.materials.new(name)

def obj(name, bm, role=None, smooth=True):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    if role: me.materials.clear(); me.materials.append(mat(role))
    for p in me.polygons: p.use_smooth = smooth
    return o

def bake(o):
    """Applies the modifiers."""
    dg = bpy.context.evaluated_depsgraph_get(); dg.update(); ev = o.evaluated_get(dg)
    me = bpy.data.meshes.new_from_object(ev, depsgraph=dg); o.modifiers.clear(); o.data = me; return o

def bevel(o, w=.012, seg=2, angle=35):
    m = o.modifiers.new('b', 'BEVEL'); m.width = w; m.segments = seg; m.limit_method = 'ANGLE'; m.angle_limit = math.radians(angle); m.harden_normals = False
    n = o.modifiers.new('n', 'WEIGHTED_NORMAL'); n.keep_sharp = False
    return bake(o)

def merge(name, objs):
    objs = [o for o in objs if o is not None]
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join(); objs[0].name = name; return objs[0]

def box(cx, cy, cz, w, h, d, role, r=.01, rot=None, taper=1.0, seg=2):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
    for v in bm.verts:
        t = taper if v.co.y > 0 else 1; v.co = Vector((v.co.x*w*t, v.co.y*h, v.co.z*d*t))
        if rot: v.co = rot @ v.co
        v.co += Vector((cx, cy, cz))
    o = obj('box', bm, role); return bevel(o, min(r, min(w, h, d)*.45), seg) if r else o

def tube(pts, r, role, seg=10, closed=False):
    """Round bar through points."""
    cu = bpy.data.curves.new('t', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = r; cu.bevel_resolution = max(1, seg//4); cu.use_fill_caps = True
    s = cu.splines.new('POLY'); s.points.add(len(pts)-1)
    for i, p in enumerate(pts): s.points[i].co = (*p, 1)
    s.use_cyclic_u = closed
    o = bpy.data.objects.new('t', cu); bpy.context.scene.collection.objects.link(o)
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); bpy.data.objects.remove(o)
    q = bpy.data.objects.new('tube', me); bpy.context.scene.collection.objects.link(q); me.materials.clear(); me.materials.append(mat(role))
    for p in me.polygons: p.use_smooth = True
    return q

def round_path(pts, r=.08, n=5):
    out = [Vector(pts[0])]
    for a, b, c in zip(pts, pts[1:], pts[2:]):
        a, b, c = map(Vector, (a, b, c)); p = b + (a-b).normalized()*min(r, (a-b).length*.45); q = b + (c-b).normalized()*min(r, (c-b).length*.45)
        for i in range(n+1): t = i/n; out.append(p*(1-t)**2 + b*2*t*(1-t) + q*t*t)
    out.append(Vector(pts[-1])); return out

def lathe(profile, role_of, seg=40, axis='x'):
    """profile: (offset along the axis, radius)."""
    bm = bmesh.new(); rows = []
    for x, r in profile:
        rows.append([bm.verts.new((x, math.sin(i*2*math.pi/seg)*r, math.cos(i*2*math.pi/seg)*r) if axis == 'x' else (math.cos(i*2*math.pi/seg)*r, x, math.sin(i*2*math.pi/seg)*r)) for i in range(seg)])
    names = []
    for k, (a, b) in enumerate(zip(rows, rows[1:])):
        for i in range(seg):
            f = bm.faces.new((a[i], a[(i+1) % seg], b[(i+1) % seg], b[i])); n = role_of(k)
            if n not in names: names.append(n)
            f.material_index = names.index(n)
    o = obj('lathe', bm)
    for n in names: o.data.materials.append(mat(n))
    return o

def outward(o, flip=False):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if flip: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bm.to_mesh(o.data); bm.free(); return o

def rays(n=28):
    out = []
    for i in range(n):
        z = 1-(i+.5)/n*.96; a = i*2.399963; r = math.sqrt(1-z*z); out.append((math.cos(a)*r, math.sin(a)*r, z))
    return out
RAYS = rays()

def occlusion(points, normals, trees, reach=.55, floor=None):
    res = np.ones(len(points))
    for i, (p, n) in enumerate(zip(points, normals)):
        n = Vector(n)
        if n.length < .1: continue
        q = n.to_track_quat('Z', 'Y'); s = Vector(p)+n*.004; k = 0.0
        for d in RAYS:
            w = q @ Vector(d); best = None
            for t in trees:
                h = t.ray_cast(s, w, reach)
                if h[0] is not None and (best is None or h[3] < best): best = h[3]
            if best is None and floor is not None and w.y < -.05 and (floor-s.y)/w.y < reach*2: best = (floor-s.y)/w.y*.5
            if best is not None: k += (1-best/reach)**.7 if best < reach else 0
        res[i] = max(0, 1-k/len(RAYS))
    return res

def tree(objs):
    vs, fs = [], []
    for o in objs:
        b = len(vs); vs += [v.co.copy() for v in o.data.vertices]; fs += [[b+i for i in p.vertices] for p in o.data.polygons]
    return BVHTree.FromPolygons(vs, fs)

def data(o, roles, blend=None, weights=None):
    """Splits corners into vertices. roles: list of names, index = number stored on the vertex."""
    me = o.data; me.calc_loop_triangles(); uvl = me.uv_layers.active; cn = me.corner_normals; seen = {}; P = []; N = []; U = []; R = []; T = []; src = []; sub = []
    names = [m.name.split('.')[0] if m else roles[0] for m in me.materials] or [roles[0]]
    for t in me.loop_triangles:
        if t.area < 1e-10: continue
        r = roles.index(names[min(t.material_index, len(names)-1)]); tri = []
        for l, vi in zip(t.loops, t.vertices):
            n = cn[l].vector; u = uvl.data[l].uv if uvl else (0, 0); k = (vi, round(n.x, 2), round(n.y, 2), round(n.z, 2), round(u[0], 4), round(u[1], 4), r)
            if k not in seen: seen[k] = len(P); P.append(tuple(me.vertices[vi].co)); N.append((n.x, n.y, n.z)); U.append((u[0], u[1])); R.append(r); src.append(vi)
            tri.append(seen[k])
        T.append(tri)
    return dict(P=np.array(P, 'f4').reshape(-1, 3), N=np.array(N, 'f4').reshape(-1, 3), U=np.array(U, 'f4').reshape(-1, 2), R=np.array(R, 'u1'), T=np.array(T, 'u4').reshape(-1, 3), src=np.array(src, 'i4'), A=np.ones(len(P)))

def write(path, parts):
    """NMSH: name, vertices, triangles, flags(1 weights) then the arrays."""
    with open(path, 'wb') as f:
        f.write(b'NMSH'); f.write(struct.pack('<i', len(parts))); tot = 0
        for name, d in parts:
            nv, nt = len(d['P']), len(d['T']); w = d.get('W'); tot += nt; b = name.encode(); f.write(struct.pack('<B', len(b))+b+struct.pack('<iiB', nv, nt, 1 if w is not None else 0))
            f.write(d['P'].astype('<f4').tobytes()); n = d['N']/np.maximum(np.linalg.norm(d['N'], axis=1, keepdims=True), 1e-6); f.write(np.round(n*127).astype('i1').tobytes()); f.write(d['U'].astype('<f4').tobytes())
            f.write(d['R'].astype('u1').tobytes()); f.write(np.clip(d['A']*255, 0, 255).astype('u1').tobytes())
            if w is not None: f.write(w.astype('u1').tobytes())   # bone a, bone b, share of b
            f.write(d['T'].astype('<u4').tobytes())
            print('%-14s %6d v %6d t' % (name, nv, nt))
        print(path, tot, 'triangles')
