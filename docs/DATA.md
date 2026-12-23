# Synthetic data

## Why synthetic data

There is no ethical, public, large-scale, by-infant-labeled dataset bundled with this repository. Recording and labeling infant cries is sensitive, and a naive split leaks the same infant across train and test. The first version therefore uses a transparent generator to test the engineering path.

## Generator profiles

| Class | Rough pattern |
|---|---|
| hunger | 4 rhythmic bursts, medium pitch, strong but not extreme energy |
| sleepy | 2 long low-pitch bursts, long gaps, lower energy |
| discomfort | irregular medium bursts, wobble, moderate noise |
| pain | 1–2 long, loud, high-pitch bursts with fast attack |
| cuddle | short soft coos with wide gaps |
| burp | very short low-frequency grunts with noise |
| overstimulated | many short high-pitch bursts, little silence |
| unclear | noise-dominant mixtures or weak random bursts |

Each clip also gets random gain, background noise, a low-frequency hum, and a one-pole low-pass filter to vary distance/brightness.

## Split

- 70% train
- 15% validation (early stopping + temperature calibration)
- 15% test (metrics only)
- Fixed RNG seed 63 for the published run.

## What would count as real evaluation

1. Recruit families with informed consent.
2. Record in natural settings, multiple sessions per infant.
3. Label with caregiver diary plus, where possible, pediatric confirmation.
4. Split **by infant**, not by clip.
5. Report per-class recall, calibration, abstention rate, and subgroup performance by age, sex, device, and language environment.
6. Pre-register the label taxonomy and exclusion rules.

Until then, treat every output as a prompt to check, not a conclusion.