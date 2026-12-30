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
        var isBalanced = false;
        var isDisasm = false;
        var isCompareNet10Net11 = false;
        var isNet10Only = false;
        var isNet11Only = false;
        Job? cliBaseJob = null;
        var passthroughUnknownCliJob = false;

        var filteredArgsList = new List<string>(args.Length);
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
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
            else if (arg.Equals("--net11", StringComparison.OrdinalIgnoreCase))
            {
                isNet11Only = true;
            }
            else if ((arg.Equals("-j", StringComparison.OrdinalIgnoreCase) ||
                      arg.Equals("--job", StringComparison.OrdinalIgnoreCase)) &&
                     i + 1 < args.Length)
            {
                if (TryResolveCliJob(args[i + 1], out var resolvedJob))
                {
                    cliBaseJob = resolvedJob;
                    i++;
                }
                else
                {
                    passthroughUnknownCliJob = true;
                    filteredArgsList.Add(arg);
                }
            }
            else
            {
                filteredArgsList.Add(arg);
            }
        }

        string[] filteredArgs = [.. filteredArgsList];
        var localNuGetCache = ResolveLocalNuGetCache();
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

        if (isCompareNet10Net11 || (isNet10Only && isNet11Only))
        {
            var baseJob = cliBaseJob ?? (isBalanced ? CreateBalancedBaseJob() : CreateCompareDefaultBaseJob());

            config.AddJob(ConfigureNetCoreJob(baseJob, "net10.0", ".NET 10.0", localNuGetCache)
                .WithId(".NET 10.0")
                .AsBaseline());

            config.AddJob(ConfigureNetCoreJob(baseJob, "net11.0", ".NET 11.0", localNuGetCache)
                .WithId(".NET 11.0"));
        }
        else if (!passthroughUnknownCliJob)
        {
            var baseJob = cliBaseJob ?? (isBalanced ? CreateBalancedBaseJob() : Job.Default);
            var (tfm, displayName) = ResolveSingleTargetFramework(isNet10Only, isNet11Only);
            config.AddJob(ConfigureNetCoreJob(baseJob, tfm, displayName, localNuGetCache)
                .WithId(displayName));
        }

        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(filteredArgs, config);
    }

    private static bool TryResolveCliJob(string value, out Job job)
    {
        switch (value.ToLowerInvariant())
        {
            case "dry":
                job = Job.Dry;
                return true;
            case "short":
            case "shortrun":
                job = Job.ShortRun;
                return true;
            case "medium":
            case "mediumrun":
                job = Job.MediumRun;
                return true;
            case "long":
            case "longrun":
                job = Job.LongRun;
                return true;
            case "verylong":
            case "verylongrun":
                job = Job.VeryLongRun;
                return true;
            case "default":
                job = Job.Default;
                return true;
            default:
                job = Job.Default;
                return false;
        }
    }

    private static (string Tfm, string DisplayName) ResolveSingleTargetFramework(bool isNet10Only, bool isNet11Only) =>
        (isNet10Only, isNet11Only) switch
        {
            (true, _) => ("net10.0", ".NET 10.0"),
            (_, true) => ("net11.0", ".NET 11.0"),
            _ => Environment.Version.Major >= 11 ? ("net11.0", ".NET 11.0") : ("net10.0", ".NET 10.0")
        };

    private static Job CreateBalancedBaseJob() => Job.Default
        .WithWarmupCount(3)
        .WithIterationCount(5)
        .WithIterationTime(TimeInterval.FromMilliseconds(200));

    private static Job CreateCompareDefaultBaseJob() => Job.Default
        .WithWarmupCount(4)
        .WithIterationCount(6)
        .WithIterationTime(TimeInterval.FromMilliseconds(250));

    private static Job ConfigureNetCoreJob(Job baseJob, string tfm, string displayName, string? localNuGetCache)
    {
        // BenchmarkDotNet 0.15.8 defines CoreRuntime up to Core10_0. Pairing CoreRuntime.Core10_0 with
        // CsProjCoreToolchain("net11.0") compiles and executes against the real .NET 11.0 runtime cleanly.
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
        foreach (var exporter in requiredExporters)
        {
            if (!existingExporters.Contains(exporter))
            {
                config.AddExporter(exporter);
            }
        }
    }

    private static string? ResolveLocalNuGetCache()
    {
        var envPackages = Environment.GetEnvironmentVariable("NUGET_PACKAGES");
        if (!string.IsNullOrWhiteSpace(envPackages) &&
            Directory.Exists(Path.Combine(envPackages, "benchmarkdotnet")))
        {
            return envPackages;
        }

        var defaultPackages = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".nuget",
            "packages");

        return Directory.Exists(Path.Combine(defaultPackages, "benchmarkdotnet")) ? defaultPackages : null;
    }
}
