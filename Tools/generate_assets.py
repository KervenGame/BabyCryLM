from PIL import Image, ImageDraw, ImageFilter, ImageFont
import math, pathlib

ROOT = pathlib.Path(__file__).resolve().parents[1]
S = 4
W0 = H0 = 1024
W, H = W0 * S, H0 * S

def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
top = (8, 17, 31)
bottom = (20, 48, 67)
img = Image.new('RGB', (W, H), top)
px = img.load()
for y in range(H):
    c = lerp(top, bottom, y / (H - 1))
    for x in range(W):
        # slight diagonal warmth
        t = (x / W) * 0.15
        px[x, y] = tuple(min(255, int(c[i] + (12 if i == 0 else 3) * t)) for i in range(3))

glow = Image.new('RGBA', (W, H), (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
for r in range(500 * S, 20 * S, -8):
    a = int(2.3 * (1 - r / (500 * S)))
    gd.ellipse((W/2-r, H/2-r-40*S, W/2+r, H/2+r-40*S), fill=(255, 181, 107, max(0, a)))
glow = glow.filter(ImageFilter.GaussianBlur(25 * S))
img = Image.alpha_composite(img.convert('RGBA'), glow)

d = ImageDraw.Draw(img, 'RGBA')
cx, cy = W/2, H/2 - 25*S
for rr, alpha, width in [(330*S, 45, 2*S), (285*S, 80, 2*S), (238*S, 200, 2*S)]:
    d.ellipse((cx-rr, cy-rr, cx+rr, cy+rr), outline=(255, 220, 180, alpha), width=width)

bars = [0.16, 0.30, 0.48, 0.72, 0.94, 0.72, 0.49, 0.31, 0.18]
n = len(bars)
gap = 36 * S
bar_w = 34 * S
total = (n - 1) * gap + bar_w
for i, v in enumerate(bars):
    x = cx - total/2 + i*gap
    h = v * 300 * S
    y0 = cy - h/2
    color = (255, 190, 120, 255) if i in (3,4,5) else (255, 238, 218, 235)
    d.rounded_rectangle((x, y0, x+bar_w, y0+h), radius=bar_w/2, fill=color)

# small heartbeat dot
r = 22*S
d.ellipse((cx+230*S-r, cy-265*S-r, cx+230*S+r, cy-265*S+r), fill=(123, 224, 195, 255))

img = img.convert('RGB').resize((W0, H0), Image.Resampling.LANCZOS)
img.save(ROOT / 'Assets/Resources/AppIcon.png', optimize=True)

# GitHub hero: 1600x900, no text baked in; safe for both themes.
HW, HH = 1600, 900
hero = Image.new('RGB', (HW, HH), top)
hp = hero.load()
for y in range(HH):
    c = lerp(top, bottom, y / (HH - 1))
    for x in range(HW):
        hp[x, y] = c
hglow = Image.new('RGBA', (HW, HH), (0,0,0,0))
hd = ImageDraw.Draw(hglow)
for r in range(620, 10, -4):
    hd.ellipse((260-r, 430-r, 260+r, 430+r), fill=(255,181,107,int(34*(1-r/620))))
for r in range(500, 10, -4):
    hd.ellipse((1430-r, 150-r, 1430+r, 150+r), fill=(123,224,195,int(26*(1-r/500))))
hglow = hglow.filter(ImageFilter.GaussianBlur(50))
hero = Image.alpha_composite(hero.convert('RGBA'), hglow)
icon = img.resize((420, 420), Image.Resampling.LANCZOS)
shadow = Image.new('RGBA', hero.size, (0,0,0,0))
sd = ImageDraw.Draw(shadow)
sd.rounded_rectangle((200, 260, 620, 680), radius=96, fill=(0,0,0,150))
shadow = shadow.filter(ImageFilter.GaussianBlur(38))
hero = Image.alpha_composite(hero, shadow)
hero.paste(icon, (200, 250))
font_path = ROOT / 'Assets/Resources/Fonts/BabyCryLMSans.otf'
if font_path.exists():
    title_font = ImageFont.truetype(str(font_path), 128)
    cn_font = ImageFont.truetype(str(font_path), 38)
    en_font = ImageFont.truetype(str(font_path), 26)
    small_font = ImageFont.truetype(str(font_path), 22)
    hd = ImageDraw.Draw(hero)
    hd.text((760, 295), 'BabyCryLM', font=title_font, fill=(247, 242, 234))
    hd.text((765, 455), '把哭声，翻译成一句人话。', font=cn_font, fill=(247, 181, 107))
    hd.text((765, 525), 'An offline-first baby cry translator for Android.', font=en_font, fill=(185, 198, 212))
    hd.rounded_rectangle((765, 600, 1335, 606), radius=3, fill=(123, 224, 195, 190))
    hd.text((765, 635), 'UNITY  ·  ANDROID  ·  ON-DEVICE  ·  OPEN SOURCE', font=small_font, fill=(127, 145, 165))
hero.convert('RGB').save(ROOT / 'docs/hero.png', optimize=True)
print('generated AppIcon.png and docs/hero.png')