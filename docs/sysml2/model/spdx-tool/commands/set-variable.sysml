package SpdxTool_SetVariable {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def SetVariable {
        doc /* Workflow-only command that assigns a value to a workflow variable. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/SetVariable.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/SetVariableTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/set-variable.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/set-variable.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/set-variable.yaml");
        }
    }

    // Reads its workflow step inputs through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency SetVariable to OtsDependencies::SharpYaml;
    dependency SetVariable to YamlLoader;
}
