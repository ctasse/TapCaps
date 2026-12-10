
<p align="center">
  <img src="TapCaps.png" alt="logo" width="120" />
   <h1 align="center">TapCaps</h1>
</p>

<p align="center">
  <a href="https://github.com/honue/TapCaps/stargazers"><img src="https://img.shields.io/github/stars/honue/TapCaps?style=for-the-badge" alt="GitHub Repo stars"></a>
  <a href="https://github.com/honue/TapCaps/releases"><img src="https://img.shields.io/github/downloads/honue/TapCaps/total?style=for-the-badge" alt="GitHub downloads"></a>
  <img src="https://img.shields.io/badge/platform-Windows-blue?style=for-the-badge" alt="Platform Windows">
  <img src="https://img.shields.io/badge/.NET-4.7.2-blueviolet?style=for-the-badge" alt=".NET 4.7.2">
  <img src="https://img.shields.io/badge/UI-WPF%20%2B%20WPF--UI-6c5ce7?style=for-the-badge" alt="WPF + WPF-UI">
</p>

## 功能
- macOS 风格 CapsLock：短按切换中/英文，长按锁定大写，阈值可调。短按用于切换的组合键可在 `Ctrl+Space` / `Win+Space` 之间选择（默认 `Win+Space`）。
- HUD 提示：在光标附近显示 中/英 或 CapsLock 状态。
- 按键映射：把组合键映射到另一组快捷键并拦截原按键。
- 托盘驻留：最小化到托盘，双击恢复，可选开机自启。
- Fluent 界面：基于 WPF + [WPF-UI](https://github.com/lepoco/wpfui)，支持系统/浅色/深色主题、Mica 背景与系统强调色。

## 使用方式
1. 运行 `TapCaps.exe`，程序会注册键盘钩子并驻留托盘，需要时再打开界面。
2. 「主页」可开关 macOS 风格 CapsLock、HUD、托盘图标，调整长按阈值，选择短按 CapsLock 时使用的切换快捷键（`Ctrl+Space` 或 `Win+Space`），并切换主题。
3. 「按键映射」可添加/删除规则：在表格填写源快捷键和目标快捷键（如 `Ctrl+Shift+J -> Ctrl+Alt+J`），保存即生效；支持 JSON 导入/导出。
4. 退出：托盘菜单选择“退出”。

## 项目结构
- `TapCaps.Core`：键盘钩子、CapsLock 逻辑、输入法切换、按键映射与设置存取（net472 类库）。
- `TapCaps.Wpf`：默认构建的 WPF 界面（WPF-UI 4.3），输出到 `Build/Wpf/Release/TapCaps.exe`。
- `TapCaps`：旧 WinForms + DevExpress 界面，迁移期间保留，输出到 `Build/Release/TapCaps.exe`。
- `TapCaps.Core.Tests`：Core 单元测试（MSTest）。

## 构建
需要 .NET SDK 10（或 Visual Studio 2022）与 .NET Framework 4.7.2 targeting pack：

```powershell
# WPF 版本与 Core（SDK 风格项目）
dotnet build TapCaps.Wpf/TapCaps.Wpf.csproj -c Release
dotnet test TapCaps.Core.Tests/TapCaps.Core.Tests.csproj -c Release

# 旧 WinForms 项目（沿用 VS 的完整 MSBuild）
msbuild TapCaps.csproj /p:Configuration=Release /p:Platform=AnyCPU
```

WPF 版本运行 `Build/Wpf/Release/TapCaps.exe`；旧 WinForms 版本运行 `Build/Release/TapCaps.exe`。两者共用 `%APPDATA%\TapCaps\settings.json`，但不要同时启动（单实例互斥）。

## 兼容性与注意事项
- 测试环境：Windows 11 + 微软拼音。
- 如遇权限拦截，可尝试管理员运行。
- 系统不支持 Mica（Windows 10）时会自动回退为纯色背景。
