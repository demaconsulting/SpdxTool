package SpdxTool_Command {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def Command {
        doc /* Abstract base class defining the CLI and workflow-step execution contract shared by every command. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/Command.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/CommandTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/command.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/command.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/command.yaml");
        }
    }

    // Reads workflow step inputs from YamlLoader mapping nodes
    dependency Command to YamlLoader;
}
