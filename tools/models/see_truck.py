from look import *
import sys
D = read(sys.argv[1]); 
def pal(c, roof=None, rim='c9c7c2'): return [(c, .22, 0), (roof or c, .25, 0), ('1c1b1a', .55, 0), ('0c1216', .05, 0), ('dddddd', .12, 1), ('161514', .85, 0), ('fbf3dc', .1, 0), ('a01a12', .15, 0), ('d9720f', .2, 0), ('100f0e', .8, 0), ('9b9994', .35, .9), (rim, .3, .8), ('8a1f1a', .4, .3), ('6b5a3c', .9, 0), ('e8d9b8', .5, 0)]
def truck(k, x, z, yaw, p, rim, big=.56):
    up = .74; place(D['truck%d' % k], 't%d' % k, p, (x, up, z), 1, yaw); a = math.radians(yaw)
    for wz in (1.86, -1.92):
        for s in (-1, 1): px = s*.93; place(D['wheel%d' % rim], 'w', p, (x+px*math.cos(a)+wz*math.sin(a), big, z-px*math.sin(a)+wz*math.cos(a)), big, yaw+(180 if s < 0 else 0))
k = int(sys.argv[2]); fresh(); P = [pal('f2eee6', None, '2a2a2c'), pal('17181b', None, 'c9a24a'), pal('c2a176', '2a2622', 'd8d5ce')][k]; R = (1, 2, 3)[k]
if sys.argv[3] == 'front': truck(k, 0, 0, 0, P, R); s = stage(1400, 800, (5.2, 1.9, 7.9), (.1, 1.06, .1), 50, (50, 0, -28))
else: truck(k, 0, 0, 0, P, R); s = stage(1400, 800, (5.4, 2.7, -7.9), (0, 1.0, -.1), 50, (48, 0, 145))
s.render.filepath = sys.argv[4]; bpy.ops.render.render(write_still=True)
