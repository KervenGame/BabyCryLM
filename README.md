<div align="center">

<img src="docs/hero.png" alt="BabyCryLM — baby cry translator" width="100%">

# BabyCryLM

**把婴儿哭声，翻译成一句人类能懂的话。**<br>
一个完全离线可用的 Unity Android 应用：录 6 秒哭声，提取声学特征，猜一个照护需求，再用一句温柔的中文说出来。

[![Unity](https://img.shields.io/badge/Unity-6000.5.6f1-111827?style=flat-square&logo=unity)](https://unity.com/)
[![Android](https://img.shields.io/badge/Android-API%2026%2B-3DDC84?style=flat-square&logo=android)](https://developer.android.com/)
[![License](https://img.shields.io/badge/license-MIT-F7F2EA?style=flat-square)](LICENSE)
[![Offline first](https://img.shields.io/badge/audio-never%20uploaded-7BE0C3?style=flat-square)](#隐私)

[下载 APK](https://github.com/KervenGame/BabyCryLM/releases/latest) ·
[Google Play 上架清单](docs/PLAY_STORE.md) ·
[签名](docs/RELEASE_SIGNING.md) ·
[架构](docs/ARCHITECTURE.md) ·
[模型卡](docs/MODEL_CARD.md) ·
[构建](docs/BUILD.md) ·
[隐私](docs/PRIVACY.md)

</div>

> [!IMPORTANT]
> **BabyCryLM 不是医疗设备，也不是“婴儿语翻译器”。**
> 婴儿哭声没有固定的单词表。BabyCryLM 只根据节奏、音高、能量和频谱，给出一个**可能性**和可执行的照护提示；不确定时它会直接说“说不准”。持续尖锐哭闹、发热、呼吸困难或你直觉不对时，请及时联系医生。

---

## 它是什么

参考 [BarkLM](https://github.com/GudevPatrik/BarkLM) 的结构——“本地先跑、云端可选、没把握就说不知道”——我把它改写成了婴儿哭声场景，并用 Unity 做成可安装的 Android 应用。

- **完全离线**：录音只在内存里分析，分析后立即丢弃；默认没有任何网络请求。
- **可配置录音**：默认点按录 6 秒自动结束，可在设置中选 3/5/6/8/10 秒，或改成「按住录音、松手结束」。
- **8 类照护需求**：可能饿了、困了、身体不舒服、可能疼痛、想抱抱、需要拍嗝、过度刺激、暂时说不准。
- **会把不确定说出来**：置信度低时不给假答案。
- **可解释**：同时显示“我听见了什么”，例如“一阵一阵、音调偏高、停顿较多”。
- **本地反馈**：每句结果都可以点“像 / 不太像”，只保存在本机。
- **本地历史**：只保存文字、置信度和反馈，不保存音频。
- **可选云端润色**：可接 OpenAI 兼容接口，只发送声学摘要和本地判断，不发送录音；默认关闭。
- **开源可复现**：包含合成数据生成、训练脚本、模型导出、Unity 推理和 Android 构建脚本。

<table>
<tr>
<td width="50%"><img src="docs/screenshot-home.png" alt="BabyCryLM Android result screen" width="100%"></td>
<td width="50%">

```text
哭声 → 预处理 → 18 维声学特征 → BabyCryNet-Edge
     → 8 类概率 → 年龄先验 → 置信度/强度
     → 一句人话 + 照护提示
```

</td>
</tr>
</table>

## 快速开始

### 安装 APK

到 [最新 Release](https://github.com/KervenGame/BabyCryLM/releases/latest) 下载 `BabyCryLM-1.0.0.apk`，允许“安装未知来源应用”，安装后授予麦克风权限即可。

首次没有真实哭声时，点首页的 **“没有哭声？试试示例”**，会跑一段内置的合成饥饿哭声，用来验证整条链路。

### 从源码构建

需要 **Unity 6000.5.6f1** 和 Android Build Support（SDK 36 / NDK / OpenJDK 17）。

```powershell
# Google Play AAB（targetSdk 36，upload key 签名）
Unity.exe -batchmode -nographics -projectPath . -executeMethod BabyCryLM.Editor.BabyCryLMProjectBuilder.BuildPlayBundle -logFile Logs/build-play-aab.log -quit

# AAB 输出：
# dist/BabyCryLM-1.0.1.aab
```

也可以打开 Unity 后使用菜单 `BabyCryLM → Build Play AAB`，或 `BabyCryLM → Build Signed Release APK`。签名和 Play Console 步骤见 [docs/RELEASE_SIGNING.md](docs/RELEASE_SIGNING.md) 与 [docs/PLAY_STORE.md](docs/PLAY_STORE.md)。

### 重新训练边缘模型

```powershell
python -m pip install numpy scikit-learn
python Tools/train_synthetic.py --per-class 320
```

模型会写到 `Assets/Resources/Models/babycrylm_model.json`，Unity 启动时直接加载。训练数据全部由 `Tools/train_synthetic.py` 合成，**不包含任何真实婴儿录音**。

## Google Play 版本

- targetSdk **36**，minSdk **26**，ARM64 AAB。
- Google Play 构建隐藏云端润色入口，**完全离线、无网络请求**。
- 使用独立 upload key + Google Play App Signing；`.signing/` 永远不会提交到仓库。
- 上架字段、Data safety、内容分级、测试路径见 [docs/PLAY_STORE.md](docs/PLAY_STORE.md)。
- 自托管隐私政策页面：[docs/privacy-policy.html](docs/privacy-policy.html)。

## 工作方式

```mermaid
flowchart LR
    A[手机麦克风<br/>6 秒] --> B[裁剪有效哭声<br/>16 kHz]
    B --> C[18 维声学特征<br/>节奏 / 音高 / 频谱]
    C --> D[BabyCryNet-Edge<br/>18 → 32 → 8]
    D --> E[年龄先验 + 置信度]
    E --> F{足够确定?}
    F -- 是 --> G[一句人话 + 强度]
    F -- 否 --> H[“暂时说不准”]
    G --> I[本地历史 / 反馈]
    H --> I
    E -. 可选 .-> J[云端只润色措辞<br/>不上传录音]
```

### 声学特征

| 组 | 特征 |
|---|---|
| 能量 | RMS、峰值、停顿比、爆发率 |
| 节奏 | 有效时长、过零率、爆发次数 |
| 音高 | 基频均值/标准差、有声比例、自相关谐和度 |
| 频谱 | 质心、质心标准差、85% rolloff、平坦度、频谱通量、低频/中频/高频能量比 |

### BabyCryNet-Edge

- 一个 18 → 32 → 8 的轻量 MLP，约 900 个参数。
- 纯 C# 前向推理，无 ONNX、无原生插件、无网络依赖。
- 模型 JSON 就放在 `Assets/Resources/Models/babycrylm_model.json`，可直接审计。
- 温度校准后的输出再接一层很轻的月龄先验。

## 基准结果（只对合成数据有效）

| 指标 | 值 |
|---|---:|
| 合成测试集准确率 | 98.96% |
| Macro-F1 | 0.9899 |
| ECE（校准后） | 0.0106 |
| 参数量 | 约 900 |
| 类别数 | 8 |

> [!WARNING]
> 这个数字**不能**说明它对真实婴儿有多准。合成哭声来自参数化模板，类别可分性远高于现实。真实评估至少需要多家庭、多月龄、按婴儿划分训练/测试集，并经过伦理审查。详见 [MODEL_CARD.md](docs/MODEL_CARD.md) 和 [DATA.md](docs/DATA.md)。

## 隐私

- 默认完全离线。
- 录音只在内存中分析，不写磁盘，不上传。
- 历史记录只保存翻译文字、时间、置信度、反馈。
- 云端润色默认关闭；开启后只发送声学摘要和本地判断，不发送音频。
- API Key 目前保存在本机 `PlayerPrefs`，仅适合个人测试。正式产品应改用自己的后端和短期令牌。

## 项目结构

```text
Assets/
  Editor/                场景与 Android 构建、离线验证
  Resources/
    Fonts/               子集化的 Noto Sans CJK
    Models/              BabyCryNet-Edge 权重
  Scripts/
    Audio/               录音、重采样、FFT、特征提取
    Cloud/               可选云端润色
    Core/                应用状态与全部 UI
    Data/                历史与设置
    Model/               模型加载、意图词库
    UI/                  主题、控件、安全区
Tools/
  train_synthetic.py     合成数据 + 训练 + 导出
  generate_assets.py     图标与封面生成
  model_metrics.json     本次训练指标
docs/                    架构、模型卡、数据、隐私、构建
```

## 限制

- 这是**工程原型**，不是诊断工具，不能替代父母观察或医生。
- 模型只用合成数据训练；真实世界的麦克风距离、背景噪声、月龄、个体差异都会显著影响结果。
- 八类需求是有限词表，不是婴儿的全部状态。
- “疼痛”类只表示“值得检查”，不表示存在疾病。
- 不应根据单一结果延迟就医。

## 致谢

- 结构灵感：[BarkLM](https://github.com/GudevPatrik/BarkLM) 与[这篇文章](https://mp.weixin.qq.com/s/5-V4bOKhS44s7BLupUVcpg)。
- 字体：[Noto Sans CJK SC](https://github.com/notofonts/noto-cjk)，SIL Open Font License 1.1。
- 图标与封面由 `Tools/generate_assets.py` 程序化生成。

## License

MIT。见 [LICENSE](LICENSE)。