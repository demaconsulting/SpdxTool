## SbomMark

### Purpose

SbomMark (`DemaConsulting.SbomMark.MSBuild` and `DemaConsulting.SbomMark.Tool`) is chosen to give each NuGet
package of the repository its software bill of materials (SBOM): a CycloneDX 1.6 and an SPDX 2.3 document that
describe the package, the components it contains, and the files it ships. Consumers of the packages can use them to
inventory their dependencies and match them against vulnerability data. The tool package ships the runtime packages
it references (SpdxModel, NuGet.Caching, HelpCards, TestResults, and YamlDotNet) together with their transitive
dependencies, so its SBOMs list each of them; the build-time packages are listed only as components that do not
ship. The Targets package ships only MSBuild targets, so its SBOMs list no shipped dependencies.

### Features Used

- Generation of the SBOMs during `dotnet pack`, embedded in each package at
  `_manifest/cyclonedx_1.6/manifest.cdx.json` and `_manifest/spdx_2.3/manifest.spdx.json`
- Package verification (`sbommark verify`), which compares every file of a package with the files that the SBOM
  lists
- Conformance checking (`sbommark check --profile ntia-2021`), which evaluates the SBOM against the NTIA 2021
  minimum elements
- Extraction (`sbommark extract`), which writes the embedded SBOMs as standalone files that carry the SHA-512 of the
  package, for the release assets
- The dependency report (`sbommark report`), which lists the shipped and the build-time components for the Build
  Notes
- Built-in self-validation suite (`--validate`)

### Integration Pattern

The MSBuild extension is a build-time package reference of both packable projects (`PrivateAssets="all"`), so it
never becomes a dependency of a package. The identity of a package in its SBOM comes from the nuspec of the package,
and its supplier defaults to the package authors. Each project sets `SbomMarkConformance` to `ntia-2021`, so that
`dotnet pack` evaluates the same conformance profile as the CI gate. It also sets `SbomMarkRandomIdentity` to `true`
and `SbomMarkNamespaceBaseUri` to `https://github.com/demaconsulting/SpdxTool/sbom`, so that every pack gives its
SBOMs a random SPDX document namespace and CycloneDX serial number under a namespace base that the project owns: the
default identity, derived from the package name and version, would be shared by the different packages of the three
CI operating systems and by every rebuild of a version. The projects list `SBM3046` and `SBM3049` in
`WarningsNotAsErrors`, so that a stale license review stays a visible warning and does not fail a dependency bump.
None of the shipped dependencies needs a reviewed license conclusion for the NTIA 2021 gate, so the projects declare
no `SbomMarkConclude` item; the informational BSI TR-03183-2 status lists the components that have no concluded
license.

The `sbommark` command is also consumed as a dotnet tool restored from the tool manifest. The CI build job runs
`dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx` before the build. After
`dotnet pack` it loops over the packages in `src/DemaConsulting.SpdxTool/bin/Release/*.nupkg` and
`src/DemaConsulting.SpdxTool.Targets/bin/Release/*.nupkg` and, for each one, runs `dotnet sbommark verify <package>`
and `dotnet sbommark check <package> --profile ntia-2021`, which fail the build on any finding. A further
informational step runs `dotnet sbommark check <package> --profile bsi-tr-03183-2` for each package and never fails
the job. The build job then runs `dotnet sbommark extract <package> --output <folder of the package>` for each
package, and `dotnet fileassert --results artifacts/fileassert-sbommark-{os}.trx sbommark`, which asserts that each
package contains both SBOMs and that the extraction wrote one `<package>.<version>.cdx.json` and one `.spdx.json` per
package, and stores the results as OTS evidence. The job uploads the extracted files with the packages, so that the
release attaches them as assets. The documentation job runs
`dotnet sbommark report <package> --depth 1 --dependencies all --group license --build-dependencies` on each package
of the Linux build, which is the build that the release publishes, and includes the results in the Build Notes; its
FileAssert `build-notes` assertions check that the reports list the build-time components. Each invocation is a
single process call with no persistent state.
