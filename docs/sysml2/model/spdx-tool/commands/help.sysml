package SpdxTool_Help {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def Help {
        doc /* Workflow step that displays the extended usage details for a named command. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/Help.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/HelpTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/help.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/help.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/help.yaml");
        }
    }

    // Reads its workflow step inputs through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency Help to OtsDependencies::SharpYaml;
    dependency Help to YamlLoader;
}
