## Microsoft.Sbom.Targets

### Verification Approach

Microsoft.Sbom.Targets has no self-validation. It is verified by the Targets tests in
`test/DemaConsulting.SpdxTool.Targets.Tests/DecorateSbomTargetTests.cs`, which pack the fixture
projects under `test/TestFixtures/`. Each fixture references Microsoft.Sbom.Targets with
`GenerateSBOM` enabled, and the tests assert that the packed `.nupkg` contains the SBOM manifest.
If Microsoft.Sbom.Targets did not generate the SBOM, the manifest would be missing and the tests
would fail.

No vendor test results or third-party compliance reports are required.

### Test Scenarios

**Generation**: packing a single-TFM and a multi-TFM fixture project produces a `.nupkg` that
contains `manifest.spdx.json`. This scenario is demonstrated by the passage of
`SpdxToolTargets_DecorateSbom_SingleTfm_True_DecoratesSbom` and
`SpdxToolTargets_DecorateSbom_MultiTfm_True_DecoratesSbom`.
