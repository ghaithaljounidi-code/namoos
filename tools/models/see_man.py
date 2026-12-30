from look import *
F = sys.argv[1]; D = read(F); A = '../../Assets/Resources/Art/'; mode = sys.argv[2]; fresh()
def man(x, f, k, cloth, robe, yaw=0, far=''):
    pal = [('ffffff', .55, 0), ('ffffff', .7, 0), (robe, .8, 0), ('ffffff', .85, 0), ('141210', .8, 0), ('2a1a10', .8, 0), ('4a2c18', .6, 0), ('6b4022', .55, 0), ('ddd8cc', .3, 0), ('ffffff', .9, 0)]; t = {0: A+'face%d.png' % f, 1: A+'face%d.png' % f, 3: A+'cloth%d.png' % cloth, 'ext': 'MIRROR'}; n = ['skin%d', 'eyes%d', 'hair%d', 'shoe%d', 'robe%d', 'button%d', 'glove%d']
    for q in n: q = q % f; place(D[q+far if q+far in D else q], q, pal, (x, 0, 0), 1, yaw, t)
    place(D['cloth%d%d%s' % (f, k, far)], 'c', pal, (x, 0, 0), 1, yaw, t); 
    if k != 3: place(D['fringe%d%d' % (f, k)], 'f', pal, (x, 0, 0), 1, yaw, t); place(D['agal%d' % f], 'a', pal, (x, 0, 0), 1, yaw, t)
if mode == 'wraps':
    for i in range(5): man((2-i)*.62, 0, i, [0, 1, 0, 3, 2][i], ['f7f4ec', 'f7f4ec', 'e0cfae', '7b5b40', '8e9299'][i], int(sys.argv[4]) if len(sys.argv) > 4 else 12)
    s = stage(2000, 640, (0, 1.66, 5.2), (0, 1.56, 0), 58)
if mode == 'full':
    man(.62, 0, 0, 0, 'f7f4ec', 15); man(-.62, 1, 1, 1, 'e0cfae', -12); s = stage(1400, 1000, (0, 1.35, 6), (0, .95, 0), 55)
if mode == 'all':
    for i in range(3): man((1-i)*1.1, i, [0, 1, 4][i], [0, 1, 1][i], ['f7f4ec', 'f7f4ec', 'e0cfae'][i], 10); 
    s = stage(1700, 900, (0, 1.4, 5.6), (0, 1.0, 0), 55)
if mode == 'nashmi':
    man(0, int(sys.argv[4]) if len(sys.argv) > 4 else 1, 1, 1, 'f7f4ec', 18); s = stage(1100, 1100, (0, 1.62, 2.6), (0, 1.52, 0), 85)
s.render.filepath = sys.argv[3]; bpy.ops.render.render(write_still=True)
