# Cursor State Previewer

一个 WinUI 3 鼠标状态切换器。将鼠标悬停在状态矩阵中的方格上，即会通过 `InputSystemCursor` 临时切换当前鼠标指针至“文本”“忙碌”“调整大小”等系统状态；离开方格后恢复正常状态。

程序不会读取、安装、切换或修改鼠标主题。

界面支持简体中文（`zh-CN`）和英语（`en-US`），并根据 Windows 显示语言自动选择；其他语言环境回退到英语。

## 构建与运行

```powershell
dotnet run --project .\CursorStatePreviewer.csproj
```

首次构建会从 NuGet 还原 Windows App SDK。该项目使用 Windows App SDK `2.3.1`，需要 Windows 10 1809 或更高版本，并且作为未打包 WinUI 3 程序运行。

若提示缺少 Windows App Runtime，请安装与项目中 `Microsoft.WindowsAppSDK` 版本相匹配的运行时。

## 下载 Release

进入仓库的 [Releases](https://github.com/OneDayLefttop/CursorStatePreviewer/releases) 页面，下载 `CursorStatePreviewer-v*-windows.zip`，解压后运行 `CursorStatePreviewer.exe`。

运行 Release 版本需要安装 [.NET 9 Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/9.0) 和 [Windows App Runtime 2.3（x64）](https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads)。程序暂未进行代码签名，Windows SmartScreen 首次运行时可能会显示提示。

## 发布新版本

推送形如 `v1.0.0` 的标签会自动构建并创建 GitHub Release：

```powershell
git tag v1.0.0
git push origin v1.0.0
```

也可以在 GitHub 的 **Actions → Build and Release → Run workflow** 中输入版本号手动发布。

**大模型生成**
