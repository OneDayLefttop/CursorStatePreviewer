# Cursor State Previewer

一个 WinUI 3 鼠标状态切换器。将鼠标悬停在状态矩阵中的方格上，即会通过 `InputSystemCursor` 临时切换当前鼠标指针至“文本”“忙碌”“调整大小”等系统状态；离开方格后恢复正常状态。

程序不会读取、安装、切换或修改鼠标主题。

## 构建与运行

```powershell
dotnet run --project .\CursorStatePreviewer.csproj
```

首次构建会从 NuGet 还原 Windows App SDK。该项目使用 Windows App SDK `2.3.1`，需要 Windows 10 1809 或更高版本，并且作为未打包 WinUI 3 程序运行。

若提示缺少 Windows App Runtime，请安装与项目中 `Microsoft.WindowsAppSDK` 版本相匹配的运行时。

**大模型生成**
