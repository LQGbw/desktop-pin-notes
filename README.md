# Sticky

Windows / macOS 桌面文字便签。当前版本 **0.4.1**。Mac（Apple 芯片）与 Windows 安装包可在 [Releases](https://github.com/LQGbw/desktop-pin-notes/releases/tag/v0.4.1) 下载。

## 当前支持

| 功能 | macOS | Windows |
| --- | --- | --- |
| 多张便签、本地自动保存、置顶、锁定、隐藏和恢复 | 支持 | 支持 |
| 应用图标与可拖动悬浮球 | 支持 | 支持 |
| 经典纸条、点阵、铅笔素描、水彩、泡泡玻璃 | 支持 | 支持，渲染效果与 Mac 不完全一致 |
| 每张便签独立样式与颜色 | 支持；经典纸条支持自定义颜色 | 支持预设色；点阵/材质可自定义 |
| 屏幕顶部、左侧、右侧吸附，悬停展开 | 支持 | 已实现，完整桌面交互待实机验证 |
| 全局显示便签 | ⌘⇧S | Ctrl+Shift+S |
| 语言选择 | 简体中文 / English，重新打开生效 | 简体中文 / English，重新打开生效 |
| Markdown 行内呈现与字号快捷键 | 支持 | 支持 |
| 跟随指定外部窗口移动 | 未实现 | 未实现 |

护眼绿是经典纸条中的颜色；磨砂样式已移除，旧数据自动迁移。材质不依赖联网。

## 操作

- ＋ 新建；大头针切换置顶；图标按钮缩为悬浮球；× 隐藏并保留内容。
- 拖动顶部空白区域靠近顶部、左侧或右侧（18 像素内），松手吸附，保留便签大小。移开约 0.65 秒后收起为小把手，悬停展开。
- 标题区采用自定义拖动，不触发系统拖到顶部铺满；双击标题区也不放大。窗口大小通过边缘调整（Windows 为右下角）。
- 输入文字、拖动或打开设置时暂停自动收起。拖离边缘或右键 → 便签操作 → 取消贴边吸附。也可在此菜单直接选择「吸附到顶部 / 左侧 / 右侧」。
- 右键提供撤销、剪切、复制、粘贴、全选及便签操作；Mac 另有重做。语言选项位于便签操作和菜单栏/托盘菜单。
- Mac ⌘ + / − / 0 调整或恢复字号；⌘1…6 切换标题；⌘B / I 切换粗体/斜体；⌘` 行内代码。Windows 使用 Ctrl，行内代码可直接输入反引号。
- `#` 至 `######`、`**粗体**`、`*斜体*`、反引号代码会呈现格式，同时保留原始 Markdown 标记。

## 全屏和全局唤醒

Mac 使用非激活面板与跨空间设置；显示全部不会主动激活整个应用，避免主动跳回原桌面。快捷键和菜单栏的“显示全部”临时将便签浮起，失去焦点后恢复保存的置顶设置。全屏空间、刘海屏及第三方窗口管理工具仍需实际使用验证，不能保证覆盖系统安全界面或所有独占全屏应用。

Mac 无需 iBar：移到屏幕顶端显示系统菜单栏，点 Sticky → 显示全部；也可点击 Dock 图标。Windows 可使用托盘。全局快捷键注册冲突会提示，仍可用菜单恢复；无需键盘监听或辅助功能权限。

## 源码与下载

- Windows 10/11、.NET Framework 4.x：双击 `Start.cmd` 从源码编译运行。
- Mac Apple 芯片、macOS 13+：源码位于 `macos/DesktopNotes.swift`；`bash macos/build.sh` 会手动生成应用包。当前未签名公证。
- [Windows 下载](https://github.com/LQGbw/desktop-pin-notes/releases/download/v0.4.1/DesktopNotes-Windows.zip)
- [Mac 下载](https://github.com/LQGbw/desktop-pin-notes/releases/download/v0.4.1/DesktopNotes-Mac-arm64.zip)
- [更新日志](CHANGELOG.md)

main 推送运行 Windows 编译/启动检查和 Mac 编译检查，不自动发布安装包。Mac 仍支持手动推送 `mac-v*` 标签发布；`v*` 标签会通过跨平台发布流程打包两个平台并发布同一版本。

数据保留在原目录：Windows `%LOCALAPPDATA%\DesktopNotes\notes.xml`；Mac `~/Library/Application Support/DesktopPinNotes/notes.json`。本机明文保存，无云同步。

## 验证

`bash tests/check-macos-edge.sh`：需要图形会话，使用内存测试数据，覆盖吸附几何、延迟收起、展开、拖动保护、锁定和内容尺寸保留。不会写入用户便签。

语言翻译对照位于 `locales/en.json`，当前嵌入两端单文件源码。系统调色盘、系统确认按钮等仍可能跟随系统语言。
