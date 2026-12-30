from look import *
import sys
D = read('../../Assets/Resources/Models/car.bytes'); G = ('231f1d', .6, 0)
def pal(c, roof=None, rim='c9c7c2', b='8a1f1a'): return [(c, .28, 0), (roof or c, .28, 0), ('1c1b1a', .55, 0), ('0c1216', .05, 0), ('dddddd', .1, 1), ('161514', .85, 0), ('fbf3dc', .1, 0), ('a01a12', .15, 0), ('d9720f', .2, 0), ('100f0e', .8, 0), ('9b9994', .35, .9), (rim, .3, .8), (b, .4, .3), ('6b5a3c', .9, 0), ('e8d9b8', .5, 0)]
def car(shape, x, z, yaw, p, rim, *ex, big=.47, lift=0):
    up = .62+lift
    for n in ['shell%d' % shape, *ex]: place(D[n], n, p, (x, up, z), 1, yaw)
    a = math.radians(yaw)
    for wz in (1.42, -1.48):
        for s in (-1, 1): px, pz = s*.86, wz; place(D['wheel%d' % rim], 'w', p, (x+px*math.cos(a)+pz*math.sin(a), big, z-px*math.sin(a)+pz*math.cos(a)), big, yaw+(180 if s < 0 else 0))
mode = sys.argv[1]; fresh()
if mode == 'a': car(0, 0, 0, 0, pal('cfb083'), 1, 'rack01', 'lights0', 'stripe01', 'load0', 'pipes'); s = stage(1500, 900, (4.6, 2.1, 6.2), (0, .85, 0), 50)
if mode == 'b': car(0, 0, 0, 0, pal('cfb083'), 1, 'rack01', 'lights0', 'stripe01', 'load0', 'snork0'); s = stage(1500, 900, (4.8, 2.6, -6.4), (0, .85, -.2), 50, (48, 0, 145))
if mode == 'c': car(0, 0, .6, 24, pal('cfb083'), 1, 'rack01', 'lights0', 'stripe01', 'load0', 'snork0'); car(1, -3.4, 0, 24, pal('f4efe3', None, 'e0b04a'), 2, 'rack11', 'lights1', 'stripe12', 'snork1', 'front2', lift=.05, big=.5); car(2, 3.4, .2, 24, pal('3c4b34', '24242a'), 3, 'rack22', 'stripe24', 'front0', 'lights2', lift=.1, big=.54); s = stage(1800, 800, (3.4, 2.7, 12.4), (0, .95, 0), 50)
s.render.filepath = sys.argv[2]; bpy.ops.render.render(write_still=True)
