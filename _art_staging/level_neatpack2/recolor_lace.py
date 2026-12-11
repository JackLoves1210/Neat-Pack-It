# recolor_lace.py src dst : remap a cream lace/doily to Neat Pack palette (cream fill, warm tan details, cocoa outline on alpha edge)
import sys, numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open(sys.argv[1]).convert('RGBA')).astype(np.float32)
L=a[...,:3]@np.array([.3,.59,.11])/255
lo,hi=np.percentile(L[a[...,3]>128],[3,60])
L=ndimage.median_filter(L,size=7)
t=np.clip((L-lo)/(hi-lo+1e-6),0,1)
t=np.where(t>0.72,1.0,np.where(t>0.38,0.6,0.0))[...,None]
dark=np.array([0xC9,0xA8,0x8E]); light=np.array([0xFF,0xF6,0xE8])
rgb=dark+(light-dark)*t
al=a[...,3]>128
edge=al&~ndimage.binary_erosion(al,iterations=3)
rgb[edge]=[0x5A,0x40,0x38]
out=np.dstack([rgb,a[...,3]]).clip(0,255).astype(np.uint8)
Image.fromarray(out).save(sys.argv[2])
