#!/usr/bin/env python3
"""Train a tiny BabyCryNet classifier on synthetic cry-like audio.

This is an engineering smoke test, not a clinical model. It exists so the Unity
app has a real, reproducible on-device network and so its feature contract has a
reference implementation. Every training label below is synthetic.
"""
import argparse, json, math, pathlib
import numpy as np
from sklearn.neural_network import MLPClassifier

ROOT = pathlib.Path(__file__).resolve().parents[1]
SR = 16000
CLASSES = ["hunger", "sleepy", "discomfort", "pain", "cuddle", "burp", "overstimulated", "unclear"]
FEATURE_NAMES = [
    "duration", "rms", "peak", "zcr", "centroid", "centroid_std", "rolloff",
    "flatness", "flux", "pitch", "pitch_std", "voiced_ratio", "burst_rate",
    "pause_ratio", "low_band", "mid_band", "high_band", "harmonicity",
]


def rms_frames(x, frame=320, hop=160):
    if len(x) < frame:
        return np.array([math.sqrt(float(np.mean(x * x)))]) if len(x) else np.zeros(1)
    n = (len(x) - frame) // hop + 1
    return np.array([math.sqrt(float(np.mean(x[i*hop:i*hop+frame] ** 2))) for i in range(n)])


def find_active(x):
    env = rms_frames(x)
    threshold = max(0.008, float(env.max()) * 0.22)
    idx = np.where(env >= threshold)[0]
    if len(idx) == 0:
        return 0, 0
    pad = SR // 8
    start = max(0, int(idx[0]) * 160 - pad)
    end = min(len(x), (int(idx[-1]) + 1) * 160 + pad)
    return start, end


def pitch_track(x):
    frame, hop = 640, 320
    if len(x) < frame:
        return []
    vals, harms = [], []
    for off in range(0, len(x) - frame + 1, hop):
        y = x[off:off+frame] - np.mean(x[off:off+frame])
        energy = float(np.dot(y, y))
        if energy < frame * 8e-5:
            continue
        best, best_lag = 0.0, 0
        corrs = []
        for lag in range(16, 201):
            c = float(np.dot(y[:-lag], y[lag:]) / energy)
            corrs.append((lag, c))
            if c > best:
                best, best_lag = c, lag
        if best > 0.30 and best_lag:
            chosen = best_lag
            for lag, c in corrs:
                if lag > best_lag:
                    break
                if c > best * 0.92 and c > 0.30:
                    chosen = lag
                    break
            vals.append(SR / chosen)
            harms.append(best)
    return vals, harms


