# Changelog

## 1.0.1 — 2026-12-23

- Fix: the listen orb never received taps because its Image had raycastTarget disabled.
- Recording now starts on pointer-down and stops on release, so touch input reacts immediately.
- Add a configurable recording mode: tap for a fixed duration (3/5/6/8/10 s) or press and hold, releasing to analyse.
- Show microphone startup/permission status and a clear hint when a hold is too short.
- Bump versionName to 1.0.1 and versionCode to 2; the Android builder now keeps the version in one place.

## 1.0.0 — 2026-12-23

- Google Play build: Unity 6000.5.6f1, targetSdk 36, minSdk 26, ARM64 AAB, upload-key signing, Play App Signing checklist.
- Play build is fully offline: cloud UI hidden, INTERNET/BLUETOOTH permissions removed.
- Added Play listing copy, icon/feature graphic, privacy policy site, Data safety answers, and release-signing documentation.

- First public prototype.
- Offline 6-second recording and 18-feature acoustic analysis.
- Tiny BabyCryNet-Edge MLP with 8 care-need classes and calibrated confidence.
- Chinese phrasebook with intensity, cues, uncertainty, and safety guidance.
- Local history and “like / not quite” feedback.
- Optional OpenAI-compatible cloud wording enhancement (off by default; audio is never uploaded).
- Unity Android build pipeline, synthetic training pipeline, and offline validation command.