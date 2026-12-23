# Contributing

Thanks for helping make BabyCryLM more honest and useful.

## Before opening a PR

- Run `BabyCryLM → Validate Pipeline` in Unity and make sure it logs `VALIDATION_OK`.
- If you change the feature vector, update **both** `Assets/Scripts/Audio/BabyCryAnalyzer.cs` and `Tools/train_synthetic.py`, then retrain and commit the new model JSON.
- Do not add real baby audio to the repository. Do not claim clinical accuracy from synthetic benchmarks.
- Keep the app offline by default. Any network feature must be opt-in and documented in `docs/PRIVACY.md`.

## Good first issues

- Improve the synthetic data generator with better formants and room noise.
- Add an on-device evaluation harness for consented, de-identified recordings.
- Add localization infrastructure (the current UI is Chinese).
- Improve accessibility: larger text mode, screen-reader labels, haptics.