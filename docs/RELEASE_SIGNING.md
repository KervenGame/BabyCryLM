# Release signing

## What was created

The Android upload key is stored **outside Git**:

- `.signing/crylm-upload.keystore`
- `.signing/keystore.properties`

The `.signing/` directory is ignored by Git. Do not commit it, email it, paste it into an issue, or upload it to Google Play. Google Play App Signing keeps the real app-signing key; this local key is the **upload key** used to authenticate AAB uploads.

## Upload key certificate

- Alias: `crylm-upload`
- Certificate: `docs/play/upload-cert.pem`
- SHA-256: `2A:08:5F:40:C2:34:1E:B6:84:84:C0:DD:4C:F0:47:08:1D:44:5E:43:C9:14:A1:5F:24:8A:0E:37:49:15:8E:E3`

## Back up

Back up **both** files to two offline locations:

1. A password manager attachment or encrypted archive.
2. A separate encrypted drive.

If the upload key is lost, the Play Console account owner can request an upload key reset after identity verification. Losing the **app signing key** is much worse, which is why this project uses Google Play App Signing instead of uploading the signing key.

## Build the signed AAB

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod CryLM.Editor.CryLmProjectBuilder.BuildPlayBundle `
  -logFile Logs/build-play-aab.log -quit
```

Output:

```text
dist/CryLM-1.0.0.aab
```

The builder reads the passwords from `.signing/keystore.properties` and never logs them. The Google Play build also sets:

- targetSdk 36
- minSdk 26
- ARM64 only
- `CRYLM_PLAY_STORE` define, which hides the optional cloud UI
- release upload-key signing

## Verify

```powershell
jarsigner -verify -verbose -certs dist/CryLM-1.0.0.aab
bundletool validate --bundle=dist/CryLM-1.0.0.aab
```

Check the certificate SHA-256 matches the upload-key fingerprint above. The AAB is signed with APK Signature Scheme v1/JAR signing inside the bundle; `jarsigner` is the relevant verifier.

## Never do this

- Never commit `.signing/` or `keystore.properties`.
- Never put the keystore password in a Unity `PlayerSettings.asset` that is tracked.
- Never upload this upload key as the Google Play signing key when Play App Signing is available.
- Never reuse this key for unrelated apps.
## Current Play artifact

- File: `dist/CryLM-1.0.0.aab`
- Size: 28,806,685 bytes
- SHA-256: `75FE4C7C45D6C296761E27E8E7D375B786D2EC53BBB2EAC4A73CAD75FF438FCA`
- package: `com.kervengame.crylm`
- versionCode: `1`
- targetSdk: `36`
- minSdk: `26`
- ABI: `arm64-v8a`
- permissions: `RECORD_AUDIO`, `MODIFY_AUDIO_SETTINGS`
- no `INTERNET`, no `BLUETOOTH`