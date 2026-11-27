// ────────────────────────────────────────────────────────────────
//  单文件脚本示例（.NET 10 的 file-based app）
//  运行：dotnet run --file scratch/hello.cs
//  也可以在 VS Code 里打开本文件 → 任务「运行当前脚本」
//
//  下面的 #:sdk 指令让 VS Code 把这个文件识别为「单文件应用」，
//  从而能在「运行和调试」面板里直接 F5 打断点调试。
//  特点：不用 class Program、不用 Main、不用 .csproj，写完就能跑。
// ────────────────────────────────────────────────────────────────

#:sdk Microsoft.NET.Sdk

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("你好，这里是 scratch/hello.cs —— 单文件 C# 脚本");
Console.WriteLine($"当前 .NET 版本：{Environment.Version}");
Console.WriteLine();

var primes = Enumerable.Range(2, 50).Where(IsPrime).ToArray();
Console.WriteLine($"50 以内的质数（共 {primes.Length} 个）：{string.Join(", ", primes)}");

// 顶级语句下面可以直接定义局部函数
static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (var i = 2; i * i <= n; i++)
    {
        if (n % i == 0) return false;
    }
    return true;
}
