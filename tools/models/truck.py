"""The big pickup, in three designs of our own (no real maker's shape, badge or name).
0 shield: one light bar over a slab grille with four pillars. 1 falcon: a beak bonnet and slanted eyes. 2 fort: stepped battlement grille and round lamps.
python3 truck.py out.bytes"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import car
from car import *
AX2 = (1.86, -1.92); WY2 = -.08; AR2 = .72; FZ = 2.78; RZ = -2.98; BELT = 1.10; ROOF = 1.86; C0, C1 = 1.02, -1.16
def skin2(y, z):
    k = [(-.12, .925), (.02, .965), (.26, .992), (.60, 1.008), (.72, 1.010), (.78, .992), (.94, .982), (1.20, .952)]
    for (a, p), (b, q) in zip(k, k[1:]):
        if y <= b: t = max(0, (y-a)/(b-a)); r = p+(q-p)*t; break
    else: r = k[-1][1]
    return r-max(0, z-2.30)**2*.34-max(0, -z-2.75)**2*.3
def patch():
    car.skin = skin2; car.AX = AX2; car.WY = WY2; car.AR = AR2
    src = {}
patch()
def arch2(cz, a0, a1, r=AR2, n=13): return car.arch(cz, a0, a1, r, n) if False else _arch(cz, a0, a1, r, n)
def _arch(cz, a0, a1, r, n):
    out = []
    for i in range(n):
        a = math.radians(a0+(a1-a0)*i/(n-1)); q = (a+math.pi/8) % (math.pi/4)-math.pi/8; rr = r*(math.cos(math.pi/8)/math.cos(q)*.45+.55); out.append((cz+math.cos(a)*rr, WY2+math.sin(a)*rr))
    return out
def side_panel(poly, role, s, thick=.03, r=.008, lift=0):
    bm = bmesh.new(); bm.faces.new([bm.verts.new((0, y, z)) for z, y in poly])
    for y in (.02, .14, .26, .40, .52, .60, .66, .72, .75, .78, .86, .94, 1.04): bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0, y, 0), plane_no=(0, 1, 0))
    for z in (2.72, 2.60, 2.45, -2.80, -2.90): bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
    for v in bm.verts: v.co.x = s*(skin2(v.co.y, v.co.z)+lift)
    bm.normal_update()
    if sum(f.normal.x*f.calc_area() for f in bm.faces)*s < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    o = obj('panel', bm, role); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = thick; m.offset = -1; bake(o); return bevel(o, r, 2, 40)
def disc(x, y, z, r, role, t=.03, ring=None):
    o = lathe([(-t, 0), (-t, r), (t*.4, r), (t, r*.90), (t*1.05, 0)], lambda k: role if k >= 3 or ring is None else ring, 28)
    for v in o.data.vertices: v.co = Vector((v.co.z+x, v.co.y+y, v.co.x+z))
    return outward(o)

def body(kind):
    P = []; TOP = 1.165
    for s in (-1, 1):
        hood = 1.115 if kind != 1 else 1.085
        P.append(side_panel([(C0+.075, .03), (AX2[0]-AR2*.985, .03), *reversed(_arch(AX2[0], 14, 166, AR2, 13)), (AX2[0]+AR2*.985, .03), (FZ-.05, .10), (FZ, .48), (FZ-.015, hood-.025), (FZ-.30, hood), (C0+.075, 1.13)], 'paint', s))
        # four doors
        ar = [p for p in _arch(AX2[1], 14, 166, AR2, 13) if p[0] > C1+.02 and p[1] > .03]
        for a, b in ((C0+.06, -.02), (-.035, C1)):
            poly = [(a, .03), (a, 1.13), (b, 1.13), (b, .03)]
            if b == C1 and ar: poly = [(a, .03), (a, 1.13), (b, 1.13), (b, ar[-1][1]), *reversed(ar)]
            P.append(side_panel(poly, 'paint', s)); hz, hy = b+.17, .95; P.append(box(s*(skin2(hy, hz)+.004), hy, hz, .012, .060, .24, 'trim', .006)); P.append(box(s*(skin2(hy, hz)+.032), hy+.004, hz, .020, .030, .20, 'chrome' if kind == 0 else 'trim', .009))
        P.append(side_panel([(C0+.02, .20), (C0+.02, .29), (C1+.10, .29), (C1+.10, .20)], 'trim', s, thick=.02, lift=.012))
        # step
        a, b = AX2[0]-AR2-.02, AX2[1]+AR2+.02; P.append(box(s*.93, -.01, (a+b)/2, .12, .14, a-b, 'under', .02)); P.append(box(s*1.075, -.13, (a+b)/2, .20, .05, a-b-.10, 'trim', .02))
        for i in range(11): P.append(box(s*1.075, -.10, b+.16+i*(a-b-.32)/10, .15, .010, .035, 'steel', .003))
        # bed side
        A = [p for p in _arch(AX2[1], 14, 166, AR2, 13) if p[0] < C1-.02]
        P.append(side_panel([(RZ+.03, .10), (RZ, .40), (RZ, TOP-.05), (RZ+.06, TOP), (C1-.014, TOP), (C1-.014, A[0][1]), *A, (AX2[1]-AR2*.985, .03)], 'paint', s))
        for cz in AX2:
            o1 = _arch(cz, 2, 178, AR2+.085, 13); i1 = _arch(cz, 2, 178, AR2-.012, 13); P.append(side_panel(o1+i1[::-1], 'trim' if kind != 0 else 'paint', s, thick=.13, r=.018, lift=.065))
            h = _arch(cz, -12, 192, AR2+.01, 15); bm = bmesh.new(); u = [bm.verts.new((s*.95, y, z)) for z, y in h]; w = [bm.verts.new((s*.44, y, z)) for z, y in h]
            for i in range(len(h)-1): bm.faces.new((u[i], u[i+1], w[i+1], w[i]))
            bm.faces.new(w); o = obj('house', bm, 'under'); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = .012; m.offset = 0; bake(o); P.append(outward(o)); P.append(box(s*.93, WY2, cz-AR2-.03, .22, .32, .015, 'rubber', .004))
        # tow mirror
        P.append(tube(round_path([(s*.97, 1.10, .90), (s*1.12, 1.13, .94), (s*1.17, 1.20, .94)], .04), .020, 'trim')); P.append(box(s*1.19, 1.34, .94, .20, .32, .09, 'trim', .035, taper=.94, seg=3)); P.append(box(s*1.19, 1.34, .892, .165, .27, .008, 'chrome', .003)); P.append(box(s*1.19, 1.31, .99, .15, .03, .012, 'amber', .004))
        # tail lamps
        if kind == 2:
            for y, r in ((.98, 'red'), (.80, 'red'), (.62, 'amber')): o = disc(0, 0, 0, .072, r, .028, 'trim'); [setattr(v, 'co', Vector((v.co.x+s*.895, v.co.y+y, -v.co.z+RZ-.012))) for v in o.data.vertices]; P.append(outward(o))
        else:
            P.append(box(s*.905, .82, RZ-.004, .13, .50, .055, 'trim', .014)); P.append(box(s*.905, .93, RZ-.028, .095, .23, .04, 'red', .012)); P.append(box(s*.905, .72, RZ-.028, .095, .09, .04, 'amber', .012)); P.append(box(s*.905, .62, RZ-.028, .095, .07, .04, 'lamp', .012))
    # bonnet
    if kind == 0: lift = lambda x, v: .055*(1/(1+math.exp((abs(x)-.55)*26)))*min(1, (1-v)*9)*min(1, v*8)
    elif kind == 1: lift = lambda x, v: (.075*max(0, 1-abs(x)*(1.4+v*1.5)) + .030*math.exp(-((abs(x)-.70+v*.28)/.06)**2))*min(1, (1-v)*8+.35)*min(1, v*8)
    else: lift = lambda x, v: .035*(abs(x) < .36)*min(1, (1-v)*12)*min(1, v*10)+.020*math.exp(-((abs(x)-.80)/.05)**2)
    drop = (.055, .105, .035)[kind]
    P.append(surf(61, 30, lambda u, v: ((u*2-1)*(.962-max(0, v-.72)**2*.40), 1.150-v*v*drop-abs(u*2-1)**5*.040+lift(u*2-1, v), C0+.08+v*(FZ-C0-.14)), 'paint'))
    P.append(box(0, 1.125, C0+.03, 1.86, .06, .15, 'trim', .018))
    if kind == 0: P.append(box(0, 1.185, 1.66, .60, .035, .30, 'trim', .015)); P += [box(-.24+i*.12, 1.207, 1.66, .07, .010, .25, 'under', .003) for i in range(5)]
    if kind == 2: P += [box(s*.50, 1.172, 1.60, .16, .018, .40, 'trim', .006) for s in (-1, 1)]
    nose(kind, P)
    # cab
    w0, w1 = .945, .800; a0, a1 = C0-.02, .30
    P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((w0, 1.08, a0), (w0, 1.08, C1), (w1+.012, ROOF-.07, a1+.06), (w1-.03, ROOF-.005, a1-.05), (w1+.012, ROOF-.09, C1+.07), (w1-.03, ROOF-.005, C1+.20))], 'paint', .035, 4))
    P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((w1-.03, ROOF-.02, a1-.03), (w1-.10, ROOF+.030, a1-.14), (w1-.03, ROOF-.02, C1+.17), (w1-.10, ROOF+.030, C1+.28))], 'roof', .02, 3))
    for x in (-.52, -.26, 0, .26, .52): P.append(box(x, ROOF+.032, (a1+C1)/2+.06, .05, .012, a1-C1-.66, 'roof', .005))
    if kind != 1: P += [box(x, ROOF+.052, a1-.20, .11, .035, .06, 'amber', .012) for x in (-.50, -.25, 0, .25, .50)]
    side = lambda y: w0+(w1+.012-w0)*(y-1.08)/(ROOF-.07-1.08)+.002; fz = lambda y: a0+(a1+.06-a0)*(y-1.08)/(ROOF-.07-1.08); lo, hi = 1.165, ROOF-.125
    P.extend(window([(-.82, 1.17, fz(1.17)+.004), (.82, 1.17, fz(1.17)+.004), (.715, ROOF-.115, fz(ROOF-.115)+.004), (-.715, ROOF-.115, fz(ROOF-.115)+.004)], (0, .5, 1)))
    for i in (-1, 1): P.append(tube([(i*.10+.24*i, 1.16, fz(1.16)+.03), (i*.10-.12, 1.22, fz(1.22)+.028), (i*.10-.32, 1.25, fz(1.25)+.026)], .008, 'rubber', 6))
    for s in (-1, 1):
        for z0, z1, front in ((0, .03, True), (-.09, C1+.15, False)): f0, f1 = (fz(lo)-.11, fz(hi)-.11) if front else (z0, z0); P.extend(window([(s*side(lo), lo, f0), (s*side(hi), hi, f1), (s*side(hi), hi, z1+(0 if front else .06)), (s*side(lo), lo, z1)], (s, .1, 0)))
    bz = lambda y: C1+.07*(y-1.08)/(ROOF-.09-1.08)-.004; P.extend(window([(-.76, 1.20, bz(1.20)), (.76, 1.20, bz(1.20)), (.67, ROOF-.16, bz(ROOF-.16)), (-.67, ROOF-.16, bz(ROOF-.16))], (0, .1, -1)))
    # under it
    P.append(box(0, .04, .0, 1.72, .10, 5.3, 'under', .02))
    for s in (-1, 1): P.append(box(s*.44, -.08, -.05, .11, .16, 5.6, 'under', .02)); P.append(tube(round_path([(s*.56, -.10, .6), (s*.58, -.13, -1.0), (s*.74, -.10, -2.0), (s*.74, -.12, RZ-.05)], .2), .042, 'steel')); P.append(tube([(s*.74, -.12, RZ+.12), (s*.74, -.125, RZ-.10)], .056, 'chrome', 14))
    P.append(box(-.50, -.13, -.60, .46, .22, .9, 'under', .05))
    # back bumper, tailgate, bed
    P.append(box(0, .10, RZ-.10, 1.98, .19, .16, 'trim' if kind else 'chrome', .035, seg=3)); P.append(box(0, .20, RZ-.10, 1.3, .012, .12, 'steel', .004)); P.append(tube([(0, .02, RZ-.10), (0, .02, RZ-.27), (0, .09, RZ-.27)], .03, 'steel'))
    f = C1-.05; mid = (f+RZ+.02)/2; ln = f-RZ-.02
    P.append(box(0, .46, mid, 1.84, .04, ln, 'under', .008)); P += [box(-.80+i*.16, .488, mid, .08, .018, ln-.04, 'trim', .006) for i in range(11)]
    for s in (-1, 1): P.append(box(s*.915, .82, mid, .03, .66, ln, 'paint', .006)); P.append(box(s*.952, TOP+.006, mid, .12, .035, ln+.02, 'trim', .012)); P.append(hull([(s*x, y, z) for x in (.54, .91) for y, z in ((.48, AX2[1]+.70), (.48, AX2[1]-.70), (.70, AX2[1]+.45), (.70, AX2[1]-.45))], 'under', .02, 2))
    P.append(box(0, .82, f, 1.82, .68, .035, 'paint', .008)); P.append(box(0, .79, RZ+.015, 1.68, .70, .055, 'paint', .018)); P.append(box(0, .32, RZ+.02, 1.80, .27, .05, 'paint', .015)); P.append(box(0, 1.15, RZ+.015, 1.68, .03, .07, 'trim', .01))
    if kind == 0: P.append(box(0, .93, RZ-.018, 1.60, .055, .03, 'red', .01)); P.append(box(0, .66, RZ-.016, 1.30, .22, .012, 'paint', .008))
    elif kind == 1: P += [hull([(s*x, y, RZ-.012+d) for d in (0, -.016) for x, y in ((.05, .84), (.70, 1.02), (.70, .92), (.05, .72))], 'trim', .004, 1) for s in (-1, 1)]
    else: P += [box(-.60+i*.30, .82, RZ-.018, .17, .40, .02, 'paint', .012) for i in range(5)]
    P.append(box(0, 1.05, RZ-.022, .24, .055, .025, 'trim', .01))
    return merge('truck%d' % kind, P)

def nose(kind, P):
    Z = FZ-.02
    if kind == 0:
        P.append(hull([(x*sx, y, z) for sx in (-1, 1) for x, y, z in ((.955, .22, Z-.02), (.955, .22, Z-.24), (.94, 1.05, Z-.03), (.94, 1.05, Z-.24), (.80, .22, Z+.065), (.80, 1.075, Z+.035))], 'paint', .035, 3))
        P.append(box(0, .985, Z+.055, 1.80, .060, .05, 'trim', .014)); P.append(box(0, .985, Z+.078, 1.74, .026, .02, 'lamp', .008))
        P.append(box(0, .66, Z+.055, 1.16, .50, .05, 'under', .05, seg=3))
        for i in range(4): P.append(box(-.435+i*.29, .66, Z+.082, .115, .47, .035, 'chrome', .022, seg=3))
        P.append(box(0, .66, Z+.092, 1.22, .075, .03, 'trim', .015))
        for s in (-1, 1):
            P.append(box(s*.765, .70, Z+.030, .27, .40, .09, 'trim', .035, seg=3)); P += [box(s*.765, .80-j*.125, Z+.080, .20, .085, .02, 'lamp', .012, seg=3) for j in range(3)]; P.append(box(s*.915, .70, Z-.005, .05, .36, .09, 'amber', .012))
        P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((1.03, .30, Z-.22), (1.03, .0, Z-.22), (1.0, .32, Z+.10), (1.0, .02, Z+.06), (.70, .34, Z+.20), (.70, -.03, Z+.16))], 'chrome', .035, 3)); P.append(box(0, .15, Z+.19, 1.10, .13, .03, 'under', .02))
    elif kind == 1:
        P.append(hull([(x*sx, y, z) for sx in (-1, 1) for x, y, z in ((.955, .22, Z-.04), (.955, .22, Z-.26), (.93, 1.0, Z-.08), (.93, 1.0, Z-.26), (.30, .30, Z+.13), (.26, 1.045, Z+.02), (.70, .24, Z+.05), (.70, 1.02, Z-.01))], 'paint', .035, 3))
        zf = lambda x, y: Z+.145-max(0, abs(x)-.30)*.19-max(0, abs(x)-.70)*.10-(y-.30)*.140
        def plate(pts, role, t, off=0): return hull([(x, y, zf(x, y)+off+d) for d in (0, t) for x, y in pts], role, .010, 2)
        for s in (-1, 1):
            P.append(plate([(s*.02, .40), (s*.02, .86), (s*.50, .80), (s*.60, .52), (s*.40, .36)], 'under', .014, .006))   # half of the beak mask
            for j in range(4): y = .45+j*.105; P.append(plate([(s*.03, y), (s*.03, y+.040), (s*(.55-.02*j), y+.085), (s*(.55-.02*j), y+.055)], 'steel', .020, .018))
            P.append(plate([(s*.50, .90), (s*.90, .99), (s*.93, .80), (s*.60, .68)], 'trim', .024, .022)); P.append(plate([(s*.55, .875), (s*.88, .950), (s*.89, .905), (s*.58, .82)], 'lamp', .014, .044)); P.append(plate([(s*.61, .775), (s*.88, .86), (s*.89, .82), (s*.64, .725)], 'lamp', .014, .044)); P.append(plate([(s*.90, .70), (s*.93, .70), (s*.93, .50), (s*.90, .50)], 'amber', .03, .02))
        P.append(plate([(-.035, .34), (.035, .34), (.075, .97), (-.075, .97)], 'paint', .060, .004))
        P.append(hull([(s*x, y, z) for s in (-1, 1) for x, y, z in ((1.03, .30, Z-.24), (1.03, .02, Z-.24), (1.0, .36, Z+.02), (1.0, .06, Z), (.16, .28, Z+.30), (.16, -.02, Z+.24))], 'trim', .03, 3))
        for s in (-1, 1): P.append(box(s*.66, .20, Z+.160, .24, .07, .03, 'lamp', .012, Matrix.Rotation(s*math.radians(17), 3, 'Y')))
    else:
        P.append(hull([(x*sx, y, z) for sx in (-1, 1) for x, y, z in ((.955, .22, Z), (.955, .22, Z-.24), (.945, 1.075, Z), (.945, 1.075, Z-.24), (.86, .22, Z+.05), (.86, 1.095, Z+.045))], 'paint', .03, 3))
        P.append(box(0, .70, Z+.055, 1.72, .56, .04, 'trim', .04, seg=3))
        for i in range(5): P.append(box(-.40+i*.20, .66 if i % 2 else .705, Z+.082, .135, .38 if i % 2 else .47, .035, 'sand' if False else 'steel', .014, seg=3)); P.append(box(-.40+i*.20, .66 if i % 2 else .705, Z+.102, .075, .28 if i % 2 else .37, .012, 'under', .01))
        for s in (-1, 1):
            for x, y, r in ((.685, .80, .128), (.685, .555, .088)): P.append(disc(s*x, y, Z+.085, r*1.16, 'steel', .02)); P.append(disc(s*x, y, Z+.105, r, 'lamp', .022))
            P.append(box(s*.905, .70, Z+.02, .055, .34, .09, 'amber', .012))
        P.append(box(0, .14, Z+.06, 2.06, .28, .30, 'trim', .045, seg=3)); P.append(box(0, .14, Z+.215, 1.50, .10, .02, 'steel', .012))
        P.append(tube(round_path([(-.52, .20, Z+.24), (-.52, .72, Z+.21), (.52, .72, Z+.21), (.52, .20, Z+.24)], .14), .034, 'trim', 12))
    for s in (-1, 1): P.append(tube([(s*.42, .02, Z+.16), (s*.42, .02, Z+.30), (s*.42, .09, Z+.31), (s*.42, .09, Z+.18)], .020, 'red', 8))
    P.append(box(0, -.06, Z+.02, 1.2, .13, .03, 'steel', .01, Matrix.Rotation(math.radians(35), 3, 'X')))

if __name__ == '__main__':
    fresh(); parts = []; W = [wheel(i) for i in (1, 2, 3)]
    for i in range(3):
        o = body(i); d = data(o, ROLES); d['A'] = occlusion(d['P'], d['N'], [tree([o])], .5, -.72); parts.append((o.name, d)); print(o.name, len(d['T']))
    for o in W: d = data(o, ROLES); d['A'] = occlusion(d['P'], d['N'], [tree([o])], .35, None); parts.append((o.name, d))
    write(sys.argv[1], parts)
