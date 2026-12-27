## SbomMark Verification

This document provides the verification evidence for the SbomMark OTS tool. Requirements for this OTS
tool are defined in the SbomMark OTS Software Requirements document.

### Required Functionality

SbomMark embeds a CycloneDX 1.6 and an SPDX 2.3 SBOM in each package during `dotnet pack`, and its `sbommark`
command verifies that the SBOMs describe the files of the package and checks them against a conformance profile. It
also extracts the SBOMs as standalone files for the release assets, and writes the dependency reports, including the
build-time components, for the Build Notes.

### Verification Approach

SbomMark is verified by three complementary layers of evidence. First, the CI build job runs
`dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx`, exercising SbomMark's built-in
self-validation suite and recording the results for ReqStream.

Second, after `dotnet pack` the CI build job loops over the packages in
`src/DemaConsulting.SpdxTool/bin/Release/*.nupkg` and `src/DemaConsulting.SpdxTool.Targets/bin/Release/*.nupkg` and,
for each package it just built, runs `dotnet sbommark verify <package>` and
`dotnet sbommark check <package> --profile ntia-2021`. Either command exits with an error on any finding, so a
package whose SBOMs do not match its files, or that lacks an NTIA 2021 minimum element, fails the build. An
informational step also runs `dotnet sbommark check <package> --profile bsi-tr-03183-2` for each package; it reports
the BSI TR-03183-2 status and never fails the job. The job then runs
`dotnet sbommark extract <package> --output <folder of the package>`, which fails the build if a package embeds no
SBOM.

Third, FileAssert checks the outputs. The CI build job runs
`dotnet fileassert --results artifacts/fileassert-sbommark-{os}.trx sbommark` after the extraction, which asserts
that each package contains exactly one CycloneDX 1.6 and one SPDX 2.3 SBOM at their standard paths, that the
CycloneDX SBOM of the tool package lists the runtime packages that the tool ships, and that the extraction wrote
exactly one standalone SBOM of each format per package, named after the package, before the job uploads them for the
release. The documentation job runs `dotnet fileassert --results artifacts/fileassert-build-notes.trx build-notes`,
which asserts that the dependency reports generated with `--build-dependencies` list the build-time components.

### Test Scenarios

#### SbomMarkTool_GenerateBothFormats

**Scenario**: SbomMark self-validation generates the SBOMs of a package.

**Expected**: Writes both a CycloneDX and an SPDX document.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMarkTool_VerifyPackage

**Scenario**: SbomMark self-validation verifies a package against its embedded SBOMs.

**Expected**: Reports that the package matches its SBOMs.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMarkTool_ExtractSidecars

**Scenario**: SbomMark self-validation extracts the embedded SBOMs of a package as standalone files.

**Expected**: Writes the standalone CycloneDX and SPDX SBOMs of the package.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMarkTool_ReportDependencies

**Scenario**: SbomMark self-validation writes the dependency report of a package.

**Expected**: Writes the dependency report of the package as Markdown.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMark_PackageSboms

**Scenario**: After `dotnet pack`, FileAssert checks the entries of the tool package and of the Targets package.

**Expected**: Each package contains one `_manifest/cyclonedx_1.6/manifest.cdx.json` entry that names CycloneDX, and
one `_manifest/spdx_2.3/manifest.spdx.json` entry that names SPDX-2.3. The CycloneDX entry of the tool package names
the packages NuGet.Caching, SpdxModel, HelpCards, TestResults, and YamlDotNet.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMark_ExtractedSboms

**Scenario**: After `sbommark extract`, FileAssert checks the standalone SBOMs that the release attaches as assets.

**Expected**: Each package folder contains exactly one `<package>.*.cdx.json` file that names CycloneDX and the
package URL of the package, and exactly one `<package>.*.spdx.json` file that names SPDX-2.3 and the package.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.

#### SbomMark_ReportBuildDependencies

**Scenario**: After `sbommark report --build-dependencies`, FileAssert checks the dependency reports that the Build
Notes include.

**Expected**: The report of the tool package contains the Dependency Report title, the Shipped Components section,
the Build-Time and Development Dependencies section, and the build-time component
`Microsoft.SourceLink.GitHub`; the report of the Targets package contains the Dependency Report title, the
Build-Time and Development Dependencies section, and the build-time component
`DemaConsulting.SbomMark.MSBuild`.

**Requirement coverage**: `SpdxTool-OTS-SbomMark`.
