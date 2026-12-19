# Contributing to PyroNet

Thank you for your interest in contributing to PyroNet!

## Getting Started

1. Fork the repository and clone your fork locally.
2. Create a feature branch from `main`:
   ```bash
   git checkout -b feat/my-feature
   ```
3. Ensure you have the **.NET 8.0 SDK** (or newer) installed.
4. Build and pack locally before submitting a pull request:
   ```bash
   dotnet build PyroNet.sln -c Release
   dotnet pack PyroNet/PyroNet.csproj -c Release -o nupkg
   ```

## Guidelines

- Follow standard C# naming conventions (`PascalCase` for public members, `_camelCase` for private fields).
- Keep code concise, readable, and free of unnecessary comments.
- Prefer `ReadOnlySpan<byte>`, `Memory<byte>`, and `async`/`await` with `CancellationToken` support on I/O paths.
- Update documentation in `README.md` if you add public APIs or change behavior.

## Submitting Pull Requests

- Describe the motivation and changes clearly in your PR description.
- Reference any related issues.
- Ensure CI builds and package generation pass cleanly.
