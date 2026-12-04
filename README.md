# Sticky

Windows / Mac 桌面便签：始终置顶、可选样式、悬浮球、锁定位置和大小、本地自动保存、托盘或菜单栏恢复。

## 下载运行

在 [Releases](https://github.com/LQGbw/desktop-pin-notes/releases/latest) 下载 `DesktopNotes-Windows.zip`，完整解压后双击 `Sticky.exe`。

面向 Windows 10 / 11，依赖 .NET Framework 4.x。无需账户或联网。当前为早期试用版本，未签名。自动构建会检查编译和启动，完整中文输入、多屏和高 DPI 交互仍需实际设备验证。

## 使用

- 点击 ＋ 或在便签内按 Ctrl+N 新建。
- 点击“已置顶 / 置顶”切换；拖动标题区域移动，右下角调整大小。
- ··· 菜单锁定位置与大小、选择颜色或删除。
- × 仅收起；双击托盘图标恢复，右键托盘可退出。
- 内容保存在 `%LOCALAPPDATA%\DesktopNotes\notes.xml`，本机明文保存。

## 从源码运行

双击 `Start.cmd`，使用 Windows 自带的 .NET Framework 编译器构建。程序写入 `%LOCALAPPDATA%\DesktopNotes\bin`。

## 构建与页面

GitHub Actions 在 main 更新时使用 Windows 编译器构建，进行启动检查并发布下载包。`site/` 为静态介绍页，可挂在现有平台子目录下。

截图、云同步、开机自启和全局快捷键不在本版范围内。

## Mac

[下载 Apple 芯片 Mac 版](https://github.com/LQGbw/desktop-pin-notes/raw/refs/heads/main/downloads/DesktopNotes-Mac-arm64.zip)。支持 macOS 13 及以上，解压后打开「Sticky.app」。当前为未公证的预览版。

Mac 新增：透明度、六色圆形色板与系统调色盘、悬浮球、角落关闭与删除、普通/置顶层级与本层前后排序。Windows 版已同步悬浮球与样式选择。

源码在 `macos/`；运行 `bash macos/build.sh` 生成 Apple 芯片应用包。推送 `mac-v*` 标签会通过 GitHub Actions 构建并发布独立 Mac 版本，不改变 Windows 的 latest 下载。

Mac 使用非激活浮动面板支持全屏空间；菜单栏“显示全部”不再主动切换应用。顶部菜单栏隐藏时把鼠标移到屏幕最上沿。普通层不保证覆盖全屏应用。


## Sticky v0.3：样式与悬浮球

- 每张便签可独立选择“经典纸条 / 极简白 / 蓝紫像素”，重启后保留。
- Mac：点击调节图标 → 便签样式；Windows：点击 ··· → 便签样式。
- 选择经典色板颜色会返回经典纸条；像素样式使用蓝紫色点阵装饰与等宽字体，中文由系统字体回退显示。
- 两个平台均可缩成可拖动的悬浮球，单击展开，右键关闭或删除。锁定时球也不能移动。
- Mac 悬浮球改为 48px 便签图标，取消旧的“记”字设计。
- 品牌改为 Sticky；保留旧数据目录和 Mac bundle ID，继续读取已有便签。
