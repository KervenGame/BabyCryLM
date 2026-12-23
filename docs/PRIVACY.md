# Privacy

## Default mode: offline

- Microphone audio is held in memory for analysis.
- The audio buffer is discarded after feature extraction.
- No audio is written to disk.
- No analytics, ads, or third-party SDK is included.
- History stores text, timestamp, confidence, intensity, and feedback only.

## Permissions

- `RECORD_AUDIO`: required to hear the cry.
- `INTERNET`: declared for the optional cloud wording feature and Android build defaults. The app does not make a network request unless you enable cloud enhancement and enter an endpoint and key.

## Optional cloud enhancement

When enabled, the app sends a JSON summary to the endpoint you configure:

- local intent and confidence
- intensity
- numeric acoustic features
- phrase/tip rewrite request

It does **not** send the recording, the raw waveform, or history entries.

The API key is stored in local `PlayerPrefs` for this prototype. That is suitable for personal testing only. For production, use your own backend and a short-lived token.

## Retention and deletion

- History is capped at 60 entries.
- “清空记录” deletes the local history file.
- Uninstalling the app removes its private storage.
- Cloud provider retention is controlled by the endpoint you choose.

## Children’s privacy

Do not add telemetry or cloud audio collection without a clear legal basis, consent flow, and a privacy policy appropriate for your jurisdiction. The default build is designed to minimize child data collection.