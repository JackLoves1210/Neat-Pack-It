# holes.py <png>... : make enclosed near-white regions (>400 px) transparent
import sys, numpy as np
from PIL import Image
from scipy import ndimage
for f in sys.argv[1:]:
    im=np.asarray(Image.open(f)).copy(); w=(im[...,:3].min(-1)>244)&(im[...,3]>0)
    lab,n=ndimage.label(w); k=0
    for i in range(1,n+1):
        m=lab==i
        if m.sum()>400: im[ndimage.binary_dilation(m,iterations=1)&(im[...,:3].min(-1)>236),3]=0; k+=1
    Image.fromarray(im).save(f); print(f,k)
