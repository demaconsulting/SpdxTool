package SpdxTool_CopyPackage {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;

    part def CopyPackage {
        doc /* Command that copies a package (and optionally its children and files) from one SPDX document to another. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/CopyPackage.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/CopyPackageTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/copy-package.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/copy-package.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/copy-package.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency CopyPackage to OtsDependencies::SpdxModel;
    dependency CopyPackage to OtsDependencies::SharpYaml;
    dependency CopyPackage to YamlLoader;
}
