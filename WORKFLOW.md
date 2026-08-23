# DeltaEditorShell workflow

Restore and run the bounded Release harness before handing off a shell change:

```bash
dotnet restore DeltaEditorShell.slnx
dotnet build DeltaEditorShell.slnx -c Release --no-restore \
  --disable-build-servers -m:1 /p:UseSharedCompilation=false -v:minimal
dotnet run --project tests/DeltaEditorShell.Tests/DeltaEditorShell.Tests.csproj \
  -c Release --no-build
```

For formatting, use `./eng/format.sh` or
`FORMAT_CHECK=1 ./eng/format.sh`. Do not run full BenchmarkDotNet suites.
Before a substantial commit, use the project code-metrics workflow and report
changed files, warning categories, and baseline delta according to the root
review playbook.
