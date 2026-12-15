# Sticky 桌面便签 · Desktop Sticky Notes for Windows & macOS

**Sticky 是适用于 Windows 和 macOS 的无广告桌面便签工具。** 核心操作是把便签拖到屏幕边缘吸附收起，需要时悬停展开。清爽界面支持置顶便签、悬浮球、透明度调节、Markdown 排版和本地自动保存，无需注册账号。

Sticky is a clean, ad-free desktop notes app for **Windows and macOS**. Drag a note to a screen edge to tuck it away, then hover to bring it back. Both platforms support always-on-top notes, floating bubbles, adjustable opacity, Markdown formatting and local autosave. No account or cloud service required.

[项目介绍与下载](https://124.220.171.198/hub/desktop-notes/) · [更新日志](CHANGELOG.md) · [反馈问题](https://github.com/LQGbw/desktop-pin-notes/issues)

## 下载

Windows 最新 UI 预览版为 **0.5.0.9（2026-12-10）**，Mac 保持 **0.5.0**。Windows 更新内容与验证限制见 [UI 预览版说明](UI-PREVIEW.md)。

| 系统 | 最新更新包 | 要求 |
| --- | --- | --- |
| macOS | [Sticky Mac 下载](https://github.com/LQGbw/desktop-pin-notes/raw/refs/heads/main/downloads/Sticky-0.5.0-Mac-arm64.zip) | Apple 芯片，macOS 13+ |
| Windows | [Sticky Windows 下载](https://github.com/LQGbw/desktop-pin-notes/raw/refs/heads/main/downloads/Sticky-0.5.0.9-Windows-preview.zip) | Windows 10/11，.NET Framework 4.x |

项目平台需要登录；以上 GitHub 直链无需项目平台账号。

完整解压后打开 `Sticky.app` 或 `Sticky.exe`。Mac 包为临时签名、未公证预览版；Windows 包未签名。GitHub [历史 Releases](https://github.com/LQGbw/desktop-pin-notes/releases) 可能落后于上面的项目页更新包，请核对版本。

**窗口/App 跟随仍为实验功能。Mac 权限失效问题尚未彻底解决，授权后的跨 App 跟随未完成实机验证。普通便签和屏幕贴边不需要辅助功能权限。**

## 适合哪些场景？

| 场景 | Sticky 的用法 |
| --- | --- |
| 工作待办 / Desktop to-do notes | 将今天要做的事放在桌面，置顶显示，随时查看 |
| 会议记录 / Quick notes | 随手记录关键信息，自动保存到本机 |
| 学习笔记 / Study notes | 阅读资料时保留一张置顶便签，使用 Markdown 标题整理内容 |
| 桌面备忘录 / Floating sticky notes | 暂时不用时缩成悬浮图标，或贴到屏幕边缘收起 |

支持本地记录，不提供定时通知、云同步或 AI 生成功能。

## 功能一览

| 功能 | 说明 |
| --- | --- |
| 桌面文字便签 / Always on top | 多张便签、置顶大头针、锁定位置和大小、隐藏与恢复 |
| 屏幕边缘吸附 / Edge docking | Windows 支持四边，Mac 支持顶部/左右；移开约 0.65 秒后收起，悬停展开 |
| 吸附动效 | 贴边轻回弹；展开平滑滑出、不回弹；收起滑入边缘，遵循系统减少动画设置 |
| 悬浮球 / Floating bubble | Mac 和 Windows 均支持，单击展开，可拖动 |
| 透明度 / Opacity | Mac 和 Windows 均支持，每张便签可调 30%–100% |
| 无广告 / Ad-free | 两端均不显示广告 |
| 便签样式 | 两端都有护眼绿配色与深色点阵样式；Windows 另有水彩，Mac 另有铅笔素描、水彩、泡泡玻璃；每张独立保存 |
| Windows 外观面板 | 样式卡片、颜色色块、可视化选色器和 30%–100% 不透明度；跨屏时按窗口所在显示器 DPI 调整 |
| Windows 自由缩放 | 新建默认 420×420 逻辑像素，四边四角可调整大小并保存 |
| Markdown | `#` 至 `######` 标题、`**粗体**`、`*斜体*`、行内代码；保留原始标记 |
| 语言 | 简体中文 / English，切换后重新打开生效 |
| 本地自动保存 | 无需登录，不提供云同步；内容以明文保存在本机 |
| 窗口/App 跟随（实验） | 绑定固定窗口或跟随某个 App 的活动窗口，重启后需重新绑定 |

护眼绿是经典纸条的一种配色，深色外观由点阵样式提供，透明效果通过每张便签的不透明度滑杆调节；它们不是三个独立的模式开关。磨砂样式已移除，旧数据会迁移。两端材质渲染不完全相同。

## 快速开始

1. 点击 **＋** 新建，点击**大头针**置顶。拖动顶部空白区域移动便签。
2. 拖到屏幕边缘松手即可贴边。Windows 右键 →「吸附与跟随」可分别开关屏幕边缘和窗口边缘自动吸附；Mac 使用右键的贴边选项。移开后收起，悬停小把手展开。
3. 外观按钮调整样式、颜色和透明度；悬浮球按钮缩小便签。**× 只隐藏，不删除内容**。
4. 右键可取消吸附、锁定、删除或选择语言。Windows 不重复列出顶部已有按钮的操作；删除需要确认。

## 快捷键

| 操作 | Mac | Windows |
| --- | --- | --- |
| 显示全部便签（全局） | ⌘⇧S | Ctrl+Shift+S |
| 新建 | ⌘N | Ctrl+N |
| 放大 / 缩小 / 恢复字号 | ⌘ + / − / 0 | Ctrl + / − / 0 |
| 标题级别 | ⌘1…6 | Ctrl+1…6 |
| 粗体 / 斜体 | ⌘B / ⌘I | Ctrl+B / Ctrl+I |

也可直接输入 Markdown。Mac 无需安装 iBar；使用系统菜单栏、Dock 或全局快捷键恢复便签。快捷键被占用时会提示。

## 窗口绑定与 App 跟随（实验功能）

**不需要全屏，普通窗口即可。**

- **绑定窗口**：跟随选定的那个窗口。切换到同 App 的另一个窗口时，便签隐藏。
- **跟随 App**：跟随选定进程当前使用的窗口；切换到其他 App 时隐藏。
- 拖动便签可修改相对位置。目标最小化时隐藏，返回目标后恢复。手动隐藏或缩球暂停跟随。
- 屏幕贴边与窗口绑定互斥；选择贴边会解除绑定。绑定仅当前会话有效，目标 App 退出后解除。
- 不能绑定浏览器单独的标签页。多进程 App 只跟随所选进程中的窗口。

### Mac

右键正文 → **绑定窗口… / 跟随 App…** → 从列表选择 App 名称或窗口标题。绑定后，便签底部显示目标名称；悬停可查看完整名称。

需要为当前这份 Sticky 开启「系统设置 → 隐私与安全性 → 辅助功能」。如果开关已开启但仍提示权限未生效，可能是更新前的临时签名授权：移除旧 Sticky 条目，重新添加实际运行的 `Sticky.app`，开启后退出重开。**临时签名更新后仍可能需要重新授权，不能保证一次授权永久有效。**

应用读取窗口名称、位置、尺寸和最小化状态，不读取目标窗口正文；选择固定窗口时会将该窗口带到前面。全屏空间、第三方窗口管理工具和受保护窗口仍有兼容性限制。

### Windows

右键 →「吸附与跟随」→ **跟随这个窗口…**，在 10 秒内切换到目标窗口。不需要 Mac 的辅助功能权限。管理员权限窗口、特殊窗口及不同进程之间的跟随可能受限。

屏幕和应用窗口的吸附方向自动识别：拖动便签靠近任意一条边后松手即可，不需要选择上、下、左、右。右键保留“拖到屏幕边缘时吸附”和“拖到窗口边缘时吸附”两个开关。手动跟随只绑定选定窗口，不会跳到同一应用的另一个窗口。

Windows 支持逐窗口 DPI 变化处理：跨越 100%、150%、200% 缩放的显示器时，便签、工具栏、外观面板和悬浮球同步缩放。已用原生 DPI 消息进行回归测试，真实混合 DPI 双屏拖动与显示器热插拔仍待设备验证。

## Windows 自定义颜色怎么选？

点击顶部 **外观 → 自定义颜色**，直接拖动色板选择深浅和饱和度，用下方彩色色条切换色相，再点击 **应用颜色**。经典纸条、点阵和水彩均支持；不需要知道颜色代码。

需要精确匹配颜色时，可选填 `#RRGGBB` 格式的 **HEX 十六进制颜色码**。例如 `#8766C2` 对应 `RGB(135, 102, 194)`。输入框不接受 `135,102,194` 或 `rgb(...)`，RGB 数值仅作为参考显示。

不透明度由外观面板单独控制，100% 为完全不透明，最低 30%。选择颜色后点“取消”不会修改便签。

## 数据与备份

- Mac：`~/Library/Application Support/DesktopPinNotes/notes.json`
- Windows：`%LOCALAPPDATA%\DesktopNotes\notes.xml`

备份前先正常退出应用，再复制对应文件。升级不会改变这些数据路径。数据明文存储，不是加密保险箱，不自动跨设备同步。

## 从源码构建

- Windows：双击 `Start.cmd`，使用系统 .NET Framework 编译器构建运行。
- Mac：安装 Xcode Command Line Tools，运行 `bash macos/build.sh`；输出 `dist/DesktopNotes-Mac-arm64.zip`。
- Mac 可通过 `STICKY_SIGN_IDENTITY` 指定现有代码签名证书；未指定时使用临时签名。公证需另行配置。
- Mac 原生实现：`macos/DesktopNotes.swift`（Swift / AppKit）；Windows：`DesktopNotes.cs`（C# / WinForms）。

## 验证范围

Mac 本地编译与 `bash tests/check-macos-edge.sh` 回归检查通过，覆盖贴边、动画取消、菜单保持展开、窗口尺寸、存档坐标和快捷键。**不等于实际跨 App 跟随已验证。**

Windows 本地已通过编译、交互与绘制回归（`tests/InteractionChecks.cs`、`tests/RenderingChecks.cs`）。原生跨进程跟随测试在本次环境未通过，不能视为已完成实机验证。自动构建仍执行启动、旧数据保留和窗口跟随检查。多屏、高 DPI、中文输入法与特殊全屏应用仍需设备验证。普通置顶不保证覆盖系统安全界面或独占全屏。

## 反馈 / Feedback

反馈请附系统版本、Sticky 版本、复现步骤；不要上传包含私人便签内容的数据文件。

桌面便签、悬浮便签、文字便签、置顶便签、侧边吸附、窗口跟随、Markdown 便签；desktop sticky notes, always-on-top notes, edge docking, floating notes, Windows sticky notes, macOS sticky notes.
