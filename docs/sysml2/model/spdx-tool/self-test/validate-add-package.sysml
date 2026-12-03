package SpdxTool_ValidateAddPackage {
    private import SoftwareItemMetadata::*;

    part def ValidateAddPackage {
        doc /* Self-test step exercising the add-package command end to end. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/SelfTest/ValidateAddPackage.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/SelfTest/ValidateAddPackageTests.cs");
            designFiles = ("docs/design/spdx-tool/self-test/validate-add-package.md");
            verificationFiles = ("docs/verification/spdx-tool/self-test/validate-add-package.md");
            requirementFiles = ("docs/reqstream/spdx-tool/self-test/validate-add-package.yaml");
        }
    }

    // Inspects the resulting SPDX document through SpdxModel and records its outcome in TestResults
    dependency ValidateAddPackage to OtsDependencies::SpdxModel;
    dependency ValidateAddPackage to OtsDependencies::TestResults;
}
