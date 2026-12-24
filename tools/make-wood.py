"""Draws the wood textures in src/FutharkTrainer/wwwroot/img from noise (needs numpy and Pillow).

hull.webp  tarred clinker planking with iron rivets, the page background
calm.webp  the same planks without rivets, behind the text column
ash.webp   fresh-split pale wood, the boards the runes are cut into
oak.webp   mid-brown oak, the ship and the wooden buttons
All three tile without seams, because the noise is filtered with a (periodic) FFT.
Run:  python tools/make-wood.py
"""
from pathlib import Path
import numpy as np
from PIL import Image

OUT = Path(__file__).resolve().parent.parent / "src/FutharkTrainer/wwwroot/img"
rng = np.random.default_rng(793)  # the raid on Lindisfarne


def noise(h, w, sy, sx):
    """Periodic noise with feature sizes of about sy by sx pixels, scaled to unit deviation."""
    f = np.fft.fft2(rng.standard_normal((h, w)))
    fy, fx = np.fft.fftfreq(h)[:, None], np.fft.fftfreq(w)[None, :]
    n = np.fft.ifft2(f * np.exp(-((fy * sy) ** 2 + (fx * sx) ** 2) * 6)).real
    return (n - n.mean()) / n.std()


def grain(h, w, rings, wander):
    """0..1 darkness of the grain: wandering year rings plus fine fibres and pores."""
    y = np.arange(h)[:, None] / h
    phase = rings * y + wander * noise(h, w, 90, 700) + wander * .25 * noise(h, w, 30, 260)
    ring = (phase % 1.0) ** 2.2                       # slow earlywood, then a sharp dark latewood line
    ring = ring * (.75 + .25 * noise(h, w, 60, 400))
    fibre = noise(h, w, 2.2, 120)
    pores = np.clip(noise(h, w, 1.6, 26) - 1.5, 0, 2)
    return np.clip(.42 * ring + .10 * fibre + .22 * pores + .10 * noise(h, w, 120, 500) + .2, 0, 1)


def colour(g, light, dark):
    light, dark = np.array(light, float), np.array(dark, float)
    return light + (dark - light) * g[..., None]


def save(name, rgb, quality=82):
    OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.clip(rgb, 0, 255).astype("uint8")).save(OUT / name, quality=quality, method=6)
    print(name, (OUT / name).stat().st_size // 1024, "kB")


save("ash.webp", colour(grain(640, 1024, 13, 1.1), (226, 190, 138), (176, 128, 76)))
save("oak.webp", colour(grain(512, 1024, 15, 1.2), (156, 104, 58), (82, 47, 23)))

# The hull: four overlapping strakes, each its own plank, riveted along the lap.
H, W, N = 640, 1280, 4
p = H // N
img, calm = np.zeros((H, W, 3)), np.zeros((H, W, 3))
for i in range(N):
    g = grain(p, W, 4, .9)
    plank = colour(g, (66, 45, 30), (30, 19, 12)) * (0.92 + .16 * rng.random())
    y = np.arange(p)[:, None]
    shade = 1.10 - .22 * (y / p)                         # the strake leans outwards
    shade = shade - .62 * np.exp(-y / 7.0)               # shadow of the strake above
    shade = shade + .35 * np.exp(-((y - (p - 4)) / 2.2) ** 2)  # worn lower edge catches light
    plank *= shade[..., None]
    calm[i * p:(i + 1) * p] = plank
    yy, xx = np.mgrid[0:p, 0:W]
    for x0 in range(80 + (i % 2) * 80, W, 160):
        d = np.hypot(xx - x0, (yy - (p - 20)) * 1.05)
        sh = np.exp(-(np.hypot(xx - x0 - 1.5, yy - (p - 17)) / 7.0) ** 4)
        plank *= (1 - .55 * sh)[..., None]
        m = np.clip(5.6 - d, 0, 1)[..., None]
        lit = 62 + 34 * np.clip(-(xx - x0) - (yy - (p - 20)), -5, 5) / 5
        plank = plank * (1 - m) + np.stack([lit * 1.04, lit * .93, lit * .84], -1) * m
    img[i * p:(i + 1) * p] = plank
save("hull.webp", img, 80)
save("calm.webp", calm, 80)
