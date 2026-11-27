using System.Runtime.InteropServices;

// ────────────────────────────────────────────────────────────────
//  freecsharp —— C# 练习工作区
//   · 在这里写代码，按 F5 即可运行 / 调试（断点、单步、监视都可用）
//   · 想随手试验小片段？在 scratch/ 下新建 xxx.cs，执行 dotnet run scratch/xxx.cs
// ────────────────────────────────────────────────────────────────

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== freecsharp 环境自检 ===");
Console.WriteLine($"运行时   : .NET {Environment.Version}");
Console.WriteLine($"操作系统 : {RuntimeInformation.OSDescription}");
Console.WriteLine($"进程架构 : {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"工作目录 : {Environment.CurrentDirectory}");
Console.WriteLine();

// 顺手演示一下补全、语法高亮、LINQ 和模式匹配都能正常工作
var samples = new (string Name, long Bytes)[]
{
    ("一个脚本", 4_096L),
    ("一张截图", 2_048_576L),
    ("下载目录", 12_345_678_901L),
};

foreach (var (name, bytes) in samples)
{
    Console.WriteLine($"{name,-8} => {Human(bytes)}");
}

Console.WriteLine();
Console.WriteLine("配置完成，可以开始写代码了。按回车键退出…");
Console.ReadLine();

// 大小换算：演示 switch 表达式与关系模式
static string Human(long bytes) => bytes switch
{
    >= 1L << 30 => $"{bytes / (double)(1L << 30):F2} GB",
    >= 1L << 20 => $"{bytes / (double)(1L << 20):F2} MB",
    >= 1L << 10 => $"{bytes / (double)(1L << 10):F2} KB",
    _ => $"{bytes} B",
};
