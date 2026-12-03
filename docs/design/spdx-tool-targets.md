# DemaConsulting.SpdxTool.Targets

![DemaConsulting.SpdxTool.Targets Structure](SpdxToolTargetsView.svg)

## Architecture

`DemaConsulting.SpdxTool.Targets` consists of two MSBuild targets units and no subsystems. The
`buildMultiTargeting` variant imports the `build` variant to ensure SBOM decoration runs exactly
once whether the consuming project targets a single framework or multiple frameworks.

```mermaid
flowchart TD
    subgraph SpdxToolTargets["DemaConsulting.SpdxTool.Targets"]
        BuildTargets["build/DemaConsulting.SpdxTool.Targets.targets"]
        MultiTargets["buildMultiTargeting/DemaConsulting.SpdxTool.Targets.targets"]
    end
    MultiTargets -->|imports| BuildTargets
```

## External Interfaces

**MSBuild Targets Extension**: Exposes the `DecorateSbomTarget` MSBuild target and configurable
properties to consuming .NET projects via the NuGet targets package mechanism.

- *Type*: MSBuild NuGet targets package (`.targets` file auto-imported by NuGet restore)
- *Role*: Provider — consuming projects reference the NuGet package; MSBuild injects the targets
  automatically
- *Contract*: Exposes properties `DecorateSBOM` (default `false`), `SpdxWorkflowFile`
  (default `$(MSBuildProjectDirectory)/spdx-workflow.yaml` equivalent to
  `spdx-workflow.yaml` relative to the project directory), and `SpdxToolCommand` (default
  `dotnet spdx-tool`); defines `DecorateSbomTarget` with condition
  `'$(IsPackable)' == 'true' AND '$(DecorateSBOM)' == 'true' AND '$(GenerateSBOM)' == 'true'`;
  when active, the target unzips the `.nupkg`, invokes `spdx-tool run-workflow`, and re-zips the
  package
- *Constraints*: Requires MSBuild 16.8+ with built-in `Unzip` and `ZipDirectory` tasks; consuming
  projects must include `Microsoft.Sbom.Targets` so that `GenerateSbomTarget` is defined before
  `DecorateSbomTarget` is ordered against it

**SpdxTool CLI Invocation**: Runs `spdx-tool run-workflow` as an external subprocess to decorate
the SBOM JSON file inside the temporarily unzipped NuGet package directory.

- *Type*: CLI process invocation via MSBuild `Exec` task
- *Role*: Consumer — this system calls `spdx-tool` as a subprocess during `dotnet pack`
- *Contract*: Executes `$(SpdxToolCommand) run-workflow "$(SpdxWorkflowFile)"` with the working
  directory set to the unzipped `.nupkg` folder; the workflow file operates on the SBOM at
  `_manifest/spdx_2.2/manifest.spdx.json`; expects `spdx-tool` to exit with code 0
- *Constraints*: `spdx-tool` must be installed and accessible via the command in `SpdxToolCommand`;
  the workflow file must exist at `SpdxWorkflowFile` or the build fails with an explicit MSBuild
  error before the subprocess is invoked

**Microsoft.Sbom.Targets Ordering**: Runs SBOM decoration after the SBOM generation target that
`Microsoft.Sbom.Targets` adds to the consuming project.

- *Type*: MSBuild target ordering within the consuming project's `dotnet pack` build
- *Role*: Consumer — the consuming project references `Microsoft.Sbom.Targets`; this system
  references only the name of its target and its `GenerateSBOM` property
- *Contract*: `DecorateSbomTarget` declares `AfterTargets="GenerateSbomTarget"`.
  `GenerateSbomTarget` runs after `Pack` and writes the SBOM into the `.nupkg` at
  `_manifest/spdx_2.2/manifest.spdx.json`, so decoration always operates on the package that already
  holds the generated SBOM; the `GenerateSBOM` condition ties decoration to the same switch that
  enables generation
- *Constraints*: The delivered targets do not import or reference `Microsoft.Sbom.Targets`; the
  consuming project must reference its own copy. If it does not, `GenerateSbomTarget` is never
  defined and MSBuild never schedules `DecorateSbomTarget`

## Dependencies

- **DemaConsulting.SpdxTool**: provides the `spdx-tool` CLI process invoked to perform SBOM
  decoration — companion system in this repository

The system uses no runtime OTS items or Shared Packages. The OTS tool it is built with is
described under Design Constraints.

## Risk Control Measures

N/A - not a safety-classified software item.

## Data Flow

```mermaid
flowchart TD
    Pack["Pack target\n(.nupkg created)"] --> GenSbom
    GenSbom["GenerateSbomTarget\n(Microsoft.Sbom.Targets)"] --> Cond
    Cond{"IsPackable == true\nDecorateSBOM == true\nGenerateSBOM == true?"}
    Cond -->|"any false"| Skip["DecorateSbomTarget skipped"]
    Cond -->|"all true"| CheckFile{"SpdxWorkflowFile\nexists?"}
    CheckFile -->|"no"| BuildError["MSBuild error\n(file not found)"]
    CheckFile -->|"yes"| Unzip["Unzip .nupkg\nto temp directory"]
    Unzip --> Exec["Exec: spdx-tool run-workflow\n(working dir = temp directory)"]
    Exec --> Rezip["Delete original .nupkg\nZip temp directory → .nupkg"]
    Rezip --> Cleanup["Remove temp directory"]
```

## Design Constraints

- The system invokes `spdx-tool` exclusively as an external process via the MSBuild `Exec` task;
  there is no source-level dependency on the `DemaConsulting.SpdxTool` project.
- SBOM decoration is opt-in: `DecorateSBOM` must be explicitly set to `true` in the consuming
  project; the default is `false`.
- The target conditions (`IsPackable`, `DecorateSBOM`, `GenerateSBOM`) ensure the decoration step
  is skipped gracefully rather than failing silently or producing incomplete output.
- Multi-TFM projects run `DecorateSbomTarget` exactly once during the outer build by importing
  the `build` targets from `buildMultiTargeting`.
- The system requires only MSBuild built-in tasks (`Exec`, `Unzip`, `ZipDirectory`, `Delete`,
  `RemoveDir`, `Error`, `Message`) and does not require additional MSBuild extension packages.
- The build of the system uses the OTS tool `Microsoft.Sbom.Targets`, part of the `Toolchain`: the
  project file references it directly as a private build-time package (`PrivateAssets="All"`) to
  generate the SBOM of the published `DemaConsulting.SpdxTool.Targets` package. `PrivateAssets`
  stops the reference flowing to consumers, so it is neither shipped nor a dependency of the
  package; consuming projects supply their own reference (see *Microsoft.Sbom.Targets Ordering* in
  External Interfaces, and *Microsoft.Sbom.Targets* in the OTS integration design).
