from PIL import Image, ImageDraw
from pathlib import Path
root=Path(__file__).resolve().parent
im=Image.new('RGBA',(256,256))
d=ImageDraw.Draw(im)
d.rounded_rectangle((4,4,252,252),56,'#70f6cb')
for x,y,i,j in [(48,50,1,1),(208,50,-1,1),(48,206,1,-1),(208,206,-1,-1)]:
    d.line([(x+42*i,y),(x,y),(x,y+42*j)],'#0a191a',16)
for n,h in enumerate([38,73,94,52,77]):
    x=82+n*23
    d.rounded_rectangle((x-7,128-h//2,x+7,128+h//2),6,'#0a191a')
im.save(root/'scan.ico',sizes=[(s,s) for s in [16,24,32,48,64,128,256]])
