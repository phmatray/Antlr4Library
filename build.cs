#:package Isotope.DotNet
// The build CI and the release run: `dotnet run build.cs -- <targets>` (ADR 0039). No target lists them.
using Isotope;

return await new RepoBuild(args).Run();

internal partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    private const string Solution = "Antlr4Library.slnx";
    private const string Packages = "artifacts/packages";

    private string Configuration => Option("Release");   // --configuration

    [Target]
    private Cmd Restore() => DotNet.Restore(Solution);

    [Target, After(nameof(Restore))]
    private Cmd[] VerifyFormat() =>
    [
        new("dotnet", "format", "whitespace", Solution, "--verify-no-changes", "--no-restore"),
        new("dotnet", "format", "style", Solution, "--verify-no-changes", "--no-restore"),
    ];

    [Target, After(nameof(VerifyFormat))]
    private Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    private Cmd Pack()
    {
        if (Directory.Exists(Packages))
            Directory.Delete(Packages, recursive: true);   // Test installs, and the release pushes, every package in it
        return DotNet.Pack("src/Atypical.Antlr4Library.Templates.csproj", Configuration, noBuild: true, output: Packages);
    }

    // The package is a template, so its test is a consumer's: install it, then create and build a project
    // for each framework. Outside the repository, whose Directory.*.props a consumer does not have.
    [Target, After(nameof(Pack))]
    private async Task<Step> Test(CancellationToken ct)
    {
        var work = Directory.CreateTempSubdirectory("antlr4-template-").FullName;
        try
        {
            var hive = Path.Combine(work, "hive");
            var package = Path.GetFullPath(Directory.GetFiles(Packages, "*.nupkg").Single());
            var installed = await Sh.Run("dotnet", ["new", "install", package, "--debug:custom-hive", hive], ct);
            if (installed is not Ok)
                return installed;

            foreach (var framework in new[] { "net11.0", "net10.0" })
            {
                var name = "Smoke" + framework.Replace(".", "", StringComparison.Ordinal);
                var project = Path.Combine(work, name);
                var created = await Sh.Run("dotnet", ["new", "antlr4", "-n", name, "-o", project, "--framework", framework, "--debug:custom-hive", hive], ct);
                if (created is not Ok)
                    return created;

                // The restore is a post-action: `dotnet new` succeeds even when it finds nothing to restore.
                if (!File.Exists(Path.Combine(project, "obj", "project.assets.json")))
                    return new CheckFailed("dotnet new did not restore the generated project");

                var csproj = await File.ReadAllTextAsync(Path.Combine(project, name + ".csproj"), ct);
                if (!csproj.Contains($"<TargetFramework>{framework}</TargetFramework>", StringComparison.Ordinal))
                    return new CheckFailed($"--framework {framework} did not set the TargetFramework");
                if (csproj.Contains("ManagePackageVersionsCentrally", StringComparison.Ordinal))
                    return new CheckFailed("a setting of this repository leaked into the generated project");

                var built = await Sh.Run(DotNet.Build(project, Configuration), ct);
                if (built is not Ok)
                    return built;
            }

            return new Ok();
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
    }
}