def extract(x):
    x = np.asarray(x, dtype=np.float64)
    if len(x) < 1200:
        return np.zeros(len(FEATURE_NAMES), dtype=np.float32)
    start, end = find_active(x)
    if end - start < 800:
        return np.zeros(len(FEATURE_NAMES), dtype=np.float32)
    end = min(end, start + SR * 8)
    x = x[start:end].copy()
    duration = len(x) / SR
    x -= np.mean(x)
    rms = float(np.sqrt(np.mean(x * x)))
    peak = float(np.max(np.abs(x)))
    prev = np.signbit(x[:-1])
    nxt = np.signbit(x[1:])
    zcr = float(np.count_nonzero(prev != nxt)) / (2.0 * duration) if duration > 0 else 0.0

    frame, hop = 1024, 512
    win = 0.5 - 0.5 * np.cos(2 * np.pi * np.arange(frame) / (frame - 1))
    cents, rolls, flats = [], [], []
    low = mid = high = total = 0.0
    flux = 0.0
    prev_mag = None
    for off in range(0, len(x) - frame + 1, hop):
        y = x[off:off+frame] * win
        mag = np.abs(np.fft.rfft(y))[1:]
        hz = np.arange(1, len(mag) + 1) * SR / frame
        s = float(mag.sum())
        if s > 1e-9:
            cents.append(float((mag * hz).sum() / s))
            target = s * 0.85
            index = int(np.searchsorted(np.cumsum(mag), target))
            index = min(index, len(mag) - 1)
            rolls.append(float(hz[index]))
            arith = s / len(mag)
            geo = float(np.exp(np.mean(np.log(mag + 1e-8))))
            flats.append(min(1.0, max(0.0, geo / arith)))
        p = mag * mag
        low += float(p[(hz >= 100) & (hz < 600)].sum())
        mid += float(p[(hz >= 600) & (hz < 2000)].sum())
        high += float(p[(hz >= 2000) & (hz < 6000)].sum())
        total += float(p[(hz >= 100) & (hz < 6000)].sum())
        if prev_mag is not None:
            flux += float(np.sqrt(np.mean((mag - prev_mag) ** 2)))
        prev_mag = mag
    nframes = max(1, len(cents))
    pitch, harms = pitch_track(x)
    env = rms_frames(x)
    threshold = max(0.009, float(env.max()) * 0.28)
    above = env >= threshold
    bursts = int(np.count_nonzero(above & np.r_[True, ~above[:-1]]))
    pause = float(np.mean(~above)) if len(above) else 0.0
    total_band = max(1e-9, total)
    vals = [
        duration, rms, peak, zcr,
        float(np.mean(cents)) if cents else 0.0,
        float(np.std(cents)) if cents else 0.0,
        float(np.mean(rolls)) if rolls else 0.0,
        float(np.mean(flats)) if flats else 0.0,
        flux / max(1, nframes - 1),
        float(np.mean(pitch)) if pitch else 0.0,
        float(np.std(pitch)) if pitch else 0.0,
        len(pitch) / max(1, (len(x) - 640) // 320 + 1),
        bursts / max(0.1, duration),
        pause,
        low / total_band, mid / total_band, high / total_band,
        float(np.mean(harms)) if harms else 0.0,
    ]
    return np.array(vals, dtype=np.float32)


def synth(intent, rng):
    duration = float(rng.uniform(2.4, 3.4))
    n = int(duration * SR)
    t_all = np.arange(n) / SR
    y = np.zeros(n)
    profiles = {
        "hunger":       (4, 0.38, 0.68, 0.16, 0.34, 390, 520, 60, 0.58, 0.90, 0.045),
        "sleepy":       (2, 0.70, 1.15, 0.35, 0.75, 270, 355, 20, 0.26, 0.48, 0.055),
        "discomfort":   (4, 0.30, 0.60, 0.10, 0.28, 340, 520, 90, 0.38, 0.68, 0.060),
        "pain":         (2, 1.00, 1.65, 0.18, 0.50, 640, 900, 110, 0.72, 1.00, 0.080),
        "cuddle":       (4, 0.22, 0.42, 0.28, 0.55, 395, 510, 45, 0.28, 0.55, 0.050),
        "burp":         (3, 0.115, 0.26, 0.16, 0.45, 110, 195, 18, 0.48, 0.82, 0.110),
        "overstimulated": (7, 0.16, 0.38, 0.07, 0.20, 560, 830, 100, 0.55, 0.94, 0.080),
        "unclear":      (2, 0.2, 0.8, 0.1, 0.5, 200, 700, 180, 0.15, 0.45, 0.260),
    }
    k, dlo, dhi, glo, ghi, flo, fhi, rise, alo, ahi, noise = profiles[intent]
    if intent == "unclear" and rng.random() < 0.45:
        k = int(rng.integers(0, 3))
    pos = float(rng.uniform(0.08, 0.35))
    for b in range(k):
        dur = float(rng.uniform(dlo, dhi))
        if pos >= duration - 0.1:
            break
        length = min(int(dur * SR), n - int(pos * SR))
        if length <= 20:
            break
        tt = np.arange(length) / SR
        u = np.linspace(0, 1, length)
        attack = np.clip(u / 0.07, 0, 1)
        release = np.clip((1 - u) / 0.20, 0, 1)
        env = np.sin(np.pi * np.power(u, 0.72)) ** 1.0 * attack * release
        boost = 1.0 + float(rng.uniform(-0.1, 0.1)) * np.sin(2 * np.pi * rng.uniform(3, 7) * tt)
        env *= np.clip(boost, 0.6, 1.2)
        f0 = float(rng.uniform(flo, fhi)) * (1.0 + (rise / 1000.0) * u)
        f0 *= 1.0 + 0.035 * np.sin(2 * np.pi * float(rng.uniform(4, 7)) * tt + rng.uniform(0, 6.28))
        f0 *= 1.0 + 0.015 * rng.normal(size=length).cumsum() / max(1, length)
        phase = 2 * np.pi * np.cumsum(f0) / SR
        sig = np.sin(phase)
        sig += 0.46 * np.sin(2 * phase + rng.uniform(0, 1.5))
        sig += 0.22 * np.sin(3 * phase + rng.uniform(0, 2.5))
        sig += 0.10 * np.sin(5 * phase + rng.uniform(0, 3.5))
        sig /= 1.55
        sig += rng.normal(0, noise, length)
        amp = float(rng.uniform(alo, ahi))
        if intent == "pain":
            env *= (1.0 + 0.25 * np.exp(-u * 5))
        s = int(pos * SR)
        y[s:s+length] += sig * env * amp
        pos += dur + float(rng.uniform(glo, ghi))
    y += rng.normal(0, 0.004, n)
    y += 0.005 * np.sin(2 * np.pi * rng.uniform(40, 80) * t_all)
    if intent == "unclear":
        y += rng.normal(0, rng.uniform(0.02, 0.07), n) * (0.4 + 0.6 * np.abs(np.sin(2 * np.pi * 0.7 * t_all)))
    # simple one-pole low-pass changes distance/brightness
    a = float(rng.uniform(0.55, 0.92))
    out = np.empty_like(y)
    prev = 0.0
    for i in range(len(y)):
        prev = a * prev + (1 - a) * y[i]
        out[i] = prev
    y = out
    m = float(np.max(np.abs(y)))
    if m > 1e-8:
        y *= rng.uniform(0.5, 0.95) / m
    return y.astype(np.float32)


def demo_signal():
    rng = np.random.default_rng(20260323)
    n = SR * 3
    y = np.zeros(n)
    for start, length in [(0.25,0.48),(0.95,0.50),(1.67,0.47),(2.38,0.43)]:
        s0 = int(start * SR)
        ln = int(length * SR)
        phase = 0.0
        for i in range(min(ln, n-s0)):
            t = i / SR
            u = i / ln
            env = math.sin(math.pi * (u ** 0.72))
            env *= 0.88 + 0.12 * math.sin(2 * math.pi * 4.2 * t)
            f0 = 420 + 78 * u + 18 * math.sin(2 * math.pi * 5.5 * t)
            phase += 2 * math.pi * f0 / SR
            sig = math.sin(phase) + 0.46*math.sin(2*phase+0.4) + 0.23*math.sin(3*phase+1.1) + 0.10*math.sin(5*phase)
            y[s0+i] += (sig * 0.62 + rng.normal(0, 0.012)) * env
    low = 0.0
    out = np.empty_like(y)
    for i in range(n):
        low = 0.78 * low + 0.22 * y[i]
        out[i] = low + 0.006 * math.sin(2 * math.pi * 50 * i / SR) + rng.normal(0, 0.0018)
    peak = np.max(np.abs(out))
    return np.clip(out * (0.76 / max(peak, 1e-6)), -0.95, 0.95).astype(np.float32)


def softmax(z):
    z = z - z.max(axis=1, keepdims=True)
    e = np.exp(z)
    return e / e.sum(axis=1, keepdims=True)


def ece(probs, y, bins=12):
    conf = probs.max(axis=1)
    pred = probs.argmax(axis=1)
    acc = (pred == y).astype(float)
    total = 0.0
    for lo in np.linspace(0, 1, bins, endpoint=False):
        m = (conf >= lo) & (conf < lo + 1 / bins)
        if m.any():
            total += m.mean() * abs(acc[m].mean() - conf[m].mean())
    return float(total)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--per-class", type=int, default=420)
    ap.add_argument("--seed", type=int, default=63)
    args = ap.parse_args()
    rng = np.random.default_rng(args.seed)
    X, y = [], []
    for ci, name in enumerate(CLASSES):
        for _ in range(args.per_class):
            X.append(extract(synth(name, rng)))
            y.append(ci)
    X = np.asarray(X, dtype=np.float64)
    y = np.asarray(y, dtype=np.int64)
    rng.shuffle(np.arange(1))  # keep global RNG determinism note
    order = rng.permutation(len(X))
    X, y = X[order], y[order]
    n_train = int(0.70 * len(X)); n_val = int(0.15 * len(X))
    Xtr, ytr = X[:n_train], y[:n_train]
    Xva, yva = X[n_train:n_train+n_val], y[n_train:n_train+n_val]
    Xte, yte = X[n_train+n_val:], y[n_train+n_val:]

    mean = Xtr.mean(axis=0)
    scale = Xtr.std(axis=0)
    scale[scale < 1e-6] = 1.0
    Xtr_s = (Xtr - mean) / scale
    Xva_s = (Xva - mean) / scale
    Xte_s = (Xte - mean) / scale

    clf = MLPClassifier(
        hidden_layer_sizes=(32,), activation="relu", solver="adam", alpha=3e-4,
        batch_size=64, learning_rate_init=0.002, max_iter=700,
        early_stopping=True, validation_fraction=0.16, n_iter_no_change=40,
        random_state=args.seed,
    )
    clf.fit(Xtr_s, ytr)

    p_val = clf.predict_proba(Xva_s)
    best_t, best_e = 1.0, 99.0
    logits_val = np.log(np.clip(p_val, 1e-9, 1.0))
    for t in np.arange(0.45, 2.51, 0.05):
        e = ece(softmax(logits_val / t), yva)
        if e < best_e:
            best_e, best_t = e, float(t)

    p_te = clf.predict_proba(Xte_s)
    pred = p_te.argmax(axis=1)
    acc = float(np.mean(pred == yte))
    f1s = []
    for c in range(len(CLASSES)):
        tp = int(np.sum((pred == c) & (yte == c)))
        fp = int(np.sum((pred == c) & (yte != c)))
        fn = int(np.sum((pred != c) & (yte == c)))
        prec = tp / max(1, tp + fp)
        rec = tp / max(1, tp + fn)
        f1s.append(2 * prec * rec / max(1e-9, prec + rec))
    metrics = {
        "accuracy": acc, "macro_f1": float(np.mean(f1s)),
        "ece_test_before": ece(p_te, yte), "ece_test_after": ece(softmax(np.log(np.clip(p_te, 1e-9, 1)) / best_t), yte),
        "temperature": best_t, "n_train": int(len(Xtr)), "n_val": int(len(Xva)), "n_test": int(len(Xte)),
        "iterations": int(clf.n_iter_), "classes": CLASSES,
        "confusion": [[int(np.sum((yte == r) & (pred == c))) for c in range(len(CLASSES))] for r in range(len(CLASSES))],
    }

    layers = []
    for i, (w, b) in enumerate(zip(clf.coefs_, clf.intercepts_)):
        layers.append({
            "inSize": int(w.shape[0]), "outSize": int(w.shape[1]),
            "activation": "relu" if i < len(clf.coefs_) - 1 else "linear",
            "weights": [round(float(v), 7) for v in w.reshape(-1)],
            "bias": [round(float(v), 7) for v in b],
        })
    model = {
        "version": 1,
        "createdAt": "2026-12-23",
        "classes": CLASSES,
        "featureNames": FEATURE_NAMES,
        "mean": [round(float(v), 6) for v in mean],
        "scale": [round(float(v), 6) for v in scale],
        "temperature": round(best_t, 3),
        "layers": layers,
        "trainingNote": "Synthetic-only engineering check. Not clinically validated and not medical advice.",
    }
    out = ROOT / "Assets/Resources/Models/babycrylm_model.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(model, ensure_ascii=False, indent=2), encoding="utf-8")
    (ROOT / "Tools/model_metrics.json").write_text(json.dumps(metrics, ensure_ascii=False, indent=2), encoding="utf-8")
    demo = extract(demo_signal()).reshape(1, -1)
    demo_p = clf.predict_proba((demo - mean) / scale)[0]
    print(json.dumps(metrics, indent=2))
    print("demo:", CLASSES[int(demo_p.argmax())], "p=%.3f" % float(demo_p.max()))
    print("wrote", out)


if __name__ == "__main__":
    main()