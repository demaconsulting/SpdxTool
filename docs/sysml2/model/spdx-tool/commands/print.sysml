package SpdxTool_Print {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def Print {
        doc /* Command that writes lines of text to the console. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/Print.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/PrintTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/print.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/print.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/print.yaml");
        }
    }

    // Reads its workflow step inputs through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency Print to OtsDependencies::SharpYaml;
    dependency Print to YamlLoader;
}
