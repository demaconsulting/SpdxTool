package SpdxTool_ValidateAddRelationship {
    private import SoftwareItemMetadata::*;

    part def ValidateAddRelationship {
        doc /* Self-test step exercising the add-relationship command end to end. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/SelfTest/ValidateAddRelationship.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/SelfTest/ValidateAddRelationshipTests.cs");
            designFiles = ("docs/design/spdx-tool/self-test/validate-add-relationship.md");
            verificationFiles = ("docs/verification/spdx-tool/self-test/validate-add-relationship.md");
            requirementFiles = ("docs/reqstream/spdx-tool/self-test/validate-add-relationship.yaml");
        }
    }

    // Inspects the resulting SPDX document through SpdxModel and records its outcome in TestResults
    dependency ValidateAddRelationship to OtsDependencies::SpdxModel;
    dependency ValidateAddRelationship to OtsDependencies::TestResults;
}
