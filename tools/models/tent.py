"""Black goat-hair tent: the roof is a stretched net held by its poles, with woven sadu bands of our own pattern, rugs, cushions and coffee pots. Front looks to +z."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
ROLES = ['wool', 'wool2', 'red', 'white', 'orange', 'wood', 'rope', 'brass', 'steel', 'stone', 'green', 'ember']
def sadu(i, j, w):
    """Colour of a woven cell: i along the band, j across it (0..w-1)."""
    if j in (0, w-1): return 'wool'
    if j in (1, w-2): return 'white' if i % 2 else 'wool'
    c = (w-1)/2; k = abs((i % 14)-7); d = k+abs(j-c)*1.2
    return 'white' if d < 1.3 else 'wool' if d < 2.6 else 'orange' if d < 3.9 else 'wool' if 6.2 < d < 7.4 else 'red'
def grid_obj(nx, nz, pos, role, thick=.02, back=None):
    bm = bmesh.new(); g = [[bm.verts.new(pos(i, j)) for i in range(nx)] for j in range(nz)]; names = []
    for j in range(nz-1):
        for i in range(nx-1):
            f = bm.faces.new((g[j][i], g[j+1][i], g[j+1][i+1], g[j][i+1])); n = role(i, j)
            if n not in names: names.append(n)
            f.material_index = names.index(n)
    o = obj('g', bm); [o.data.materials.append(mat(n)) for n in names]; return o   # one sheet: the game draws both faces
def build():
    P = []; NX, NZ = 131, 77; X0, Z0 = 6.5, 3.8; xs = np.linspace(-X0, X0, NX); zs = np.linspace(-Z0, Z0, NZ); H = np.full((NZ, NX), 1.9); pin = np.zeros((NZ, NX), bool); cols = [-5.0, -1.7, 1.7, 5.0]; poles = []
    def fix(x, z, y, r=.10):
        m = (xs[None]-x)**2+(zs[:, None]-z)**2 < r*r; H[m] = y; pin[m] = True
    for x in cols: poles += [(x, 0, 3.35 if abs(x) < 3 else 2.95), (x, 3.45, 2.30), (x, -3.45, 1.95)]
    for x in np.linspace(-X0, X0, 9): fix(x, Z0, 2.02 if abs(x) < 6 else 1.75, .09); fix(x, -Z0, 1.62, .09)
    for z in (-1.9, 0, 1.9): fix(-X0, z, 1.85, .09); fix(X0, z, 1.85, .09)
    for x, z, y in poles: fix(x, z, y, .13)
    for _ in range(5000):
        A = np.pad(H, 1, mode='edge'); L = (A[:-2, 1:-1]+A[2:, 1:-1]+A[1:-1, :-2]+A[1:-1, 2:])/4-.00052; H = np.where(pin, H, L)
    rnd = np.random.RandomState(3); W = np.zeros_like(H)
    for k in range(5): a, b, c = rnd.rand(3); W += .006*np.sin(xs[None]*(2+a*7)+zs[:, None]*(b*8-4)+c*6)
    H = H+W*~pin
    def roof(i, j):
        z = j
        for b0 in (12, 56):
            if b0 <= z < b0+9: return sadu(i, z-b0, 9)
        return 'wool' if (z//7) % 2 else 'wool2'
    P.append(grid_obj(NX, NZ, lambda i, j: (xs[i], H[j, i], zs[j]), roof))
    # hanging edge in front with tassels
    def fall(i, j): return (xs[i], H[-1, i]-j*.045-.006*math.sin(i*.9), Z0+.012*math.sin(i*.55)*(j+1)/2+.01)
    P.append(grid_obj(NX, 8, fall, lambda i, j: sadu(i, j, 7), .012))
    for i in range(0, NX, 2): x, y, z = fall(i, 7); P.append(box(x, y-.05, z, .018, .11, .018, ['red', 'white', 'orange'][i//2 % 3], 0))
    # walls: cloth in folds down to the sand
    def wall(axis, sgn, n):
        M = 34
        def pos(i, j):
            t = i/(n-1)*2-1; v = j/(M-1)
            if axis == 'z': x = t*X0; top = np.interp(x, xs, H[0]); d = .055*math.sin(x*5.2)+.03*math.sin(x*11+1); return (x, top*(1-v)-.02, -Z0-.28*v+d*(.25+v))
            z = t*Z0; top = np.interp(z, zs, H[:, 0 if sgn < 0 else -1]); d = .055*math.sin(z*5.6)+.03*math.sin(z*12+2); return (sgn*(X0+.25*v+d*(.25+v)), top*(1-v)-.02, z)
        return grid_obj(n, M, pos, lambda i, j: sadu(i, j-7, 11) if 7 <= j < 18 else 'wool' if (j//4) % 2 else 'wool2', .015)
    P += [wall('z', -1, 131), wall('x', -1, 77), wall('x', 1, 77)]
    for x, z, y in poles: P.append(tube([(x, 0, z), (x+.02, y*.5, z), (x, y+.05, z)], .045, 'wood', 10)); P.append(box(x, y-.02, z, .34, .05, .12, 'wood', .015))
    for x, z, y in poles:
        if z > 0: P.append(tube([(x, y, z+.1), (x, y*.42, z+1.55), (x, .02, z+2.75)], .011, 'rope', 6)); P.append(tube([(x, -.1, z+2.70), (x+.02, .22, z+2.86)], .025, 'wood', 6))
    for s in (-1, 1):
        for z in (-1.9, 1.9): P.append(tube([(s*X0, 1.85, z), (s*(X0+1.0), .95, z), (s*(X0+2.1), .02, z)], .011, 'rope', 6))
    # rugs, seats, cushions
    def rug(cx, cz, w, d, cell=.11):
        nx, nz = int(w/cell)+1, int(d/cell)+1
        def r(i, j):
            e = min(j, nz-2-j)
            if e < 9: return sadu(i, e, 9)
            return sadu(i, (j-9) % 13, 13)
        return grid_obj(nx, nz, lambda i, j: (cx-w/2+i*cell, .035+.006*math.sin(i*.7+j*.4), cz-d/2+j*cell), r, .02)
    P.append(rug(0, .3, 10.5, 5.2)); P.append(rug(0, 5.6, 6.0, 2.6))
    def seat(cx, cz, w, d): return box(cx, .15, cz, w, .22, d, 'red', .06, seg=3)
    for i in range(5): P.append(seat(-4.4+i*2.2, -2.75, 2.1, .85))
    for i in range(6): P.append(cushion(-4.6+i*1.84, .52, -3.12, 1.0, .52, .22))
    for s in (-1, 1): P.append(seat(s*5.2, -.6, .85, 2.6)); P.append(cushion(s*4.9, .42, -.6, .5, .32, .75))
    # coffee pots on a tray
    P.append(lathe([(.05, 0), (.05, .42), (.075, .44), (.085, .43), (.06, .40), (.06, 0)], lambda k: 'brass', 32, 'y')); tray = Vector((1.3, .0, .7)); [setattr(v, 'co', v.co+tray) for v in P[-1].data.vertices]; outward(P[-1])
    for x, z, s in ((1.18, .62, 1), (1.45, .78, .8)):
        o = lathe([(0, 0), (0, .095), (.02, .105), (.09, .085), (.17, .048), (.21, .045), (.25, .070), (.262, .072), (.30, .045), (.36, .012), (.38, .016), (.40, .008), (.41, 0)], lambda k: 'brass', 24, 'y'); q = [o, tube([(.05, .20, 0), (.12, .22, 0), (.17, .27, 0), (.20, .262, 0)], .016, 'brass', 8), tube([(-.055, .23, 0), (-.13, .24, 0), (-.15, .16, 0), (-.09, .08, 0)], .010, 'brass', 8)]; outward(o); o = merge('dallah', q)
        for v in o.data.vertices: v.co = v.co*s+Vector((x, .07, z))
        P.append(o)
    for i in range(4): o = lathe([(0, 0), (0, .022), (.05, .036), (.05, .032), (.01, .018), (.01, 0)], lambda k: 'white', 12, 'y'); [setattr(v, 'co', v.co+Vector((1.12+i*.09, .07, .93))) for v in o.data.vertices]; P.append(outward(o))
    return merge('tent', P)
def cushion(x, y, z, w, h, d):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.subdivide_edges(bm, edges=bm.edges, cuts=9, use_grid_fill=True); names = []
    for v in bm.verts: c = v.co*2; f = (1-abs(c.x)**4*.75)*(1-abs(c.y)**4*.65); v.co = Vector((c.x*w/2*(1-.06*c.y*c.y), c.y*h/2*(1-.08*c.x*c.x), c.z*d/2*max(.12, f)))
    for f in bm.faces:
        c = f.calc_center_median(); n = sadu(int((c.x/w+.5)*20), int((c.y/h+.5)*10.99), 11)
        if n not in names: names.append(n)
        f.material_index = names.index(n)
    for v in bm.verts: v.co += Vector((x, y, z))
    o = obj('cushion', bm); [o.data.materials.append(mat(n)) for n in names]; return o
def fire():
    P = []; r = np.random.RandomState(5)
    for i in range(11):
        a = i*2*math.pi/11; bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1); k = r.rand(3)
        for v in bm.verts: n = 1+.16*math.sin(v.co.x*4+k[0]*6)+.13*math.sin(v.co.y*5+k[1]*6)+.10*math.sin(v.co.z*6+k[2]*6); v.co = Vector((math.cos(a)*.62+v.co.x*.145*n, .06+v.co.y*.11*n, math.sin(a)*.62+v.co.z*.135*n))
        P.append(obj('s', bm, 'stone'))
    for i in range(6): a = i*math.pi/3+.3; P.append(tube([(math.cos(a)*.48, .05, math.sin(a)*.48), (math.cos(a)*.22, .16, math.sin(a)*.22), (math.cos(a+2.6)*.10, .34, math.sin(a+2.6)*.10)], .045, 'wood', 8))
    for i in range(16): a = r.rand()*6.28; d = r.rand()*.30; P.append(box(math.cos(a)*d, .05, math.sin(a)*d, .09, .06, .08, 'ember', .015, Matrix.Rotation(a, 3, 'Y')))
    return merge('fire', P)
if __name__ == '__main__':
    fresh(); parts = []
    for n, o in (('tent', build()), ('fire', fire())): d = data(o, ROLES); d['A'] = occlusion(d['P'], d['N'], [tree([o])], 1.4 if n == 'tent' else .3, 0)*.8+.2; parts.append((n, d))
    write(sys.argv[1], parts)
