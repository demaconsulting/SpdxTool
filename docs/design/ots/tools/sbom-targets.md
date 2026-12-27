## Microsoft.Sbom.Targets

### Purpose

Microsoft.Sbom.Targets generates the SPDX software bill of materials (SBOM) of a NuGet package. It is the Microsoft
SBOM Tool packaged as MSBuild targets, so the SBOM is produced by the standard `dotnet pack` build with no separate
CI step. The repository relies on it for the Targets feature: `DemaConsulting.SpdxTool.Targets` decorates the SBOM
that Microsoft.Sbom.Targets writes into the package of the project that references both, so the Targets test fixtures
reference it to exercise that integration. The published SpdxTool packages no longer reference it; SbomMark
generates their SBOMs.

### Features Used

**SBOM generation during pack** — `GenerateSbomTarget` runs after `Pack` when `GenerateSBOM` is
`true`, unzips the `.nupkg`, writes the SPDX SBOM to `_manifest/spdx_2.2/manifest.spdx.json`, and
re-zips the package.

**Package metadata properties** — `SBOMPackageName`, `SBOMPackageVersion`, and
`SBOMPackageSupplier` set the name, version, and supplier recorded in the SBOM.

### Integration Pattern

Projects that consume `DemaConsulting.SpdxTool.Targets` reference their own copy of Microsoft.Sbom.Targets
(`PrivateAssets="All"`) to generate the SBOM that `DecorateSbomTarget` decorates; the Targets package does not supply
it. The test fixtures under `test/TestFixtures/` reference it in the same way to exercise that integration. It is
not a reference of `DemaConsulting.SpdxTool` or `DemaConsulting.SpdxTool.Targets`, it ships in neither package, and
no initialization or disposal is required; MSBuild imports the targets from the package and runs them during
`dotnet pack` of a fixture.
