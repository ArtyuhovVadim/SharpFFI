using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Generators.Tests;

internal static class GeneratorTestHelper
{
    public static readonly MetadataReference[] References = CreateReferences();

    public static CSharpCompilation CreateCompilation(string source, bool allowUnsafe = true) =>
        CSharpCompilation.Create(
            assemblyName: "GeneratorTestAssembly",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
            references: References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: allowUnsafe,
                nullableContextOptions: NullableContextOptions.Enable));

    public static async Task<ImmutableArray<Diagnostic>> GetAnalyzerDiagnosticsAsync(string source) =>
        await CreateCompilation(source)
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);

    public static GeneratorDriverRunResult RunGenerators(string source, params IIncrementalGenerator[] generators)
    {
        var compilation = CreateCompilation(source);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generators);
        return driver.RunGenerators(compilation, TestContext.Current.CancellationToken).GetRunResult();
    }

    public static void AssertIncrementalCaching<TGenerator>(string initialSource, string updatedSource)
        where TGenerator : IIncrementalGenerator, new()
    {
        var ct = TestContext.Current.CancellationToken;
        var compilation1 = CreateCompilation(initialSource);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [new TGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

        driver = driver.RunGenerators(compilation1, ct);
        Assert.Single(Assert.Single(driver.GetRunResult().Results).GeneratedSources);

        var syntaxTree2 = CSharpSyntaxTree.ParseText(updatedSource, cancellationToken: ct);
        var compilation2 = compilation1.ReplaceSyntaxTree(compilation1.SyntaxTrees.Single(), syntaxTree2);
        driver = driver.RunGenerators(compilation2, ct);

        var secondResult = Assert.Single(driver.GetRunResult().Results);
        foreach (var (_, steps) in secondResult.TrackedOutputSteps)
        {
            foreach (var step in steps)
            {
                foreach (var (_, reason) in step.Outputs)
                    Assert.Equal(IncrementalStepRunReason.Cached, reason);
            }
        }
    }

    private static MetadataReference[] CreateReferences()
    {
        var trustedAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        var references = new List<MetadataReference>();
        foreach (var path in trustedAssemblies)
        {
            var fileName = Path.GetFileName(path);
            if (fileName is "System.Runtime.dll" or "System.Private.CoreLib.dll" or "netstandard.dll" or "System.Runtime.InteropServices.dll" or "System.Memory.dll")
                references.Add(MetadataReference.CreateFromFile(path));
        }

        references.Add(MetadataReference.CreateFromFile(typeof(HandleAttribute).Assembly.Location));
        return [.. references];
    }
}
