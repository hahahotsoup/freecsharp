什么都没有喵 只是用来随便玩玩csharp的喵

用vibecoding配置了一下

---

# freecsharp —— C# 练习工作区

已经配好 VS Code + .NET 10，打开就能写、能跑、能调试。

## 环境

| 项目 | 版本 |
| --- | --- |
| .NET SDK | 10.0.301（本机另装有 8.0.100、10.0.203） |
| 目标框架 | net10.0 |
| VS Code | 1.145.2 |
| 扩展 | C# Dev Kit 3.40、C# 2.160、.NET Runtime 3.2 |

`global.json` 把本目录的 SDK 锁定在 10.0.x，不会误用旧 SDK。

## 三种写代码的方式

### 1. 主程序 `Program.cs`（日常练习推荐）

按 **F5** 直接运行并调试：断点、单步、监视窗口、调用堆栈都能用。

**F5 跑的是「你当前打开的文件」**，机制是：先用 `dotnet build 当前文件.cs -p:OutDir=.artifacts/<文件名>/` 编译成独立程序，再用标准 .NET 调试器启动它。所以：

- 打开哪个 `.cs`，F5 就调试哪个（含 `scratch/` 里的脚本）
- 想固定跑主项目，就把「运行和调试」面板下拉框切到 `调试主项目 Program.cs`
- `Program.cs` 里若引用了其它类文件（多文件程序），请用 `调试主项目 Program.cs` 那条

### 2. 单文件脚本 `scratch/*.cs` 或根目录的任意 `.cs`（随手试验）

.NET 10 支持「文件即应用」：不建项目、不写 `class Program`，文件里直接写语句。

- 终端运行：`dotnet run --file scratch/hello.cs`
- VS Code：打开该文件 → `Ctrl+Shift+P` → `Tasks: Run Task` → **运行当前脚本**
- 调试：直接按 F5（走 `调试当前文件 (F5)`，会自动编译到 `.artifacts/` 再启动，断点可用）

单文件里还能直接引 NuGet 包，不需要改 `.csproj`：

```csharp
#:package Humanizer@2.14.1
using Humanizer;
```

见 `scratch/nuget-demo.cs`。同理还可以用 `#:sdk`、`#:property`、`#:project`。

### 3. 新建独立项目

```
dotnet new console -o MyApp
dotnet sln freecsharp.sln add MyApp
```

也可以用任务 **新建控制台项目**（提示输入项目名，自动加入解决方案）。

## 常用命令（在 `D:\懒\freecsharp` 下执行）

| 命令 | 作用 |
| --- | --- |
| `dotnet build` | 编译解决方案 |
| `dotnet run` | 运行主程序 |
| `dotnet run --file scratch/hello.cs` | 运行单文件脚本 |
| `dotnet add package 包名` | 给主项目加 NuGet 包 |
| `dotnet clean` | 清理编译产物 |

## 配置说明

| 文件 | 作用 |
| --- | --- |
| `.vscode/settings.json` | 补全、内联提示、保存时格式化、隐藏 bin/obj |
| `.vscode/tasks.json` | build / build 当前脚本 / run / 运行当前脚本 / clean / 新建项目 |
| `.vscode/launch.json` | F5 = 调试当前文件；另有调试主项目、附加到进程 |
| `.vscode/extensions.json` | 推荐扩展 |
| `.editorconfig` | C# 代码风格（文件范围命名空间、var 风格等） |
| `global.json` | SDK 版本锁定 |
| `freecsharp.csproj` | 主项目；根目录只编译 `Program.cs`，`scratch/**` 也排除在外 |

## 目录结构

```
freecsharp/
├─ .vscode/          VS Code 配置
├─ .artifacts/       F5 调试单文件脚本时的编译产物（已 gitignore）
├─ scratch/          单文件脚本区（不参与主项目编译）
├─ Program.cs        主程序入口
├─ freecsharp.csproj 项目文件
├─ freecsharp.sln    解决方案
├─ global.json       SDK 版本锁定
├─ .editorconfig     代码风格
└─ .gitignore
```

## 常见问题

**按 F5 还是跑了 Program.cs？**
先看「运行和调试」面板顶部下拉框是不是 `调试当前文件 (F5)`。另外，别用 C# Dev Kit 自带的「与此文件关联的调试项目」——它会顺着目录往上找最近的 `.csproj`，于是跑成主项目；本工作区用 `launch.json` 里那条现成的配置即可。

**IntelliSense 一直转圈 / 补全不出来**
`Ctrl+Shift+P` → `Developer: Reload Window`；仍不行先 `dotnet build` 看有没有编译错误——有错误时补全也会停。首次打开需要几秒启动语言服务，属正常。

**改了 SDK 版本**
编辑 `global.json` 的 `version`，用 `dotnet --list-sdks` 查看已装版本。

**中文路径有影响吗**
没有，.NET 与 VS Code 都能正常处理 `D:\懒\freecsharp`。

**随手新建的 .cs 会不会和 Program.cs 撞车？**
不会。`freecsharp.csproj` 里已经 `<Compile Remove="*.cs" />` 再单独 `Include="Program.cs"`，
所以根目录除 `Program.cs` 外的 `.cs` 一律不参与编译，可以直接 `dotnet run --file 你的文件.cs`。

要把某个类文件加进主项目，就放到子目录（如新建 `app/`）——那里的 `.cs` 照常参与编译；
需要完整独立程序时用 `dotnet new console` 新建项目。
