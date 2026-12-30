"""Desert vehicles of our own design (no real maker's shape): slab lamps joined by a bar, faceted arches, twin bonnet ribs."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nm import *
ROLES = ['paint', 'roof', 'trim', 'glass', 'chrome', 'rubber', 'lamp', 'red', 'amber', 'under', 'steel', 'rimA', 'rimB', 'cloth', 'sand']
AX = (1.42, -1.48); WY = -.13; AR = .635
def skin(y, z):
    """Half width of the side at a height: tucked under, full at the shoulder line, leaning in to the belt."""
    k = [(-.12, .872), (.02, .915), (.22, .938), (.50, .952), (.60, .957), (.66, .940), (.80, .930), (1.04, .905)]
    for (a, p), (b, q) in zip(k, k[1:]):
        if y <= b: t = max(0, (y-a)/(b-a)); r = p+(q-p)*t; break
    else: r = k[-1][1]
    return r - max(0, z-1.70)**2*.30 - max(0, -z-2.1)**2*.25

def arch(cz, a0, a1, r=AR, n=9):
    """Faceted opening: half an octagon with softened corners."""
    out = []
    for i in range(n):
        a = math.radians(a0+(a1-a0)*i/(n-1)); q = (a+math.pi/8) % (math.pi/4)-math.pi/8; rr = r*(math.cos(math.pi/8)/math.cos(q)*.55+.45); out.append((cz+math.cos(a)*rr, WY+math.sin(a)*rr))
    return out

def panel(poly, role, s, inset=0, thick=.03, r=.007, lift=0):
    """Side piece from an outline (z, y), bent over the body."""
    bm = bmesh.new(); f = bm.faces.new([bm.verts.new((0, y, z)) for z, y in poly])
    for y in (.02, .12, .22, .36, .50, .56, .60, .63, .66, .73, .80, .92):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0, y, 0), plane_no=(0, 1, 0))
    for z in (2.08, 1.95, 1.80, -2.15, -2.28):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
    for v in bm.verts: v.co.x = s*(skin(v.co.y, v.co.z)+lift)
    bm.normal_update()
    if sum(f.normal.x*f.calc_area() for f in bm.faces)*s < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    o = obj('panel', bm, role); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = thick; m.offset = -1; bake(o); return bevel(o, r, 2, 40)

def surf(nx, nz, fn, role, thick=.03, r=.008):
    bm = bmesh.new(); g = [[bm.verts.new(fn(i/(nx-1), j/(nz-1))) for i in range(nx)] for j in range(nz)]
    for j in range(nz-1):
        for i in range(nx-1): bm.faces.new((g[j][i], g[j+1][i], g[j+1][i+1], g[j][i+1]))
    bm.normal_update(); c = sum((f.normal*f.calc_area() for f in bm.faces), Vector())
    if c.y < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    o = obj('surf', bm, role); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = thick; m.offset = -1; bake(o); return bevel(o, r, 2, 40)

def hull(pts, role, r=.04, seg=4):
    bm = bmesh.new(); vs = [bm.verts.new(p) for p in pts]; res = bmesh.ops.convex_hull(bm, input=vs); bmesh.ops.dissolve_limit(bm, angle_limit=.02, verts=bm.verts, edges=bm.edges); o = obj('hull', bm, role); outward(o); return bevel(o, r, seg, 20)

def slab(quad, role, t, r=.008, off=0.0, corner=.05):
    """Thin plate from corners in space (round corners), standing on its outer side."""
    q = [Vector(p) for p in quad]; n = (q[1]-q[0]).cross(q[2]-q[0]).normalized(); c = sum(q, Vector())/len(q)
    pts = []
    for i in range(len(q)):
        a, b, d = q[i-1], q[i], q[(i+1) % len(q)]; k = min(corner, (a-b).length*.4, (d-b).length*.4); p, e = b+(a-b).normalized()*k, b+(d-b).normalized()*k
        for j in range(5): u = j/4; pts.append(p*(1-u)**2+b*2*u*(1-u)+e*u*u)
    bm = bmesh.new(); f = bm.faces.new([bm.verts.new(p+n*(off+t)) for p in pts]); o = obj('slab', bm, role); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = t+.01; m.offset = -1; bake(o); return bevel(o, r, 2, 40)
def grow(quad, k):
    q = [Vector(p) for p in quad]; out = []
    for i in range(len(q)):
        a, b, d = q[i-1], q[i], q[(i+1) % len(q)]; e, g = (b-a).normalized(), (b-d).normalized(); out.append(b+(e+g)*k)
    return out

def window(quad, out, r=.006):
    """Rubber seal with dark glass in it. out: rough outward direction."""
    q = [Vector(p) for p in quad]
    if (q[1]-q[0]).cross(q[2]-q[0]).dot(Vector(out)) < 0: q.reverse()
    return [slab(grow(q, .022), 'rubber', .008, .004, 0, .065), slab(q, 'glass', .013, .004, 0, .05)]

def shell(shape):
    P = []; suv, two = shape == 1, shape == 2; rear = -2.30 if suv else -.98 if two else -.42; roof = 1.78 if suv else 1.70
    for s in (-1, 1):
        # front wing
        P.append(panel([(.815, .03), *arch(AX[0], 194, -8)[0:0], (AX[0]-AR*.985, .03), *[p for p in reversed(arch(AX[0], 14, 166, n=13))], (AX[0]+AR*.985, .03), (2.10, .10), (2.135, .42), (2.12, .905), (.815, .985)], 'paint', s))
        # doors
        cuts = [(.80, rear+.012)] if not suv and not two else [(.80, -.155), (-.17, -.98 if two else -.835)]
        for i, (a, b) in enumerate(cuts):
            if suv and i == 1: poly = [(a, .03), (a, .985), (b, .985), (b, .03)]
            else: poly = [(a, .03), (a, .985), (b, .985), (b, .03)]
            if two and i == 1:
                ar = [p for p in arch(AX[1], 14, 166, n=13) if p[0] > b+.01 and p[1] > .03]
                poly = [(a, .03), (a, .985), (b, .985), (b, ar[-1][1] if ar else .03), *reversed(ar)] if ar else poly
            P.append(panel(poly, 'paint', s)); hz = b+.13; hy = .80
            P.append(box(s*(skin(hy, hz)+.004), hy, hz+.02, .012, .052, .20, 'trim', .005)); P.append(box(s*(skin(hy, hz)+.028), hy+.004, hz+.02, .018, .026, .165, 'trim', .008))
            for y in (.30, .74): P.append(box(s*(skin(y, a)+.006), y, a+.002, .022, .085, .035, 'paint', .007))
        # sill and step
        zb = AX[1]+AR; P.append(box(s*.86, -.02, (AX[0]-AR+zb)/2, .12, .13, AX[0]-AR-zb, 'under', .02)); P.append(box(s*.99, -.12, (AX[0]-AR+zb)/2, .17, .035, AX[0]-AR-zb-.12, 'trim', .012))
        for i in range(9): P.append(box(s*.99, -.099, zb+.18+i*(AX[0]-AR-zb-.36)/8, .13, .008, .03, 'steel', .003))
        for z in (AX[0]-AR-.12, zb+.12): P.append(box(s*.92, -.075, z, .16, .04, .05, 'under', .01))
        # back side: bed or the tail of the wagon
        a = rear-.012 if not suv else -.85; b = -2.38; top = .90 if not suv else .985
        A = [p for p in arch(AX[1], 14, 166, n=13) if p[0] < a-.01]
        if two: P.append(panel([(b, .10), (b, top), (a, top), (a, A[0][1]), *A, (AX[1]-AR*.985, .03)], 'paint', s))
        else: P.append(panel([(b, .10), (b, top), (a, top), (a, .03), (AX[1]+AR*.985, .03), *A, (AX[1]-AR*.985, .03)], 'paint', s))
        # arches: flat facets in black
        for cz in AX:
            o1 = arch(cz, 2, 178, AR+.075, 13); i1 = arch(cz, 2, 178, AR-.012, 13); P.append(panel(o1+i1[::-1], 'trim', s, thick=.10, r=.012, lift=.045))
            for k in (2, 5, 7, 10): z, y = [(p+q)/2 for p, q in zip(o1[k], i1[k])]; P.append(box(s*(skin(y, z)+.047), y, z, .008, .018, .018, 'steel', .004))
            # inner wheel house
            h = [(z, y) for z, y in arch(cz, -12, 192, AR+.01, 15)]; bm = bmesh.new(); u = [bm.verts.new((s*.90, y, z)) for z, y in h]; w = [bm.verts.new((s*.42, y, z)) for z, y in h]
            for i in range(len(h)-1): bm.faces.new((u[i], u[i+1], w[i+1], w[i]))
            bm.faces.new(w); o = obj('house', bm, 'under'); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = .012; m.offset = 0; bake(o); outward(o); P.append(o)
            P.append(box(s*.88, WY+.0, cz-AR-.03, .20, .30, .015, 'rubber', .004))   # mud flap
        # mirror
        P.append(tube(round_path([(s*.90, .97, .66), (s*1.03, 1.0, .70), (s*1.07, 1.06, .70)], .04), .016, 'trim')); P.append(box(s*1.085, 1.165, .70, .17, .24, .075, 'trim', .03, taper=.92, seg=3)); P.append(box(s*1.085, 1.165, .659, .14, .20, .008, 'chrome', .003))
        # tail lamps, upright
        P.append(box(s*.845, .60, -2.385, .115, .36, .05, 'trim', .012)); P.append(box(s*.845, .68, -2.405, .085, .15, .04, 'red', .01)); P.append(box(s*.845, .55, -2.405, .085, .075, .04, 'amber', .01)); P.append(box(s*.845, .465, -2.405, .085, .065, .04, 'lamp', .01))
    # bonnet with two long ribs
    def bon(u, v):
        x = (u*2-1)*(.893-max(0, v-.70)**2*.42); z = .82+v*1.335; rib = math.exp(-((abs(u*2-1)-.52)/.085)**2)*.030*min(1, (1-v)*7)*min(1, v*9); return (x, 1.018-v*v*.066-abs(u*2-1)**4*.030+rib, z)
    P.append(surf(41, 24, bon, 'paint'))
    for i in range(2): P.append(box((i*2-1)*.18, 1.026, 1.02, .22, .014, .13, 'trim', .005))
    # cowl
    P.append(box(0, .995, .775, 1.70, .05, .13, 'trim', .015))
    # nose: a body coloured frame, a dark band across it with slab lamps
    P.append(hull([(x*sx, y, z) for sx in (-1, 1) for x, y, z in ((.885, .17, 2.17), (.885, .17, 1.95), (.862, .932, 2.125), (.862, .932, 1.95), (.74, .17, 2.225), (.72, .938, 2.165))], 'paint', .025, 3))
    P.append(box(0, .625, 2.205, 1.60, .275, .07, 'trim', .03, seg=3))
    for i in range(3): P.append(box(0, .545+i*.08, 2.245, .86, .028, .03, 'steel' if i == 1 else 'under', .008))
    for i in range(7): P.append(box(-.36+i*.12, .625, 2.232, .014, .23, .02, 'under', .004))
    for s in (-1, 1):
        P.append(box(s*.615, .625, 2.235, .295, .20, .05, 'under', .02, seg=3)); P.append(box(s*.615, .625, 2.262, .27, .175, .018, 'chrome', .012, seg=3))
        for j in (0, 1): P.append(box(s*.615, .582+j*.086, 2.276, .245, .072, .016, 'lamp', .01, seg=3))
        P.append(box(s*.80, .625, 2.205, .055, .19, .075, 'amber', .012)); P.append(box(s*.33, .39, 2.222, .26, .05, .02, 'under', .008))
    # cabin
    w0, w1 = .885, .745; a0, a1 = .74, .10
    P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((w0, .96, a0), (w0, .96, rear), (w1+.012, roof-.07, a1+.06), (w1-.02, roof-.005, a1-.05), (w1+.012, roof-.09, rear+.07 if not suv else rear+.10), (w1-.02, roof-.005, rear+.20))], 'paint', .03, 4))
    P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((w1-.02, roof-.02, a1-.03), (w1-.075, roof+.028, a1-.12), (w1-.02, roof-.02, rear+.17), (w1-.075, roof+.028, rear+.26))], 'roof', .018, 3))
    for i in range(5 if not suv else 7): P.append(box((i-(2 if not suv else 3))*(.26 if not suv else .19), roof+.030, (a1-.14+rear+.28)/2, .045, .012, (a1-rear)-.62, 'roof', .005))
    def side(y, z): t = (y-.96)/(roof-.07-.96); return w0+(w1+.012-w0)*t+.002
    def fz(y): return a0+(a1+.06-a0)*(y-.96)/(roof-.07-.96)
    P += window([(-.76, 1.045, fz(1.045)+.004), (.76, 1.045, fz(1.045)+.004), (.665, roof-.115, fz(roof-.115)+.004), (-.665, roof-.115, fz(roof-.115)+.004)], (0, .5, 1))
    for i in (-1, 1): P.append(tube([(i*.10+.22*i, 1.035, fz(1.035)+.03), (i*.10-.12, 1.10, fz(1.10)+.028), (i*.10-.30, 1.13, fz(1.13)+.026)], .007, 'rubber', 6))
    lo, hi = 1.035, roof-.125
    for s in (-1, 1):
        def W(z0, z1, front=False):
            f0, f1 = (fz(lo)-.10, fz(hi)-.10) if front else (z0, z0); P.extend(window([(s*side(lo, 0), lo, f0), (s*side(hi, 0), hi, f1), (s*side(hi, 0), hi, z1+(.05 if z1 < rear+.12 else 0)), (s*side(lo, 0), lo, z1)], (s, .1, 0)))
        if suv: W(0, -.10, True); W(-.22, -.90); W(-1.02, rear+.13)
        elif two: W(0, -.10, True); W(-.22, rear+.13)
        else: W(0, rear+.13, True)
    b0 = rear; b1 = rear+(.10 if suv else .07); bz = lambda y: b0+(b1-b0)*(y-.96)/(roof-.09-.96)-.004
    P += window([(-.70, 1.08, bz(1.08)), (.70, 1.08, bz(1.08)), (.62, roof-.16, bz(roof-.16)), (-.62, roof-.16, bz(roof-.16))], (0, .1, -1))
    # frame, axles, exhaust under it
    P.append(box(0, .02, .0, 1.60, .10, 4.1, 'under', .02))
    for s in (-1, 1): P.append(box(s*.40, -.08, -.05, .10, .14, 4.5, 'under', .02))
    P.append(tube(round_path([(.5, -.10, .6), (.52, -.13, -.8), (.62, -.10, -1.5), (.62, -.12, -2.42)], .2), .035, 'steel'))
    P.append(box(-.45, -.12, -.75, .45, .20, .7, 'under', .05))
    # bumpers
    P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((.955, .22, 1.98), (.955, .02, 1.98), (.93, .22, 2.24), (.93, .02, 2.20), (.62, .23, 2.36), (.62, -.03, 2.33))], 'trim', .025, 3)); P.append(box(0, .135, 2.352, 1.15, .055, .02, 'steel', .008)); P.append(box(0, -.075, 2.24, 1.05, .11, .02, 'steel', .008, Matrix.Rotation(math.radians(35), 3, 'X')))
    for s in (-1, 1): P.append(tube([(s*.42, -.01, 2.33), (s*.42, -.01, 2.42), (s*.42, .055, 2.43), (s*.42, .055, 2.34)], .017, 'red', 8)); P.append(box(s*.755, .13, 2.318, .16, .075, .03, 'lamp', .012, Matrix.Rotation(s*math.radians(21), 3, 'Y')))
    P.append(box(0, .06, -2.45, 1.80, .15, .12, 'trim', .03, seg=3)); P.append(box(0, .142, -2.45, 1.2, .012, .085, 'steel', .004)); P.append(tube([(0, .02, -2.45), (0, .02, -2.60), (0, .075, -2.60)], .025, 'steel'))
    if suv:
        P.append(box(0, .55, -2.36, 1.60, .82, .05, 'paint', .02)); P.append(box(-.55, .80, -2.395, .18, .05, .025, 'trim', .01))
        for y in (.32, .85): P.append(box(.78, y, -2.395, .05, .09, .04, 'paint', .01))
    else:
        f = rear-.05; mid = (f-2.36)/2; ln = f+2.36
        P.append(box(0, .36, mid, 1.74, .04, ln, 'under', .008))
        for i in range(11): P.append(box(-.75+i*.15, .388, mid, .07, .018, ln-.04, 'trim', .006))
        for s in (-1, 1): P.append(box(s*.855, .62, mid, .025, .50, ln, 'paint', .006)); P.append(box(s*.895, .905, mid, .105, .03, ln+.02, 'trim', .010)); P.append(hull([(s*x, y, z) for x in (.50, .85) for y, z in ((.38, AX[1]+.62), (.38, AX[1]-.62), (.56, AX[1]+.40), (.56, AX[1]-.40))], 'under', .02, 2))
        P.append(box(0, .63, f, 1.72, .52, .035, 'paint', .008)); P.append(box(0, .60, -2.375, 1.58, .56, .045, 'paint', .015)); P.append(box(0, .60, -2.402, 1.20, .30, .012, 'paint', .006)); P.append(box(0, .885, -2.375, 1.58, .025, .06, 'trim', .008)); P.append(box(0, .79, -2.408, .20, .05, .02, 'trim', .008))
    return merge('shell%d' % shape, P)

def extras(shape):
    """The parts the player can add. Each one is a mesh of its own."""
    suv, two = shape == 1, shape == 2; rear = -2.30 if suv else -.98 if two else -.42; roof = 1.78 if suv else 1.70; X = {}
    if suv:
        P = []
        for s in (-1, 1): P.append(tube(round_path([(s*.64, roof+.03, -.05), (s*.64, roof+.17, -.10), (s*.64, roof+.17, -2.0), (s*.64, roof+.03, -2.05)], .06), .018, 'trim')); P.append(tube([(s*.64, roof+.10, -.08), (s*.64, roof+.10, -2.02)], .011, 'trim', 6))
        for i in range(9): P.append(box(0, roof+.10, -.18-i*.215, 1.27, .018, .07, 'trim', .005))
        P.append(box(.12, roof+.24, -1.45, .80, .24, .62, 'steel', .02)); [P.append(box(.12, roof+.24, -1.45+d, .815, .25, .035, 'under', .006)) for d in (-.18, .18)]
        P.append(bag(-.26, roof+.21, -.72, .56, .22, .40)); X['rack11'] = merge('r', P)
    else:
        f = rear-.05; mid = (f-2.36)/2; ln = f+2.36; P = []
        for s in (-1, 1): P.append(tube(round_path([(s*.80, .90, f-.45), (s*.72, roof+.07, f-.13), (0, roof+.09, f-.13)], .12), .030, 'trim', 12)); P.append(tube([(s*.755, 1.35, f-.27), (s*.80, .92, f-.95)], .024, 'trim', 10))
        P.append(tube([(-.762, 1.30, f-.29), (.762, 1.30, f-.29)], .022, 'trim', 8)); X['rack%d1' % shape] = merge('r', P); P = []
        for s in (-1, 1):
            P.append(tube(round_path([(s*.89, .92, f-.06), (s*.89, 1.50, f-.06), (s*.89, 1.50, -2.32), (s*.89, .92, -2.32)], .08), .020, 'trim')); P.append(tube([(s*.89, 1.21, f-.06), (s*.89, 1.21, -2.32)], .014, 'trim', 8))
            for i in range(1, 4): z = f-.06+(-2.32-f+.06)*i/4; P.append(tube([(s*.89, .92, z), (s*.89, 1.50, z)], .014, 'trim', 8))
        P.append(tube([(-.87, 1.50, -2.30), (.87, 1.50, -2.30)], .018, 'trim')); X['rack%d2' % shape] = merge('r', P)
        X['load%d' % shape] = merge('l', [bag(-.36, .55, -1.78, .70, .34, .56), box(.40, .64, -1.86, .58, .50, .42, 'steel', .02), box(.40, .90, -1.86, .60, .035, .44, 'under', .01), bag(.38, .47, -1.36, .40, .18, .30)])
    P = [box(0, roof+.075, .02, 1.16, .075, .07, 'trim', .018)] + [box(i*.222, roof+.077, .058, .195, .055, .02, 'chrome', .008) for i in range(-2, 3)] + [box(i*.222, roof+.077, .068, .18, .042, .012, 'lamp', .006) for i in range(-2, 3)] + [box(s*.52, roof+.035, .0, .04, .05, .05, 'trim', .008) for s in (-1, 1)]; X['lights%d' % shape] = merge('l', P)
    X['snork%d' % shape] = merge('s', [box(.945, .84, 1.02, .05, .16, .30, 'trim', .02), tube(round_path([(.955, .86, .98), (.955, 1.02, .80), (.80, roof-.02, .20), (.80, roof+.05, .18)], .10), .036, 'trim', 12), box(.80, roof+.12, .20, .12, .14, .13, 'trim', .03, seg=3), box(.80, roof+.12, .268, .09, .10, .01, 'under', .003)])
    # stripes: our own patterns
    z1 = rear+.05; st = {}
    def strip(poly, role): return [panel(poly, role, s, thick=.004, r=.001, lift=.0035) for s in (-1, 1)]
    a, b = .74, max(z1, -.80) if suv else z1
    st[1] = sum([strip([(a-i*.115, .675), (a-i*.115-.0575, .745), (a-(i+1)*.115, .675), (a-i*.115-.0575, .605)], 'red' if i % 2 == 0 else 'sand') for i in range(int((a-b)/.115))], [])
    st[2] = strip([(a, .73), (b, .73), (b, .665), (a, .665)], 'under')+strip([(a, .645), (b, .645), (b, .62), (a, .62)], 'red')
    st[3] = sum([strip([(a-i*.17, .92), (a-i*.17-.09, .92), (a-i*.17-.34, .40), (a-i*.17-.25, .40)], 'amber' if i % 2 == 0 else 'under') for i in range(int((a-b-.34)/.17)+1)], [])
    st[4] = strip([(a-(a-b)*t/12, .58+.05*math.sin(t*.8)+t*.012) for t in range(13)]+[(a-(a-b)*t/12, .50+.04*math.sin(t*.8+.5)+t*.004) for t in range(12, -1, -1)], 'sand')
    for k, v in st.items():
        if v: X['stripe%d%d' % (shape, k)] = merge('s', v)
    return X
def bag(x, y, z, w, h, d):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.subdivide_edges(bm, edges=bm.edges, cuts=6, use_grid_fill=True)
    for v in bm.verts:
        c = v.co*2; f = 1-.10*(abs(c.x)**3+abs(c.z)**3)*.5+.02*math.sin(c.x*7+c.z*5); v.co = Vector((x+v.co.x*w*(1-.12*abs(c.y)**3), y+v.co.y*h*f, z+v.co.z*d*(1-.12*abs(c.y)**3)))
    o = obj('bag', bm, 'cloth'); m = o.modifiers.new('s', 'SUBSURF'); m.levels = 1; bake(o)
    return merge('bag', [o]+[tube([(x+s*w*.25, y-h*.45, z+d*.51), (x+s*w*.25, y+h*.51, z+d*.40), (x+s*w*.25, y+h*.52, z-d*.40), (x+s*w*.25, y-h*.45, z-d*.51)], .010, 'under', 6) for s in (-1, 1)])

def fronts():
    A = [tube(round_path([(-.46, .02, 2.40), (-.46, .74, 2.40), (.46, .74, 2.40), (.46, .02, 2.40)], .14), .030, 'trim', 12), tube([(-.46, .40, 2.40), (.46, .40, 2.40)], .020, 'trim')]
    B = [hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((.98, .30, 2.02), (.98, .0, 2.02), (.95, .32, 2.30), (.95, .02, 2.30), (.60, .34, 2.50), (.60, -.02, 2.47))], 'trim', .02, 3), tube(round_path([(-.66, .30, 2.44), (-.60, .84, 2.40), (.60, .84, 2.40), (.66, .30, 2.44)], .12), .032, 'trim', 12)]
    B += [tube([(s*.30, .32, 2.45), (s*.30, .83, 2.40)], .020, 'trim') for s in (-1, 1)]+[lathe([(-.24, .0), (-.24, .06), (-.20, .062), (-.20, .045), (.20, .045), (.20, .062), (.24, .06), (.24, 0)], lambda k: 'steel' if 2 < k < 5 else 'under', 20)]
    for v in B[-1].data.vertices: v.co += Vector((0, .40, 2.44))
    B.append(tube([(0, .36, 2.50), (0, .27, 2.54), (.02, .20, 2.53)], .014, 'red', 8)); B += [box(0, .20, 2.50, .36, .09, .03, 'steel', .01)]
    for s in (-1, 1):
        o = lathe([(-.05, 0), (-.05, .07), (.03, .098), (.05, .098), (.05, .085), (.045, 0)], lambda k: 'lamp' if k > 3 else 'under', 24)
        for v in o.data.vertices: v.co = Vector((v.co.z+s*.76, v.co.y+.44, v.co.x+2.36))
        B.append(outward(o))
    return dict(front0=merge('f', A), front2=merge('f', B))
def pipes():
    P = []
    for s in (-1, 1): P.append(tube(round_path([(s*.80, -.02, -.55), (s*1.0, -.03, -.62), (s*1.04, -.03, -.78)], .08), .045, 'steel', 14)); P.append(tube([(s*1.032, -.03, -.74), (s*1.06, -.03, -.86)], .055, 'chrome', 14))
    return merge('p', P)

def wheel(style):
    """Axle along x, radius 1, half width .36; +x is the outside."""
    W = .36; P = [lathe([(-W*.55, .60), (-W*.95, .66), (-W, .80), (-W*.93, .93), (-W*.80, .975), (W*.80, .975), (W*.93, .93), (W, .80), (W*.95, .66), (W*.55, .60)], lambda k: 'rubber', 48)]
    n = 26
    for i in range(n):
        a = i*2*math.pi/n; R = Matrix.Rotation(-a, 3, 'X')
        for sx, da, w in ((-.62, .0, .20), (0, .5, .22), (.62, .0, .20)):
            r = Matrix.Rotation(-(a+da*2*math.pi/n), 3, 'X'); c = r @ Vector((sx*W, .985, 0)); P.append(box(*c, W*w*2.2, .055, .15, 'rubber', .012, r @ Matrix.Rotation(sx*.5, 3, 'Y'), seg=1))
        for s in (-1, 1): c = R @ Vector((s*W*.955, .885, 0)); P.append(box(*c, .035, .12, .10, 'rubber', .008, R, seg=1))
    P.append(lathe([(-W*.60, .575), (-W*.60, .615), (-W*.45, .60), (-W*.40, .55), (W*.45, .55), (W*.60, .60), (W*.68, .635), (W*.70, .615), (W*.62, .575), (W*.40, .53), (-W*.40, .53)], lambda k: 'rimA', 48))
    P.append(lathe([(-.02, 0), (-.02, .42), (-.05, .42), (-.05, 0)], lambda k: 'steel', 36))   # brake disc
    def spoke(a, w0, w1, x0, x1, role, r0=.13, r1=.565, t=.05):
        R = Matrix.Rotation(-a, 3, 'X'); q = [Vector(p) for p in ((x0, r0, -w0), (x0, r0, w0), (x1, r1, w1), (x1, r1, -w1))]; pts = [R @ p for p in q]+[R @ (p-Vector((t, 0, 0))) for p in q]; return hull(pts, role, .012, 2)
    if style == 0:     # steel disc with round holes
        P.append(lathe([(W*.50, 0), (W*.50, .20), (W*.42, .28), (W*.30, .44), (W*.44, .555), (W*.36, .56)], lambda k: 'rimA', 40))
        for i in range(10): a = i*math.pi/5; R = Matrix.Rotation(-a, 3, 'X'); c = R @ Vector((W*.385, .415, 0)); o = lathe([(-.012, 0), (-.012, .055), (.012, .050), (.012, 0)], lambda k: 'under', 14); [setattr(v, 'co', v.co+c) for v in o.data.vertices]; P.append(o)
    elif style == 1: P += [spoke(i*math.pi/3, .070, .115, W*.48, W*.58, 'rimA') for i in range(6)]
    elif style == 2: P += [spoke(i*math.pi/6+(.10 if i % 2 else -.10), .034, .034, W*.46, W*.60, 'rimA') for i in range(12)]
    else:
        P += [spoke(i*math.pi/4, .05, .085, W*.44, W*.60, 'rimA') for i in range(8)]; P.append(lathe([(W*.60, .555), (W*.73, .575), (W*.73, .625), (W*.60, .645)], lambda k: 'rimB', 48))
        for i in range(16): c = Matrix.Rotation(-i*math.pi/8, 3, 'X') @ Vector((W*.74, .60, 0)); P.append(box(*c, .02, .024, .024, 'steel', .005, seg=1))
    P.append(lathe([(W*.40, .16), (W*.60, .145), (W*.72, .10), (W*.74, 0)], lambda k: 'under' if style else 'rimA', 24))
    for i in range(6): c = Matrix.Rotation(-(i+.5)*math.pi/3, 3, 'X') @ Vector((W*.56, .185, 0)); P.append(box(*c, .05, .035, .035, 'chrome', .008, seg=1))
    for o in P: outward(o)
    return merge('wheel%d' % style, P)

if __name__ == '__main__':
    out = sys.argv[1]; fresh(); parts = []; WH = [wheel(i) for i in range(4)]; F = fronts(); F['pipes'] = pipes(); S = []
    for i in range(3): S.append((shell(i), extras(i)))
    T = [tree([s]) for s, _ in S]; import time; t0 = time.time()
    def put(n, o, trees, floor=None, reach=.5):
        d = data(o, ROLES); d['A'] = occlusion(d['P'], d['N'], trees, reach, floor); parts.append((n, d))
    for i, (s, X) in enumerate(S):
        put('shell%d' % i, s, [T[i]], -.62)
        for n, o in X.items(): put(n, o, [tree([o]), T[i]] if not n.startswith('stripe') else [T[i]], -.62)
    for n, o in F.items(): put(n, o, [tree([o]), T[0]], -.62)
    for i, o in enumerate(WH): put('wheel%d' % i, o, [tree([o])], None, .35)
    print('ao', time.time()-t0); write(out, parts); bpy.ops.wm.save_as_mainfile(filepath='/tmp/car.blend')
