# 来源与许可声明 / Attribution & License

`desktop/` 目录下的桌面端工具箱是基于开源项目 **UotanToolboxNT（柚坛工具箱）** 修改而来：

- 上游项目：https://github.com/Uotan-Dev/UotanToolboxNT
- 上游版本：3.7.2
- 上游许可：GNU General Public License v3.0（见 `desktop/LICENSE`）

本仓库所做的修改：

1. 应用名称、窗口标题、关于页描述改为「晴雨工具箱」，程序集与可执行文件改名为 `QingyuToolbox`，版本号改为 1.0.0；
2. 替换应用图标与窗口头像；
3. 主题色由 Red 改为 Blue，主界面增加自定义柔化背景图；
4. 新增「晴雨」页面（设备概览、快捷重启/截图、内置 adb 命令终端）；
5. 更新检查从上游接口改为本仓库的 GitHub Releases；
6. 补充 GitHub Actions 的 Windows 构建工作流与 Inno Setup 安装包脚本。

依据 GPL-3.0，本仓库中 `desktop/` 下的衍生作品同样以 GPL-3.0 发布，完整源代码随本仓库提供；原作者的版权声明与许可文本均予保留。本项目与柚坛（Uotan）官方无隶属或背书关系，「柚坛」相关名称与标识归其权利人所有。