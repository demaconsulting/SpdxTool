package SpdxTool_AddRelationship {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def AddRelationship {
        doc /* Command that adds relationships between SPDX elements in a document. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/AddRelationship.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/AddRelationshipTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/add-relationship.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/add-relationship.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/add-relationship.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency AddRelationship to OtsDependencies::SpdxModel;
    dependency AddRelationship to OtsDependencies::SharpYaml;
    dependency AddRelationship to YamlLoader;
}
