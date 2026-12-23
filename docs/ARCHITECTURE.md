# Architecture

BabyCryLM is a single-scene Unity application. The visual layer is built at runtime with uGUI, so the repository has no fragile prefab graph: the scene contains one `BabyCryLMApp` object, and all screens are assembled by code.

## Signal path

```text
Microphone (44.1 kHz, 6 s)
  → resample to 16 kHz
  → active-region trim (20 ms RMS gate)
  → 18 acoustic features
  → BabyCryNet-Edge (18 → 32 → 8 MLP)
  → age prior + temperature calibration
  → uncertainty check
  → Chinese phrase + intensity + cues + safety tip
  → optional cloud wording pass (summary only)
  → local history
```

## Modules

| Path | Responsibility |
|---|---|
| `Assets/Scripts/Audio/BabyCryRecorder.cs` | Android runtime permission, microphone recording, level meter |
| `Assets/Scripts/Audio/BabyCryAnalyzer.cs` | resampling, active trim, FFT, pitch/autocorrelation, rhythm and spectral features |
| `Assets/Scripts/Model/BabyCryClassifier.cs` | JSON model load, standardization, MLP forward pass, softmax |
| `Assets/Scripts/Model/BabyCryPhrasebook.cs` | age prior, uncertainty, intensity, phrases, cues, safety tip |
| `Assets/Scripts/Core/BabyCryLMApp*.cs` | app state, UI construction, history, settings, animation |
| `Assets/Scripts/Cloud/RemoteNarrator.cs` | opt-in OpenAI-compatible wording pass; sends summary only |
| `Assets/Scripts/Data/HistoryStore.cs` | local JSON history in `Application.persistentDataPath` |
| `Assets/Scripts/Data/SettingsStore.cs` | local settings (age, cloud endpoint/model/key) |
| `Tools/train_synthetic.py` | synthetic generator, reference feature extractor, training, calibration, export |
| `Assets/Editor/BabyCryLMProjectBuilder.cs` | scene creation, Android player settings, APK build |
| `Assets/Editor/BabyCryLMValidation.cs` | headless end-to-end validation (`VALIDATION_OK`) |

## Feature contract

The order is frozen in `AcousticFeatures.Names` and `FEATURE_NAMES` in the training script:

```text
duration, rms, peak, zcr, centroid, centroid_std, rolloff, flatness, flux,
pitch, pitch_std, voiced_ratio, burst_rate, pause_ratio,
low_band, mid_band, high_band, harmonicity
```

`BabyCryAnalyzer` and the Python reference intentionally use the same frame sizes, thresholds, and normalizations. `BabyCryLMValidation` runs the C# path on a deterministic synthetic clip and expects `hunger` with confidence above 0.5, plus rejection of pure silence.

## Model runtime

The model is a JSON file with:

- `mean` / `scale` for feature standardization
- flat row-major weights for each dense layer
- `bias`, activation, and temperature

No ONNX runtime, Python, or JNI is needed on Android. The tiny forward pass runs on the Unity main thread after a short yield.

## UI state machine

| State | Behavior |
|---|---|
| `Idle` | orb invites a recording; demo available |
| `Listening` | 6-second auto-stop, live level bars, tap cancels |
| `Analyzing` | audio stays in memory; features and model run |
| `Result` | phrase, confidence, cues, tip, feedback; demo available again |

Navigation is a two-page layout: translation and local history. Settings is an overlay. Android back closes settings first, then returns from history to translation.

## Cloud boundary

The Google Play build compiles with `BABYCRYLM_PLAY_STORE`: the cloud settings UI is hidden and `CanUseCloud` is forced false. The notes below describe the open-source/self-built variant.


Cloud enhancement is optional and off by default. The request contains:

- the local intent label and confidence
- intensity
- numeric acoustic summary
- no audio file
- no history identifiers

The cloud pass can only rewrite the phrase and tip. It cannot change the local intent or confidence in this version.

## Privacy boundary

- Audio buffer: memory only, destroyed after analysis.
- History: text/metadata only, stored locally, maximum 60 records.
- Feedback: local only.
- No analytics SDK, no ads, no crash reporter.