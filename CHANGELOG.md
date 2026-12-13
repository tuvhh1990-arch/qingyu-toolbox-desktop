# 更新日志

## 1.0.7

- 新主题：晴雨龙娘（紫色）。侧栏顶部换成吉祥物立绘，窗口/任务栏图标换成紫底龙娘头像
- 页面底图改为淡紫渐变 + 吉祥物虚化水印，整体色调从灰蓝转向紫色
- 桌面小宠物改用高清吉祥物（1000px），不再发虚

## 1.0.6

主题更新：晴雨品牌紫。

### 新增

- **桌面小宠物**：把晴雨吉祥物放到桌面右下角
  - 无边框透明置顶窗口，左键拖动换位置，双击回到主界面，右键菜单可隐藏或退出
  - 设置页新增「桌面小宠物」开关，状态持久保存在 `Settings.Default.DesktopPet`，下次启动自动恢复
  - 新增 `Features/DesktopPet/`（`PetWindow` + `PetService`）与 `Assets/mascot.png`
- **晴雨紫配色**：SukiUI 只内置蓝/绿/红/橙，新增自定义配色「晴雨紫」（主色 `#7C3AED`、强调色 `#C084FC`，与官网一致），启动即启用
  - 新增 `Common/QingyuColorTheme.cs`，通过 `SukiTheme.AddColorThemes` 注册，设置页的配色列表里可直接切换
  - 已切换过其他颜色的用户仍可在「设置 → 配色」里自行换回

### 说明

- 本次只改主题，功能逻辑与 1.0.5 一致

## 1.0.5

以 1.0.4 的发布包为基础做了一轮排错与修补，重点是「Magisk 打补丁必定失败」和「出错没有任何线索」这两类问题。

### 修复

- **Magisk / KernelSU 引导修补不可用**：发布包里缺 `APK/Magisk-*.apk`、`Bin/magiskboot.exe`、`Bin/MagiskPatcher.csv` 三个资源，导致点「修补引导」必然失败
  - `build-windows.yml` 新增 `Bundle Magisk patch assets` 步骤，从 `Uotan-Dev/UotanToolboxNT.Binary` 的 Windows 目录拉取三件套并校验
  - `Verify tools` 增加对应断言，缺任何一个直接让 CI 失败，不再静默出残包
- **Windows 下 magiskboot 路径少了 `.exe` 后缀**（`MagiskPatch.cs`）：改为按平台解析，并兼容 `Bin/MagiskPatcher/` 子目录
- **资源缺失时的报错不可读**（`MagiskPatch.cs`）：修补前先校验 CSV 与 magiskboot，直接提示缺了哪个文件、放哪里
- **APK 只能认死 `Magisk-v30.6.apk`**（`Program.cs`）：改为扫描 `APK` 目录，优先取文件名含 Magisk 的 apk，升级 Magisk 版本不用改代码
- **锁 BL 的结果提示显示成键名**（`Resources.resx` / `Resources.zh-CN.resx`）：补上 `Basicflash_LockSucc`、`Basicflash_LockFailed` 两条中英文案
- **启动时用 `File.Exists` 判断目录**（`Program.cs`）：4 处改为始终 `CreateDirectory`，语义正确且不再每次白跑
- **检查更新在限流/被墙时直接抛异常**（`UpdateChecker.cs`）：改用 `JObject` 解析避免 `RuntimeBinderException`；API 不可用时退回到 `releases/latest` 的 302 跳转地址解析版本号
- **关于页链接写错**（`SettingsView.axaml`）：`https://https://github.com/...` 修正为单个协议头
- **依赖漏洞**：`Tmds.DBus.Protocol` 0.20.0 → 0.21.3，消除 NU1903（GHSA-xrw6-gwf8-vvr9）
- **CI 里写死的旧仓库路径**（`windows.yml`、`macos.yml`、`linux_all.yml`、`linux_deb.yml`）：改用 `${{ github.workspace }}`，NuGet 源与打包元数据地址同步到本仓库

### 新增

- **崩溃日志**：`Program.Main` 挂了 `AppDomain.UnhandledException` / `TaskScheduler.UnobservedTaskException`，异常写入 `Log/error.log`（带时间、阶段、异常类型、堆栈），程序不再“闪退且无痕”

### 已知限制

- 仍有 151 条可空引用类编译警告，集中在 `WiredflashView`、`BasicflashView`、`CustomizedflashView`、`ModifypartitionView`，多为 `(bool)CheckBox.IsChecked` 这类写法，属于潜在 `InvalidOperationException` 风险，需要逐处人工确认后再改
- 仓库内 91 处 `catch {}` 会吞掉底层错误，暂时只保证异常有日志兜底，未逐处细化
- macOS / Linux 打包工作流仍是上游遗留，未做实测