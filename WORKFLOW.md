# DeltaEditorShell workflow

## Benchmark parameter policy

BenchmarkDotNet attributes may describe benchmark methods, categories and
lifecycle hooks, but they must not define workload or run parameters. Do not add
`[Params]`, `[ParamsSource]`, `[Arguments]`, `[ArgumentsSource]` or equivalent
parameter attributes. Parse every workload/configuration value from application
command-line arguments (or the invoking script) before BenchmarkDotNet starts,
and pass the resulting values into the benchmark runner. Keep BDN runner
switches such as `--filter` and `--job` separate from workload input. Existing
parameter attributes are migration debt: do not add new uses and replace them
when that benchmark is next modified.


## Repository layout gate

The repository must follow the shared first-party layout documented in the
Furnace project standard. Before restore/build or a structural handoff, run:

```bash
./eng/check-layout.sh
```

The gate checks the mandatory top-level directories, rejects unexpected
tracked top-level folders, requires src/DeltaEditorShell/ as the primary source
project, and requires source siblings to use the src/DeltaEditorShell.<Area>/ form.
samples/ contains runnable examples; probes/ contains bounded
headless/compiler/contract checks. Empty mandatory domains stay tracked with
.gitkeep.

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
