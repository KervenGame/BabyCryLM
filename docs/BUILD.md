# Build

## Requirements

- Unity **6000.5.6f1**
- Android Build Support with:
  - Android SDK platform 36 and build-tools 36
  - Android NDK
  - OpenJDK 17
- Windows, macOS, or Linux with the Unity editor installed.

The project uses uGUI and runs with the built-in render pipeline. It does not require URP, HDRP, TextMeshPro, or any external asset.

## Open and run

1. Open this folder in Unity Hub.
2. Open `Assets/Scenes/Main.unity`.
3. Press Play.
4. Click **“没有哭声？试试示例”** to exercise the full pipeline without a microphone.

In the editor, microphone permission is granted by the OS; on Android it is requested at runtime.

## Headless validation

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod BabyCryLM.Editor.BabyCryLMValidation.Validate -quit `
  -logFile Logs/validate.log
```

Look for `VALIDATION_OK`. It checks the synthetic demo, the C# classifier, and silence rejection.

## Build Google Play AAB

Create the local upload keystore once (see `docs/RELEASE_SIGNING.md`), then:

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod BabyCryLM.Editor.BabyCryLMProjectBuilder.BuildPlayBundle `
  -logFile Logs/build-play-aab.log -quit
```

Output: `dist/BabyCryLM-1.0.1.aab`.

The Play builder sets:

- package: `com.kervengame.babycrylm`
- target SDK 36
- min SDK 26
- ARM64 only
- IL2CPP release
- `BABYCRYLM_PLAY_STORE` define: cloud UI hidden, no network
- upload-key signing from `.signing/keystore.properties`

## Build a signed release APK (side-loading / QA)

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod BabyCryLM.Editor.BabyCryLMProjectBuilder.BuildSignedReleaseApk `
  -logFile Logs/build-release-apk.log -quit
```

Output: `dist/BabyCryLM-1.0.1-release.apk`.

The x86_64 slice exists so the APK can run in an emulator. For a store release, you can remove x86_64 and use a proper release keystore.

## Release signing

The repository build uses Unity’s debug signing so it can be installed directly. Do not publish a store build with debug signing. Create a keystore outside the repository, configure `PlayerSettings.Android.useCustomKeystore`, and never commit the keystore or passwords.

## Release checklist

- [ ] `VALIDATION_OK`
- [ ] APK installs on a physical Android device
- [ ] Microphone permission prompt works
- [ ] Demo result is `hunger`
- [ ] Airplane mode still produces a result
- [ ] Play AAB has no cloud UI and no INTERNET permission
- [ ] AAB/APK contain no personal API key
- [ ] targetSdk is 36
- [ ] AAB is signed by the upload key
- [ ] README and privacy docs match the build