# RocoWorldHelper

洛克王国世界辅助工具 - 基于计算机视觉与模拟操作的自动化助手。

## 技术栈

- C# / .NET 8
- WPF + WPF-UI (Fluent Design)
- OpenCvSharp4 (图像识别)
- MVVM 架构 (CommunityToolkit.Mvvm)

## 功能

> 框架搭建阶段，具体功能待后续开发。

- 画面捕获 (BitBlt / DWM / Graphics Capture)
- 全局热键
- 键鼠输入模拟
- 可扩展的游戏任务框架

## 构建

**环境要求：**
- Visual Studio 2022 (v17.6+)
- .NET 8 SDK
- Windows 10+ x64

```bash
dotnet restore
dotnet build -c Release
```

## 项目结构

| 项目 | 说明 |
|---|---|
| RocoWorldHelper | 主程序 (WPF) |
| Fischless.GameCapture | 游戏画面捕获库 |
| Fischless.HotkeyCapture | 全局热键库 |
| Fischless.WindowsInput | 输入模拟库 |
| RocoWorldHelper.Test | 测试项目 |

## 许可证

GPL-3.0
