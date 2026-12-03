## Microsoft.Sbom.Targets

### Purpose

Microsoft.Sbom.Targets generates the SPDX software bill of materials (SBOM) of each NuGet package
the repository publishes. It was chosen because it is the Microsoft SBOM Tool packaged as MSBuild
targets, so the SBOM is produced by the standard `dotnet pack` build with no separate CI step.

### Features Used

**SBOM generation during pack** — `GenerateSbomTarget` runs after `Pack` when `GenerateSBOM` is
`true`, unzips the `.nupkg`, writes the SPDX SBOM to `_manifest/spdx_2.2/manifest.spdx.json`, and
re-zips the package.

**Package metadata properties** — `SBOMPackageName`, `SBOMPackageVersion`, and
`SBOMPackageSupplier` set the name, version, and supplier recorded in the SBOM.

### Integration Pattern

Microsoft.Sbom.Targets is a `PackageReference` with `PrivateAssets="All"` in the project files of
`DemaConsulting.SpdxTool` and `DemaConsulting.SpdxTool.Targets`. `PrivateAssets="All"` keeps it a
build-time dependency: it is not a dependency of the published packages and is not shipped. No
initialization or disposal is required; MSBuild imports the targets from the package and runs them
during `dotnet pack`.

Projects that consume `DemaConsulting.SpdxTool.Targets` reference their own copy of
Microsoft.Sbom.Targets to generate the SBOM that `DecorateSbomTarget` decorates; the Targets
package does not supply it. The test fixtures under `test/TestFixtures/` reference it in the same
way to exercise that integration.
