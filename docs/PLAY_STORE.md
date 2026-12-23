# Google Play 上架清单

## 当前目标

- 包名：`com.kervengame.babycrylm`
- 版本名：`1.0.1`
- versionCode：`2`
- targetSdk：**36**（Play 从 2026-08-31 起要求新应用和更新至少 API 36）
- minSdk：`26`
- ABI：`ARM64`（Google Play 版本）
- 构建：Unity **6000.5.6f1**
- AAB：`dist/BabyCryLM-1.0.1.aab`
- 签名：upload key，加上 Google Play App Signing
- Play 构建：完全离线，隐藏云端润色入口

> Google Play 的目标 API 要求会随时间变化，提交前请再次查看：
> https://developer.android.com/google/play/requirements/target-sdk

## 1. 创建 Play Console 应用

1. 使用 KervenGame 的 Play Console 开发者账号。
2. 创建应用：
   - 应用名称：`BabyCryLM：哭声照护提示`
   - 默认语言：`中文（简体）`
   - 应用或游戏：**应用**
   - 免费/付费：**免费**
3. 包名必须是 `com.kervengame.babycrylm`。包名创建后不可更改。
4. 接受 Play App Signing。不要上传 `.signing/` 里的私钥作为 Play 签名密钥；上传 AAB 时使用 upload key。

## 2. 上传 AAB

1. 先进入 **测试 → 内部测试**。
2. 创建新版本，上传 `dist/BabyCryLM-1.0.1.aab`。
3. 版本说明建议：

```text
1.0.1：修复录音圆球点击无响应；新增点按固定时长（3/5/6/8/10 秒）与按住录音、松手结束。
所有分析默认在本机完成，不上传录音。
```

4. 添加测试人员（先加自己），完成内部测试。
5. 验证安装、麦克风授权、示例结果、历史记录、清空记录、离线飞行模式。

## 3. 商店资料

直接使用：

- 中文：`docs/play/listing-zh-CN.md`
- 英文：`docs/play/listing-en-US.md`
- 图标：`docs/play/icon-512.png`
- 特色图片：`docs/play/feature-1024x500.png`
- 截图 1：`docs/play/screenshot-result-1080x1920.png`
- 截图 2：`docs/play/screenshot-settings-1080x1920.png`
- 隐私政策：https://kervengame.github.io/BabyCryLM/privacy-policy.html
- 网站：https://kervengame.github.io/BabyCryLM/
- 联系：https://github.com/KervenGame/BabyCryLM/issues

截图要求：至少 2 张手机截图，建议 1080×1920，9:16。商店图形不要出现“诊断”“治疗”“保证准确”等医疗承诺。

## 4. App content 问卷

### 隐私政策

填写：

```text
https://kervengame.github.io/BabyCryLM/privacy-policy.html
```

### App access

- 所有功能无需登录。
- 录音功能需要麦克风权限；拒绝权限后仍可打开应用并使用示例。
- 提供测试说明：无需账号，点击首页“没有哭声？试试示例”即可体验完整流程。

### Ads

- 应用包含广告：**否**

### Content rating

按实际填写：

- 类别：工具 / 参考
- 暴力、性、粗俗语言、毒品、赌博：**无**
- 用户生成内容：**无**
- 位置共享：**无**
- 数字商品购买：**无**
- 预计评级：Everyone / 3+

### Target audience

- 目标年龄：**18 岁以上**
- 是否面向儿童设计：**否**
- 是否加入 Designed for Families：**否**

理由：BabyCryLM 是给成年照护者的辅助工具，不是儿童应用；Play 版本不收集儿童数据。

### News app

- 新闻应用：**否**

### COVID-19

- 不适用。

### Data safety

Play 版本完全离线，隐藏云端润色，且不发起网络请求。建议填写：

- 应用是否收集或共享任何必填用户数据类型：**否**
- 音频：**不收集、不共享**
- 儿童数据：**不收集、不共享**
- 账号：无账号系统
- 广告/分析 SDK：无
- 本地历史：仅保存在设备上，可在应用内清空
- 数据传输加密：不适用（无传输）

如果未来在 Play 版本重新启用云端功能，必须先更新隐私政策和 Data safety，并申报“应用功能”相关的数据传输。

### Health / medical

- 是否为健康应用：**否**
- 是否提供诊断、治疗或医疗建议：**否**
- 商店描述和截图不得暗示诊断能力。

## 5. 测试与发布

Google Play 对较新的个人开发者账号可能要求先完成封闭测试（常见要求为 12 名测试人员连续测试 14 天）。以 Play Console 当前显示为准。

建议路径：

1. 内部测试：自测 + 1–2 台真机。
2. 封闭测试：收集至少 12 名测试者，完成平台要求的天数。
3. 生产版本：填写发布说明，提交审核。

## 6. 发布前检查

- [ ] `dist/BabyCryLM-1.0.1.aab` 已用 upload key 签名
- [ ] AAB 的 targetSdk 为 36
- [ ] 包名 `com.kervengame.babycrylm` 正确
- [ ] 版本号未与 Play 上已有版本冲突
- [ ] Play 版本没有云端 API Key 输入框
- [ ] APK/AAB 中没有提交 `.signing/` 或任何真实密钥
- [ ] 隐私政策 URL 公开可访问
- [ ] 商店资料无医疗承诺
- [ ] Data safety 与 Play 版本实际行为一致
- [ ] 真机测试麦克风拒绝、飞行模式、旋转锁定、历史清空
- [ ] 上传后在 Play Console 下载 Google Play 生成的测试 APK，再测一次

## 7. 常见拒绝风险

| 风险 | 处理 |
|---|---|
| 声称能“翻译”婴儿语言或诊断疼痛 | 商店文案改为“可能需求 / 照护提示”，并保留免责声明 |
| Data safety 与云端功能不一致 | Play 版本关闭云端入口；如恢复，重新申报 |
| targetSdk 低于 36 | 使用 Unity 6000.5.6f1 的 AAB，构建后检查 targetSdk |
| 上传了 debug 签名 | 使用 `BabyCryLM.Editor.BabyCryLMProjectBuilder.BuildPlayBundle` |
| 缺少隐私政策 | 启用 GitHub Pages，使用上面的 HTTPS URL |
| 面向儿童但未申报 Families | 目标受众选 18+，不加入 Families |