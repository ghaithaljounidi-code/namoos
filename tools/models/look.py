"""Draws parts of a .bytes file as Unity will get them: look.py file out.png W H  px,py,pz tx,ty,tz lens  part[@x,y,z[,scale[,yaw]]] ...   PAL=role:hex:rough:metal,..."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
def read(path):
    b = open(path, 'rb').read(); p = 8; out = {}; n = struct.unpack_from('<i', b, 4)[0]
    for _ in range(n):
        l = b[p]; name = b[p+1:p+1+l].decode(); p += 1+l; nv, nt, fl = struct.unpack_from('<iiB', b, p); p += 9; d = {}
        for k, t, c in (('P', '<f4', 3), ('N', 'i1', 3), ('U', '<f4', 2), ('R', 'u1', 1), ('A', 'u1', 1))+((('W', 'u1', 3),) if fl & 1 else ()): a = np.frombuffer(b, t, nv*c, p); p += a.nbytes; d[k] = a.reshape(nv, c) if c > 1 else a
        d['T'] = np.frombuffer(b, '<u4', nt*3, p).reshape(nt, 3); p += nt*12; out[name] = d
    return out
def lin(h): c = [int(h[i:i+2], 16)/255 for i in (0, 2, 4)]; return [x/12.92 if x < .04045 else ((x+.055)/1.055)**2.4 for x in c]
def stage(W, H, cam, tgt, lens, sun=(48, 0, 35), samples=24, ground=True):
    sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; nt = w.node_tree; nt.nodes.clear(); bg = nt.nodes.new('ShaderNodeBackground'); o = nt.nodes.new('ShaderNodeOutputWorld'); g = nt.nodes.new('ShaderNodeTexGradient'); m = nt.nodes.new('ShaderNodeMapping'); t = nt.nodes.new('ShaderNodeTexCoord'); r = nt.nodes.new('ShaderNodeValToRGB')
    m.inputs['Rotation'].default_value = (0, math.radians(90), 0); nt.links.new(t.outputs['Generated'], m.inputs[0]); nt.links.new(m.outputs[0], g.inputs[0]); nt.links.new(g.outputs[0], r.inputs[0]); nt.links.new(r.outputs[0], bg.inputs[0]); nt.links.new(bg.outputs[0], o.inputs[0]); r.color_ramp.elements[0].color = (.75, .68, .55, 1); r.color_ramp.elements[1].color = (.18, .36, .70, 1); r.color_ramp.elements[1].position = .6; bg.inputs[1].default_value = .8
    if ground:
        bpy.ops.mesh.primitive_plane_add(size=80); q = mat('sandg'); q.use_nodes = True; b = q.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (.50, .33, .18, 1); b.inputs['Roughness'].default_value = .95; bpy.context.object.data.materials.append(q)
    L = bpy.data.lights.new('s', 'SUN'); L.energy = 3.4; L.angle = .02; L.color = (1, .92, .8); lo = bpy.data.objects.new('s', L); lo.rotation_euler = [math.radians(a) for a in sun]; sc.collection.objects.link(lo)
    c = bpy.data.cameras.new('c'); co = bpy.data.objects.new('c', c); sc.collection.objects.link(co); sc.camera = co; f = lambda p: Vector((-p[0], -p[2], p[1])); co.location = f(cam); co.rotation_euler = (f(tgt)-f(cam)).to_track_quat('-Z', 'Y').to_euler(); c.lens = lens
    sc.render.resolution_x, sc.render.resolution_y = W, H; sc.render.engine = 'CYCLES'; sc.cycles.samples = samples; sc.cycles.use_denoising = True; sc.view_settings.view_transform = 'AgX'; return sc
def place(d, name, pal, at=(0, 0, 0), scale=1, yaw=0, tex=None, cut=False):
    P = d['P']*scale; a = math.radians(yaw); P = np.stack([P[:, 0]*math.cos(a)+P[:, 2]*math.sin(a), P[:, 1], -P[:, 0]*math.sin(a)+P[:, 2]*math.cos(a)], 1)+np.array(at); me = bpy.data.meshes.new(name)
    me.from_pydata(np.stack([-P[:, 0], -P[:, 2], P[:, 1]], 1).tolist(), [], d['T'][:, ::-1].tolist()); me.polygons.foreach_set('use_smooth', [True]*len(me.polygons)); n = d['N']/127.; n = np.stack([n[:, 0]*math.cos(a)+n[:, 2]*math.sin(a), n[:, 1], -n[:, 0]*math.sin(a)+n[:, 2]*math.cos(a)], 1)
    me.normals_split_custom_set_from_vertices(np.stack([-n[:, 0], -n[:, 2], n[:, 1]], 1).tolist()); at = me.color_attributes.new('ao', 'FLOAT_COLOR', 'POINT'); ao = d['A']/255.; at.data.foreach_set('color', np.stack([ao, ao, ao, np.ones_like(ao)], 1).ravel().astype('f4'))
    uv = me.uv_layers.new(name='uv'); idx = np.zeros(len(me.loops), 'i4'); me.loops.foreach_get('vertex_index', idx); uv.data.foreach_set('uv', d['U'][idx].ravel())
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); used = sorted(set(d['R'].tolist()))
    for r in used:
        h, rough, metal = pal[r]; m = bpy.data.materials.new('p%d' % r); m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']; b.inputs['Roughness'].default_value = rough; b.inputs['Metallic'].default_value = metal; v = nt.nodes.new('ShaderNodeVertexColor'); v.layer_name = 'ao'; x = nt.nodes.new('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; x.inputs[6].default_value = (*lin(h), 1); nt.links.new(v.outputs[0], x.inputs[7]); last = x.outputs[2]
        if tex and tex.get(r):
            i = nt.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(tex[r], check_existing=True); i.extension = tex.get('ext', 'REPEAT'); y = nt.nodes.new('ShaderNodeMix'); y.data_type = 'RGBA'; y.blend_type = 'MULTIPLY'; y.inputs[0].default_value = 1; nt.links.new(last, y.inputs[6]); nt.links.new(i.outputs[0], y.inputs[7]); last = y.outputs[2]
            if i.image.depth == 32:
                g = nt.nodes.new('ShaderNodeMath'); g.operation = 'GREATER_THAN'; g.inputs[1].default_value = .45; nt.links.new(i.outputs[1], g.inputs[0]); nt.links.new(g.outputs[0], b.inputs['Alpha'])
        nt.links.new(last, b.inputs['Base Color']); me.materials.append(m)
    rr = d['R'][d['T'][:, 0]]; me.polygons.foreach_set('material_index', [used.index(k) for k in rr]); return o
