# Release signing

## What was created

The Android upload key is stored **outside Git**:

- `.signing/babycrylm-upload.keystore`
- `.signing/keystore.properties`

The `.signing/` directory is ignored by Git. Do not commit it, email it, paste it into an issue, or upload it to Google Play. Google Play App Signing keeps the real app-signing key; this local key is the **upload key** used to authenticate AAB uploads.

## Upload key certificate

- Alias: `babycrylm-upload`
- Certificate: `docs/play/babycrylm-upload-cert.pem`
- SHA-256: `ED:CD:F2:2C:84:40:5E:16:76:22:E4:B3:01:F9:57:25:4E:ED:AD:B7:26:C6:B9:BE:11:73:A4:2F:8F:9F:69:AC`

## Back up

Back up **both** files to two offline locations:

1. A password manager attachment or encrypted archive.
2. A separate encrypted drive.

If the upload key is lost, the Play Console account owner can request an upload key reset after identity verification. Losing the **app signing key** is much worse, which is why this project uses Google Play App Signing instead of uploading the signing key.

## Build the signed AAB

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod BabyCryLM.Editor.BabyCryLMProjectBuilder.BuildPlayBundle `
  -logFile Logs/build-play-aab.log -quit
```

Output:

```text
dist/BabyCryLM-1.0.1.aab
```

The builder reads the passwords from `.signing/keystore.properties` and never logs them. The Google Play build also sets:

- targetSdk 36
- minSdk 26
- ARM64 only
- `BABYCRYLM_PLAY_STORE` define, which hides the optional cloud UI
- release upload-key signing

## Verify

```powershell
jarsigner -verify -verbose -certs dist/BabyCryLM-1.0.1.aab
bundletool validate --bundle=dist/BabyCryLM-1.0.1.aab
```

Check the certificate SHA-256 matches the upload-key fingerprint above. The AAB is signed with APK Signature Scheme v1/JAR signing inside the bundle; `jarsigner` is the relevant verifier.

## Never do this

- Never commit `.signing/` or `keystore.properties`.
- Never put the keystore password in a Unity `PlayerSettings.asset` that is tracked.
- Never upload this upload key as the Google Play signing key when Play App Signing is available.
- Never reuse this key for unrelated apps.
## Current Play artifact

- File: `dist/BabyCryLM-1.0.1.aab`
- Size: 28,813,771 bytes
- SHA-256: `74A20B9D5460EF178ADB33C7EEE5205172A8A40FD4640B1168F6B9FDF82B42E0`
- package: `com.kervengame.babycrylm`
- versionCode: `2`
- targetSdk: `36`
- minSdk: `26`
- ABI: `arm64-v8a`
- permissions: `RECORD_AUDIO`, `MODIFY_AUDIO_SETTINGS`
- no `INTERNET`, no `BLUETOOTH`