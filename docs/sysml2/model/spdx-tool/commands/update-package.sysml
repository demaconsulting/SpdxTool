package SpdxTool_UpdatePackage {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def UpdatePackage {
        doc /* Workflow-only command that updates metadata fields of an existing package in an SPDX document. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/UpdatePackage.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/UpdatePackageTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/update-package.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/update-package.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/update-package.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency UpdatePackage to OtsDependencies::SpdxModel;
    dependency UpdatePackage to OtsDependencies::SharpYaml;
    dependency UpdatePackage to YamlLoader;
}
