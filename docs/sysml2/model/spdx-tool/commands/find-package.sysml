package SpdxTool_FindPackage {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def FindPackage {
        doc /* Command that finds the ID of a package matching wildcard search criteria. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/FindPackage.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/FindPackageTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/find-package.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/find-package.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/find-package.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency FindPackage to OtsDependencies::SpdxModel;
    dependency FindPackage to OtsDependencies::SharpYaml;
    dependency FindPackage to YamlLoader;
}
