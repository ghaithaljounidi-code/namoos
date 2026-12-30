"""Puts the world and the buttons of NamoosStore together: python3 join.py Shots/Store out"""
import sys, os, glob, numpy as np; from PIL import Image
S, O = sys.argv[1], sys.argv[2]; os.makedirs(O, exist_ok=True)
lin = lambda x: np.where(x <= .04045, x/12.92, ((x+.055)/1.055)**2.4); srgb = lambda x: np.where(x <= .0031308, x*12.92, 1.055*np.clip(x, 1e-9, 1)**(1/2.4)-.055)
load = lambda f: lin(np.asarray(Image.open(f).convert('RGB'), 'f4')/255)
for b in sorted(glob.glob(S+'/*_b.png')):
    n = os.path.basename(b)[:-6]; B, W = load(b), load(b[:-5]+'w.png'); clear = np.clip((W-B).mean(2, keepdims=True), 0, 1); im = Image.fromarray((np.clip(srgb(load(b[:-6]+'.png')*clear+B), 0, 1)*255+.5).astype('u1')); im.save(O+'/'+n+'.png'); print(n, im.size)
