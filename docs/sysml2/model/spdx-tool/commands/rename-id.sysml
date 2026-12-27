package SpdxTool_RenameId {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def RenameId {
        doc /* Command that renames an SPDX element ID throughout an SPDX document. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/RenameId.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/RenameIdTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/rename-id.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/rename-id.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/rename-id.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency RenameId to OtsDependencies::SpdxModel;
    dependency RenameId to OtsDependencies::SharpYaml;
    dependency RenameId to YamlLoader;
}
