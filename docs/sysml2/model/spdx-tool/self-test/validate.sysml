package SpdxTool_SelfTestValidate {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_PathHelpers::*;

    part def SelfTestValidate {
        doc /* Self-validation orchestrator that runs every step, prints a summary, and optionally writes TRX or JUnit results (the SelfTest/Validate class). */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/SelfTest/Validate.cs");
            designFiles = ("docs/design/spdx-tool/self-test/validate.md");
            verificationFiles = ("docs/verification/spdx-tool/self-test/validate.md");
            requirementFiles = ("docs/reqstream/spdx-tool/self-test/validate.yaml");
        }
    }

    // Collects step outcomes in a TestResults collection and serializes it to TRX or JUnit
    dependency SelfTestValidate to OtsDependencies::TestResults;

    // Creates the folder of the results file through PathHelpers before writing it
    dependency SelfTestValidate to PathHelpers;
}
