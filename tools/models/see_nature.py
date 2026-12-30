from look import *
D = read('../../Assets/Resources/Models/nature.bytes'); A = '../../Assets/Resources/Art/'; fresh()
P = [('7d6650', .95, 0), ('8d7252', .95, 0), ('5d7a3a', .7, 0), ('78903f', .7, 0), ('a8895a', .9, 0), ('a8481a', .5, 0), ('a08a6c', .95, 0), ('c2ab88', .95, 0), ('c79a66', .95, 0), ('9a6c3f', .95, 0), ('3c2c20', .9, 0), ('0c0a09', .1, 0), ('8e1c17', .9, 0), ('e6dcc4', .9, 0), ('c9a278', .97, 0), ('e6d3b3', .95, 0), ('6b4a2c', .8, 0), ('2b6f74', .7, 0), ('2e7f86', .6, 0), ('231a14', .95, 0), ('c9962f', .3, 1), ('8a93a0', .7, 0), ('4a5568', .7, 0), ('e6e6e4', .8, 0), ('b5533c', .6, 0), ('8a93a0', .7, 0), ('4a5568', .7, 0), ('e6e6e4', .8, 0), ('2b2a2c', .5, 0)]
T = {k: A+'plants.png' for k in (2, 3, 4)}; F = {21: A+'feather.png', 22: A+'feather.png', 23: A+'feather.png', 25: A+'plume.png', 26: A+'plume.png', 27: A+'plume.png'}; m = sys.argv[1]
def p(n, *at, s=1, y=0, t=T): place(D[n], n, P, at, s, y, t)
if m == 'plants': p('palm0', -4, 0, 0); p('palm1', 0, 0, -3); p('samr0', 5.5, 0, -1); p('bush0', -1.5, 0, 4); p('ghada0', 1.2, 0, 4.2); p('grass', 3.0, 0, 5); p('stone0', 5.6, 0, 4); p('camel', -4.2, 0, 4.6, y=60); st = stage(1600, 900, (0, 2.3, 17), (0, 3.6, 0), 30)
if m == 'camel': p('camel', 0, 0, 0, y=55); st = stage(1100, 800, (0, 1.6, 6.2), (0, 1.25, 0), 48)
if m == 'house': p('house0', -6, 0, 0, y=12); p('house1', 7.5, 0, 0, y=-14); st = stage(1700, 850, (0, 3.2, 24), (0, 3.2, 0), 32)
if m == 'prey':
    for i in range(3):
        p('prey%d' % i, (1-i)*1.1, 1, 0, y=50, t=F); p('prey%d_wing' % i, (1-i)*1.1, 1.06, 0, y=50, t=F)
    st = stage(1500, 600, (0, 1.6, 3.6), (0, 1, 0), 45)
st.render.filepath = sys.argv[2]; bpy.ops.render.render(write_still=True)
