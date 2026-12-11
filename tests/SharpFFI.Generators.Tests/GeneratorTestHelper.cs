using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Generators.Tests;

internal static class GeneratorTestHelper
{
    public static readonly MetadataReference[] References = CreateReferences();

    public static CSharpCompilation CreateCompilation(string source, bool allowUnsafe = true) => CSharpCompilation.Create(
        assemblyName: "GeneratorTestAssembly",
        syntaxTrees: [CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
        references: References,
        options: new CSharpCompilationOptions(
            OutputKind.DynamicallyLinkedLibrary,
            allowUnsafe: allowUnsafe,
            nullableContextOptions: NullableContextOptions.Enable));

    public static async Task<ImmutableArray<Diagnostic>> GetAnalyzerDiagnosticsAsync(string source) => await CreateCompilation(source)
        .WithAnalyzers([new TypeAttributeAnalyzer()])
        .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);

    public static GeneratorDriverRunResult RunGenerators(string source, params IIncrementalGenerator[] generators) => CSharpGeneratorDriver.Create(generators)
        .RunGenerators(CreateCompilation(source), TestContext.Current.CancellationToken)
        .GetRunResult();

    public static void AssertIncrementalCaching<TGenerator>(string initialSource, string updatedSource)
        where TGenerator : IIncrementalGenerator, new()
    {
        var ct = TestContext.Current.CancellationToken;
        var extraTree1 = CSharpSyntaxTree.ParseText("namespace ExtraNs { internal static class Extra { public static int X => 10; } }", cancellationToken: ct);
        var compilation1 = CreateCompilation(initialSource).AddSyntaxTrees(extraTree1);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [new TGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

        driver = driver.RunGenerators(compilation1, ct);
        Assert.Single(Assert.Single(driver.GetRunResult().Results).GeneratedSources);

        // 1. Edit in a separate syntax tree: intermediate steps must be Cached or Unchanged (never Modified), output steps strictly Cached.
        var extraTree2 = CSharpSyntaxTree.ParseText("namespace ExtraNs { internal static class Extra { public static int X => 20; } }", cancellationToken: ct);
        var compilationSeparateEdit = compilation1.ReplaceSyntaxTree(extraTree1, extraTree2);
        driver = driver.RunGenerators(compilationSeparateEdit, ct);
        AssertAllStepsCachedOrUnchanged(Assert.Single(driver.GetRunResult().Results));

        // 2. Unrelated edit in the same syntax tree: intermediate steps must be Cached or Unchanged (never Modified), output steps strictly Cached.
        var syntaxTree2 = CSharpSyntaxTree.ParseText(updatedSource, cancellationToken: ct);
        var compilation2 = compilationSeparateEdit.ReplaceSyntaxTree(compilationSeparateEdit.SyntaxTrees[0], syntaxTree2);
        driver = driver.RunGenerators(compilation2, ct);
        AssertAllStepsCachedOrUnchanged(Assert.Single(driver.GetRunResult().Results));
    }

    private static void AssertAllStepsCachedOrUnchanged(GeneratorRunResult result)
    {
        Assert.True(result.TrackedSteps.TryGetValue(TypeGenerationSpec.ExtractModelStepName, out var extractSteps));
        foreach (var step in extractSteps)
        {
            foreach (var (value, reason) in step.Outputs)
            {
                Assert.True(reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged, $"Unexpected ExtractModel step reason: {reason}");
                Assert.IsNotType<GeneratorAttributeSyntaxContext>(value);
            }
        }

        Assert.True(result.TrackedSteps.TryGetValue(TypeGenerationSpec.SelectValidModelStepName, out var selectSteps));
        foreach (var step in selectSteps)
        {
            foreach (var (_, reason) in step.Outputs)
            {
                Assert.Equal(IncrementalStepRunReason.Cached, reason);
            }
        }

        foreach (var (_, steps) in result.TrackedOutputSteps)
        {
            foreach (var step in steps)
            {
                foreach (var (_, reason) in step.Outputs)
                {
                    Assert.Equal(IncrementalStepRunReason.Cached, reason);
                }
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
            {
                references.Add(MetadataReference.CreateFromFile(path));
            }
        }

        references.Add(MetadataReference.CreateFromFile(typeof(HandleAttribute).Assembly.Location));
        return [.. references];
    }
}
