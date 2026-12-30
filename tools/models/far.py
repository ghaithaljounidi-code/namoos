"""Light copies for far away: python3 far.py  -- adds NAME_far next to the big parts of tent, nature (houses) and car (wheels). Run it after building any of those files.
Points that fall in one small box become one point; roles and hard edges stay apart, so colours do not run and no gaps open."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from look import read; from nm import write; import numpy as np
M = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/')
def light(d, cell):
    P = d['P']; q = np.floor(P/cell+.5).astype('i8'); _, box = np.unique(q, axis=0, return_inverse=True); box = box.ravel(); n = box.max()+1; c = np.bincount(box, minlength=n); mean = np.stack([np.bincount(box, P[:, i], n)/c for i in range(3)], 1)
    side = np.abs(d['N'].astype('f4')).argmax(1)*2+(np.take_along_axis(d['N'].astype('f4'), np.abs(d['N'].astype('f4')).argmax(1)[:, None], 1).ravel() > 0)
    _, first, v = np.unique(np.stack([box, d['R'].astype('i8'), side], 1), axis=0, return_index=True, return_inverse=True); v = v.ravel(); m = len(first); k = np.bincount(v, minlength=m)
    avg = lambda a: np.bincount(v, a.astype('f8'), m)/k
    N = np.stack([avg(d['N'][:, i]) for i in range(3)], 1); T = v[d['T'].astype('i8')]; b = box[first]; B = b[T]; ok = (B[:, 0] != B[:, 1]) & (B[:, 1] != B[:, 2]) & (B[:, 0] != B[:, 2]); T, B = T[ok], B[ok]
    _, u = np.unique(np.sort(B, 1), axis=0, return_index=True); T = T[np.sort(u)]; used, T2 = np.unique(T, return_inverse=True)
    return dict(P=mean[b][used].astype('f4'), N=N[used].astype('f4'), U=d['U'][first][used], R=d['R'][first][used], A=(avg(d['A'])/255)[used], T=T2.reshape(-1, 3))
def add(file, want):
    D = read(M+file+'.bytes'); out = []
    for name, d in D.items():
        cell = next((c for k, c in want if name.startswith(k)), None)
        if name.endswith('_far') and cell: continue
        d = dict(d); d['A'] = d['A']/255.; d['N'] = d['N'].astype('f4'); out.append((name, d))
        if cell: out.append((name+'_far', light(D[name], cell)))
    write(M+file+'.bytes', out)
add('tent', [('tent', .20)]); add('nature', [('house', .24)]); add('car', [('wheel', .11), ('shell', .06)])
