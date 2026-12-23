# Build

## Requirements

- Unity **2022.3.33f1**
- Android Build Support with:
  - Android SDK
  - Android NDK
  - OpenJDK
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
  -executeMethod CryLM.Editor.CryLmValidation.Validate -quit `
  -logFile Logs/validate.log
```

Look for `VALIDATION_OK`. It checks the synthetic demo, the C# classifier, and silence rejection.

## Build APK

```powershell
Unity.exe -batchmode -nographics -projectPath . `
  -executeMethod CryLM.Editor.CryLmProjectBuilder.BuildAndroid `
  -logFile Logs/build-android.log
```

Output: `Builds/Android/CryLM-1.0.0.apk`.

The builder sets:

- package: `com.kervengame.crylm`
- portrait orientation
- min SDK 23
- ARM64 + x86_64
- IL2CPP release
- Internet permission for the optional cloud feature

The x86_64 slice exists so the APK can run in an emulator. For a store release, you can remove x86_64 and use a proper release keystore.

## Release signing

The repository build uses Unity’s debug signing so it can be installed directly. Do not publish a store build with debug signing. Create a keystore outside the repository, configure `PlayerSettings.Android.useCustomKeystore`, and never commit the keystore or passwords.

## Release checklist

- [ ] `VALIDATION_OK`
- [ ] APK installs on a physical Android device
- [ ] Microphone permission prompt works
- [ ] Demo result is `hunger`
- [ ] Airplane mode still produces a result
- [ ] Cloud disabled by default
- [ ] APK contains no personal API key
- [ ] README and privacy docs match the build