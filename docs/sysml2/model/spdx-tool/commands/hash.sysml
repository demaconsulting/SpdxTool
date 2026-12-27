package SpdxTool_Hash {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def Hash {
        doc /* Command that generates or verifies a SHA-256 hash sidecar file for a file. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/Hash.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/HashTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/hash.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/hash.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/hash.yaml");
        }
    }

    // Reads its workflow step inputs through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency Hash to OtsDependencies::SharpYaml;
    dependency Hash to YamlLoader;
}
