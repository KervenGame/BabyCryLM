from PIL import Image, ImageDraw, ImageFont
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
icon = Image.open(ROOT / 'Assets/Resources/AppIcon.png').convert('RGB')
icon.resize((512, 512), Image.Resampling.LANCZOS).save(ROOT / 'docs/play/icon-512.png', optimize=True)

W, H = 1024, 500
img = Image.new('RGB', (W, H), (9, 17, 31))
px = img.load()
for y in range(H):
    t = y / (H - 1)
    c = (int(9 + (20 - 9) * t), int(17 + (48 - 17) * t), int(31 + (67 - 31) * t))
    for x in range(W):
        px[x, y] = c
d = ImageDraw.Draw(img, 'RGBA')
for r in range(360, 0, -8):
    a = int(26 * (1 - r / 360))
    d.ellipse((100 - r, 250 - r, 100 + r, 250 + r), fill=(255, 181, 107, a))
for r in range(260, 0, -8):
    a = int(20 * (1 - r / 260))
    d.ellipse((925 - r, 90 - r, 925 + r, 90 + r), fill=(123, 224, 195, a))
icon2 = icon.resize((300, 300), Image.Resampling.LANCZOS)
img.paste(icon2, (55, 100))
font_path = ROOT / 'Assets/Resources/Fonts/BabyCryLMSans.otf'
f_title = ImageFont.truetype(str(font_path), 104)
f_cn = ImageFont.truetype(str(font_path), 35)
f_en = ImageFont.truetype(str(font_path), 22)
d = ImageDraw.Draw(img)
d.text((405, 120), 'BabyCryLM', font=f_title, fill=(247, 242, 234))
d.text((410, 245), '把哭声，翻译成一句人话。', font=f_cn, fill=(255, 181, 107))
d.text((410, 300), 'Offline-first · Android · Open source', font=f_en, fill=(185, 198, 212))
d.rounded_rectangle((410, 350, 850, 356), radius=3, fill=(123, 224, 195, 210))
d.text((410, 375), 'No audio upload by default', font=f_en, fill=(127, 145, 165))
img.save(ROOT / 'docs/play/feature-1024x500.png', optimize=True)
print('play assets generated')