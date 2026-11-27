// ────────────────────────────────────────────────────────────────
//  单文件脚本 + 直接引用 NuGet 包（.NET 10 新特性，顶部 #: 指令）
//  运行：dotnet run --file scratch/nuget-demo.cs
//  首次运行会自动还原依赖，需要联网；还原缓存后离线也能跑。
// ────────────────────────────────────────────────────────────────

#:package Humanizer@2.14.1

using Humanizer;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var bytes = 12_345_678_901L;
Console.WriteLine($"原始值：{bytes:N0} 字节");

// Humanizer 提供的大小 / 时间格式化
Console.WriteLine($"Humanizer：{bytes.Bytes().Humanize()}");
Console.WriteLine($"3.5 天 = {TimeSpan.FromDays(3.5).Humanize()}");

// 注意：ToWords() 跟随系统语言，中文系统会输出中文数字
Console.WriteLine($"42 读作：{42.ToWords()}");
