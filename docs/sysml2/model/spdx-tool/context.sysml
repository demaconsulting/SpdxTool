package SpdxTool_Context {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_PathHelpers::*;

    part def Context {
        doc /* Per-invocation execution state: parsed global flags, command arguments, log-file output, and error count. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Context.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/ContextTests.cs");
            designFiles = ("docs/design/spdx-tool/context.md");
            verificationFiles = ("docs/verification/spdx-tool/context.md");
            requirementFiles = ("docs/reqstream/spdx-tool/context.yaml");
        }
    }

    // Creates the folder of the log file through PathHelpers before opening it
    dependency Context to PathHelpers;
}
