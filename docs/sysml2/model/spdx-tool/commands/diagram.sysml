package SpdxTool_Diagram {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;
    private import SpdxTool_PathHelpers::*;

    part def Diagram {
        doc /* Command that generates a Mermaid entity-relationship diagram from the package relationships in an SPDX document. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/Diagram.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/DiagramTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/diagram.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/diagram.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/diagram.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency Diagram to OtsDependencies::SpdxModel;
    dependency Diagram to OtsDependencies::SharpYaml;
    dependency Diagram to YamlLoader;

    // Creates the folder of the Mermaid file through PathHelpers before writing it
    dependency Diagram to PathHelpers;
}
