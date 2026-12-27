package SpdxTool_GetVersion {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def GetVersion {
        doc /* Command that retrieves the version of a package matching search criteria. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/GetVersion.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/GetVersionTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/get-version.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/get-version.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/get-version.yaml");
        }
    }

    // Reads its workflow step inputs through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency GetVersion to OtsDependencies::SharpYaml;
    dependency GetVersion to YamlLoader;
}
