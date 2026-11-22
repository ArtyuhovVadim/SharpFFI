using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.CsProj;
using BenchmarkDotNet.Toolchains.DotNetCli;
using Perfolizer.Horology;

namespace SharpFFI.Benchmarks;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Contains("--compare-net10-net11", StringComparer.OrdinalIgnoreCase))
        {
            var filteredArgs = args.Where(a => !a.Equals("--compare-net10-net11", StringComparison.OrdinalIgnoreCase)).ToArray();
            var baseJob = Job.Default
                .WithWarmupCount(4)
                .WithIterationCount(6)
                .WithIterationTime(TimeInterval.FromMilliseconds(250));

            var config = DefaultConfig.Instance
                .AddJob(baseJob
                    .WithRuntime(CoreRuntime.Core10_0)
                    .WithToolchain(CsProjCoreToolchain.From(new NetCoreAppSettings("net10.0", null, ".NET 10.0")))
                    .WithId(".NET 10.0")
                    .AsBaseline())
                .AddJob(baseJob
                    .WithRuntime(CoreRuntime.Core10_0)
                    .WithToolchain(CsProjCoreToolchain.From(new NetCoreAppSettings("net11.0", null, ".NET 11.0")))
                    .WithId(".NET 11.0"));

            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(filteredArgs, config);
            return;
        }

        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
