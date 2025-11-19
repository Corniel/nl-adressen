using BenchmarkDotNet.Running;

namespace Benchmark;

public static class Program
{
    public static void Main()
    {
        _ = BenchmarkRunner.Run<Searching>();
    }
}