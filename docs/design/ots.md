# OTS Integration Design

This document describes the integration strategy for the Off-The-Shelf (OTS) software items
consumed by the SpdxTool program. OTS items are third-party components providing functionality not
developed within this program.

## Categories

OTS items fall into two categories:

**Runtime OTS items** are libraries linked into DemaConsulting.SpdxTool and distributed as
dependencies of the published NuGet package. They are parts of the SpdxTool system in the SysML2
model, and each unit that uses one declares a dependency on it:

- **YamlDotNet**: YAML deserialization for workflow input files
- **DemaConsulting.SpdxModel**: SPDX document object model, JSON serialization, and validation
- **DemaConsulting.NuGet.Caching**: NuGet package caching for the run-workflow command
- **DemaConsulting.TestResults**: test result collection and TRX and JUnit XML serialization for
  the SelfTest subsystem
- **DemaConsulting.HelpCards**: built-in help cards for the `help` command, selected because it
  serves the help from Markdown cards embedded in the tool assembly and ships the test helpers
  that validate the cards and run their command examples against the built tool

**OTS tools** build, test, document, and check the program but never ship. They are the parts of
the `Toolchain` in `docs/sysml2/model/tools.sysml`, and their design documents are in
`docs/design/ots/tools/`:

![OTS Tools](ToolchainView.svg)

- **xUnit**: unit test execution and result reporting
- **DemaConsulting.BuildMark**: generates build-notes documentation from GitHub Actions metadata
- **DemaConsulting.CanvasNet.Tool**: draws the README hero image and checks that the committed image is
  current
- **DemaConsulting.FileAssert**: asserts the content of the generated documents and diagrams
- **DemaConsulting.LintMark**: lints and auto-fixes Markdown files
- **DemaConsulting.PrintMark.Tool**: compiles the Markdown documents to PDF
- **DemaConsulting.ReqStream**: enforces requirements traceability against test evidence
- **DemaConsulting.ReviewMark**: generates the review plan and report from `.reviewmark.yaml`
- **DemaConsulting.SarifMark**: converts CodeQL SARIF results to a markdown report
- **DemaConsulting.SbomMark.MSBuild** and **DemaConsulting.SbomMark.Tool**: embed, verify, check, extract, and
  report the CycloneDX and SPDX SBOMs of each published package
- **DemaConsulting.SonarMark**: generates a SonarCloud quality report
- **Microsoft.Sbom.Targets**: generates the SPDX SBOM of the Targets test fixture packages, to exercise the
  SBOM decoration of `DemaConsulting.SpdxTool.Targets`
- **dotnet-sonarscanner**: submits the static analysis and coverage of the build to SonarCloud
- **DemaConsulting.SysML2Tools.Tool**: lints the SysML2 architecture model and renders its design
  views
- **DemaConsulting.TextLint.Tool**: spell-checks documentation, configuration, and source files
- **DemaConsulting.VersionMark**: captures and publishes tool-version information
- **DemaConsulting.YamlLint.Tool**: lints and auto-fixes YAML files

## Integration Strategy

Runtime OTS items are declared as package references in the project file of the tool and are
loaded by the .NET runtime at process startup. No explicit initialization or disposal is required
unless noted in the individual design documents. They are included in the distributed NuGet
package as dependencies.

xUnit is referenced only in test project files and is never included in the published NuGet
packages. It discovers and executes test methods and writes TRX result files that feed into
coverage reporting and requirements traceability.

DemaConsulting.SbomMark.MSBuild is a private build-time package reference (`PrivateAssets="all"`) of the tool and
Targets project files. It runs during `dotnet pack` and writes the SBOMs into each package, but it is not a
dependency of the published packages and never ships. Microsoft.Sbom.Targets is referenced only by the Targets test
fixtures under `test/TestFixtures/`, where it generates the SBOM that the Targets decorate.

The other OTS tools are local dotnet tools pinned in `.config/dotnet-tools.json`. They run in the
GitHub Actions workflow or in `lint.ps1` and `fix.ps1`, read files produced by earlier steps
(SPDX documents, TRX result files, SARIF output, Markdown sources), and write reports and
documents to the release bundle. They have no runtime dependency on the local systems and do not
affect the distributed product.

Individual integration and usage designs are in `docs/design/ots/` (runtime OTS) and
`docs/design/ots/tools/` (OTS tools). OTS requirements are recorded in `docs/reqstream/ots/` and
`docs/reqstream/ots/tools/`, and verification evidence in `docs/verification/ots/` and
`docs/verification/ots/tools/`.
