"""Optional: run after build.cmd test to refresh the README illustrations (Pillow)."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

out = Path(__file__).resolve().parent
build = out.parent / 'bin'
for lang in ['english', 'russian']:
    Image.open(build / (lang + '.png')).convert('RGB').save(out / (lang + '.png'), optimize=True)

base = Image.new('RGB', (1200, 460), '#101216')
draw = ImageDraw.Draw(base)
for x in range(15, 1200, 22):
    for y in range(12, 460, 22):
        draw.point((x,y), '#434955')
mint = '#70f6cb'
def text(x,y,value,font,size,color):
    draw.text((x,y), value, fill=color, font=ImageFont.truetype(font+'.ttf',size), anchor='lt')
icon = Image.open(out.parent/'scan.ico').resize((46,46),Image.Resampling.LANCZOS)
base.paste(icon,(68,84),icon)
text(132,98,'ASCII STUDIO    /    WINDOWS  10 + 11','consolab',19,mint)
text(61,161,'GlyphScan','segoeuib',98,'#f5f8fc')
text(71,295,'IMAGE   >   COLOR ASCII   >   TXT  /  PNG  /  HTML','consola',20,'#c3ccd6')
draw.rounded_rectangle((70,355,571,359),2,'#303842')
art=Image.open(build/'test.png').convert('RGB').resize((462,460),Image.Resampling.LANCZOS)
draw.rectangle((680,0,1141,459),fill='#07070c')
full=base.copy();full.paste(art,(680,0))
palette=full.quantize(colors=256)
frames=[]
for n in range(1,61):
    frame=base.copy()
    frame.paste(art.crop((0,0,462,round(460*n/60))),(680,0))
    ImageDraw.Draw(frame).rounded_rectangle((70,355,70+round(501*n/60),359),2,mint)
    frames.append(frame.quantize(palette=palette,dither=Image.Dither.NONE))
frames[0].save(out/'reveal.gif',save_all=True,append_images=frames[1:],loop=0,duration=[50]*59+[2350],disposal=1,optimize=True)
