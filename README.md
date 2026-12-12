# 晴雨工具箱 · 桌面端

Windows / Linux / macOS 图形化安卓工具箱，基于开源项目 [UotanToolboxNT（柚坛工具箱）](https://github.com/Uotan-Dev/UotanToolboxNT) 3.7.2 修改。

## 下载

到 [Releases](https://github.com/tuvhh1990-arch/qingyu-toolbox-desktop/releases) 下载：

- `qingyu-toolbox-1.0.0-setup.exe`：Windows 安装包，双击安装，带开始菜单和桌面快捷方式
- `qingyu-toolbox-win-x64.zip`：免安装绿色版，解压后运行 `QingyuToolbox.exe`

程序需要管理员权限运行（读写 USB 设备、调用 fastboot），首次启动 Windows 会弹 UAC。

## 晴雨页

侧边栏第一项「晴雨」是本项目新增的页面，一张主视觉图配三块面板：

- **设备概览**：型号、连接状态、电量、内存、存储占用，10 秒自动刷新，也可手动刷新
- **快捷操作**：一键重启到系统 / Recovery / Fastboot / EDL，截图直接存到电脑桌面
- **晴雨终端**：内置 adb 终端。直接输入 shell 命令（如 `pm list packages | grep qq`）即可执行；以 `adb` / `fastboot` 开头的命令会调用原生命令行，例如 `adb devices`、`fastboot flash boot boot.img`

## 其他功能

ADB / Fastboot 设备管理、线刷与分区刷入、super 虚拟分区提取、分区表修改、Magisk / KernelSU 引导修补、Scrcpy 投屏、应用与文件管理、备份与双清。

基础 ADB 功能无需解 BL 锁；刷机、改分区、修补引导需先解锁 Bootloader。

## 更新检查

启动时和「设置 → 关于」里会查询本仓库的 GitHub Releases，发现新版本会弹提示并跳转下载页。发版时同步修改 `UotanToolbox.csproj` 的 `<Version>` 和 `Common/Global.cs` 的 `currentVersion`。

## 编译

```bash
dotnet publish UotanToolbox/UotanToolbox.csproj -c Release -r win-x64 --self-contained true -o dist/qingyu-toolbox-win-x64
```

Windows 安装包用 Inno Setup 6 编译（需要先生成上面的 publish 目录）：

```bat
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\qingyu-toolbox.iss
```

推送到 `main` 会自动在 windows-latest 上编译 exe、打包 zip 和安装包并上传产物；发布 Release 时自动挂到附件。

## 随包资源

程序运行依赖发布目录下的几个外部资源，缺失时对应功能会不可用，`Bin` / `APK` 需和 exe 放在同一层：

| 路径 | 用途 |
| --- | --- |
| `Bin/platform-tools/` | adb、fastboot、scrcpy 等，来自 Google 官方 platform-tools |
| `Bin/7z/7za.exe` | 解包 Magisk apk、固件镜像 |
| `Bin/magiskboot.exe` + `Bin/MagiskPatcher.csv` | Magisk 引导修补（CSV 是 Magisk 版本支持表） |
| `APK/Magisk-*.apk` | 修补时提供 Magisk 本体，文件名含 Magisk 即可 |

这些都由 `build-windows.yml` 在构建时自动下载，本地手工打包时记得一并复制，否则“修补引导”会提示缺少文件。

## 运行日志

界面操作出错会在程序目录的 `Log/` 下写日志；未捕获异常（闪退）额外写入 `Log/error.log`，含时间、阶段、异常类型与堆栈，排查时优先看这个文件。

## 许可

GPL-3.0。本项目是上游的衍生作品，版权归原作者所有，衍生部分同样以 GPL-3.0 发布，详见 [NOTICE.md](NOTICE.md)。与柚坛（Uotan）官方无隶属关系。