# 桌面文字便签

Windows 桌面便签：多便签、始终置顶、锁定位置和大小、四种颜色、本地自动保存、托盘隐藏与恢复。

## 下载运行

在 [Releases](https://github.com/LQGbw/desktop-pin-notes/releases/latest) 下载 `DesktopNotes-Windows.zip`，完整解压后双击 `DesktopNotes.exe`。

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
