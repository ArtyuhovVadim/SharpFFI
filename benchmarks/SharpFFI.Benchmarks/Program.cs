using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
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
        bool isBalanced = false;
        bool isDisasm = false;
        bool isCompareNet10Net11 = false;
        bool isNet10Only = false;
        bool hasExplicitCliJob = false;

        var filteredArgsList = new List<string>(args.Length);
        foreach (string arg in args)
        {
            if (arg.Equals("--balanced", StringComparison.OrdinalIgnoreCase))
            {
                isBalanced = true;
            }
            else if (arg.Equals("--disasm", StringComparison.OrdinalIgnoreCase))
            {
                isDisasm = true;
            }
            else if (arg.Equals("--compare-net10-net11", StringComparison.OrdinalIgnoreCase))
            {
                isCompareNet10Net11 = true;
            }
            else if (arg.Equals("--net10", StringComparison.OrdinalIgnoreCase))
            {
                isNet10Only = true;
            }
            else
            {
                if (arg.Equals("-j", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("--job", StringComparison.OrdinalIgnoreCase))
                {
                    hasExplicitCliJob = true;
                }

                filteredArgsList.Add(arg);
            }
        }

        string[] filteredArgs = [.. filteredArgsList];
        string? localNuGetCache = ResolveLocalNuGetCache();

        var config = ManualConfig.Create(DefaultConfig.Instance);

        EnsureDefaultDiagnosersAndExporters(config);

        if (isDisasm)
        {
            config.AddDiagnoser(new DisassemblyDiagnoser(new DisassemblyDiagnoserConfig(
                maxDepth: 3,
                printSource: true,
                printInstructionAddresses: false,
                exportGithubMarkdown: true,
                exportCombinedDisassemblyReport: true)));
        }

        if (isCompareNet10Net11)
        {
            var baseJob = isBalanced
                ? CreateBalancedBaseJob()
                : Job.Default
                    .WithWarmupCount(4)
                    .WithIterationCount(6)
                    .WithIterationTime(TimeInterval.FromMilliseconds(250));

            config.AddJob(ConfigureNetCoreJob(baseJob, "net10.0", ".NET 10.0", localNuGetCache)
                .WithId(".NET 10.0")
                .AsBaseline());

            config.AddJob(ConfigureNetCoreJob(baseJob, "net11.0", ".NET 11.0", localNuGetCache)
                .WithId(".NET 11.0"));
        }
        else if (isBalanced)
        {
            var baseJob = CreateBalancedBaseJob();
            if (isNet10Only)
            {
                config.AddJob(ConfigureNetCoreJob(baseJob, "net10.0", ".NET 10.0", localNuGetCache)
                    .WithId(".NET 10.0"));
            }
            else
            {
                config.AddJob(ConfigureNetCoreJob(baseJob, "net11.0", ".NET 11.0", localNuGetCache)
                    .WithId(".NET 11.0"));
            }
        }
        else if (isNet10Only)
        {
            config.AddJob(ConfigureNetCoreJob(Job.Default, "net10.0", ".NET 10.0", localNuGetCache)
                .WithId(".NET 10.0"));
        }
        else if (!hasExplicitCliJob && localNuGetCache is not null)
        {
            (string tfm, string displayName) = Environment.Version.Major >= 11
                ? ("net11.0", ".NET 11.0")
                : ("net10.0", ".NET 10.0");

            config.AddJob(ConfigureNetCoreJob(Job.Default, tfm, displayName, localNuGetCache)
                .WithId(displayName));
        }

        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(filteredArgs, config);
    }

    private static Job CreateBalancedBaseJob() =>
        Job.Default
            .WithWarmupCount(3)
            .WithIterationCount(5)
            .WithIterationTime(TimeInterval.FromMilliseconds(200));

    private static Job ConfigureNetCoreJob(Job baseJob, string tfm, string displayName, string? localNuGetCache)
    {
        // Note: BenchmarkDotNet 0.15.8 defines CoreRuntime up to Core10_0 (CoreRuntime.CreateForNewVersion sets
        // RuntimeMoniker.NotRecognized). Using CoreRuntime.Core10_0 paired with CsProjCoreToolchain("net11.0")
        // compiles and executes against the real .NET 11.0 runtime cleanly.
        var settings = new NetCoreAppSettings(
            targetFrameworkMoniker: tfm,
            runtimeFrameworkVersion: null,
            name: displayName,
            packagesPath: localNuGetCache);

        var job = baseJob
            .WithRuntime(CoreRuntime.Core10_0)
            .WithToolchain(CsProjCoreToolchain.From(settings));

        if (localNuGetCache is not null)
        {
            job = job.WithArguments([new MsBuildArgument($"/p:RestoreSources={localNuGetCache}")]);
        }

        return job;
    }

    private static void EnsureDefaultDiagnosersAndExporters(ManualConfig config)
    {
        if (!config.GetDiagnosers().Contains(MemoryDiagnoser.Default))
        {
            config.AddDiagnoser(MemoryDiagnoser.Default);
        }

        var existingExporters = config.GetExporters().ToHashSet();
        IExporter[] requiredExporters = [MarkdownExporter.GitHub, CsvExporter.Default, HtmlExporter.Default];
        foreach (IExporter exporter in requiredExporters)
        {
            if (!existingExporters.Contains(exporter))
            {
                config.AddExporter(exporter);
            }
        }
    }

    private static string? ResolveLocalNuGetCache()
    {
        string? envPackages = Environment.GetEnvironmentVariable("NUGET_PACKAGES");
        if (!string.IsNullOrWhiteSpace(envPackages) &&
            Directory.Exists(Path.Combine(envPackages, "benchmarkdotnet")))
        {
            return envPackages;
        }

        string defaultPackages = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".nuget",
            "packages");

        return Directory.Exists(Path.Combine(defaultPackages, "benchmarkdotnet"))
            ? defaultPackages
            : null;
    }
}
