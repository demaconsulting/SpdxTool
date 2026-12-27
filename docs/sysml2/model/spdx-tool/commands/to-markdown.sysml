package SpdxTool_ToMarkdown {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;
    private import SpdxTool_PathHelpers::*;

    part def ToMarkdown {
        doc /* Command that writes a Markdown summary of an SPDX document. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/ToMarkdown.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/ToMarkdownTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/to-markdown.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/to-markdown.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/to-markdown.yaml");
        }
    }

    // Edits SPDX documents through the SpdxModel object model and reads workflow steps through the YamlLoader node tree and reports a missing or invalid input as a SharpYaml YamlException
    dependency ToMarkdown to OtsDependencies::SpdxModel;
    dependency ToMarkdown to OtsDependencies::SharpYaml;
    dependency ToMarkdown to YamlLoader;

    // Creates the folder of the Markdown file through PathHelpers before writing it
    dependency ToMarkdown to PathHelpers;
}
