# Contributing to Antlr4Library

Thank you for your interest in contributing to Antlr4Library! This guide will help you get started.

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A C# IDE such as [JetBrains Rider](https://www.jetbrains.com/rider/), [Visual Studio](https://visualstudio.microsoft.com/), or [VS Code](https://code.visualstudio.com/)

## Development Setup

1. **Fork and clone** the repository:
   ```bash
   git clone https://github.com/<your-username>/Antlr4Library.git
   cd Antlr4Library
   ```

2. **Build and test** with the .NET 11 SDK:
   ```bash
   dotnet run build.cs -- test
   ```

   Or use the standard .NET CLI:
   ```bash
   dotnet build Antlr4Library.slnx
   ```

3. **Create a branch** for your changes:
   ```bash
   git checkout -b feature/your-feature-name
   ```

## Build Targets

The build is [`build.cs`](build.cs), written with [Isotope](https://github.com/Atypical-Consulting/Isotope). Each target runs the ones above it first:

| Target | Description |
|--------|-------------|
| `restore` | Restores NuGet packages |
| `verify-format` | Checks code formatting (whitespace and style) |
| `compile` | Builds the solution |
| `pack` | Creates the NuGet package in `artifacts/packages` |
| `test` | Installs the package as a template, then creates and builds a project for each framework |

Run a target with:
```bash
dotnet run build.cs -- <target>
```

## Code Style

This project enforces formatting via `dotnet format`. Before committing, verify your changes pass the format check:

```bash
dotnet format whitespace Antlr4Library.slnx --verify-no-changes
dotnet format style Antlr4Library.slnx --verify-no-changes
```

Or simply run the `verify-format` build target, which does the same thing:
```bash
dotnet run build.cs -- verify-format
```

To auto-fix formatting issues:
```bash
dotnet format Antlr4Library.slnx
```

## Making Changes

1. Make your changes in a feature branch off `dev`.
2. Write or update tests as needed.
3. Ensure the project compiles and its checks pass:
   ```bash
   dotnet run build.cs -- test
   ```
4. Commit your changes with a clear, descriptive message.

## Pull Request Process

1. Push your branch to your fork and open a pull request against `dev`.
2. Provide a clear description of your changes and the motivation behind them.
3. Ensure CI passes on your PR.
4. Address any review feedback from the maintainers.

## Reporting Issues

- Use the [GitHub issue tracker](https://github.com/phmatray/Antlr4Library/issues) to report bugs or request features.
- Check existing issues before creating a new one to avoid duplicates.
- Include steps to reproduce the issue and your environment details (.NET version, OS, etc.).

## License

By contributing, you agree that your contributions will be licensed under the [MIT License](LICENSE).
