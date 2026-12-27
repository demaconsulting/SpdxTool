# OTS Verification Evidence

This document describes the overall strategy for verifying that the OTS software items consumed
by the SpdxTool program meet their declared requirements. OTS items are verified through
integration tests, self-validation results, and CI evidence rather than through unit testing of
their internal implementation.

## Verification Strategy

**Runtime OTS items** (YamlDotNet, DemaConsulting.SpdxModel, DemaConsulting.NuGet.Caching,
DemaConsulting.TestResults, and DemaConsulting.HelpCards) are verified through the tests in
`test/DemaConsulting.SpdxTool.Tests/` and through the SelfTest subsystem. The tests exercise the
APIs consumed by SpdxTool and confirm that the required functionality works in the project's
runtime environment. The SelfTest subsystem additionally exercises runtime dependencies end to end
as part of the `--validate` self-test suite, providing regression coverage on every pipeline run.
DemaConsulting.HelpCards serves only the built-in `help` command, which the self-test suite does
not run; it is verified by the help tests alone. Each runtime OTS requirement is also a child of
the unit requirements that rely on it.

**OTS tools** never ship and are verified by the evidence they produce in CI:

- **Self-validation**: BuildMark, CanvasNet, FileAssert, LintMark, ReqStream, ReviewMark,
  SarifMark, SbomMark, SonarMark, SysML2Tools, TextLint, VersionMark, and YamlLint run their built-in test
  suites (`--validate --results`) in the CI job that uses them, and their TRX results are linked to
  the OTS requirements.
- **Document output validation**: FileAssert asserts that each PDF produced by PrintMark exists,
  is structurally valid, and contains the expected metadata and text, and that SysML2Tools rendered
  every design view to SVG.
- **Analysis submission**: SonarScanner has no self-validation; FileAssert checks after its `end`
  step that it recorded the analysis task it submitted to SonarCloud.
- **SBOM generation**: SbomMark runs its self-validation in the build job and, after `dotnet pack`, verifies and
  checks the SBOMs of each package; FileAssert asserts that each package carries both SBOMs and that the extraction
  wrote one standalone SBOM of each format per package, and that the Build Notes reports list the build-time
  components. Microsoft.Sbom.Targets has no self-validation; the Targets tests pack fixture projects that use it and
  assert that each packed `.nupkg` contains the SBOM manifest.
- **Test execution**: xUnit is verified through the passing tests it executes; if xUnit were
  non-functional, those tests could not pass.

Individual verification approaches are in `docs/verification/ots/` (runtime OTS) and
`docs/verification/ots/tools/` (OTS tools). OTS requirements are recorded in
`docs/reqstream/ots/`, and design documentation is in `docs/design/ots/`.
