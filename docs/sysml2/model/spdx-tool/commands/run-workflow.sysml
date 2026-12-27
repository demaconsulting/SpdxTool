package SpdxTool_RunWorkflow {
    private import SoftwareItemMetadata::*;
    private import SpdxTool_YamlLoader::*;
    private import SpdxTool_PathHelpers::*;

    part def RunWorkflow {
        doc /* Command that executes a parameterized multi-step workflow from a YAML file, URL, or NuGet package. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Commands/RunWorkflow.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Commands/RunWorkflowTests.cs");
            designFiles = ("docs/design/spdx-tool/commands/run-workflow.md");
            verificationFiles = ("docs/verification/spdx-tool/commands/run-workflow.md");
            requirementFiles = ("docs/reqstream/spdx-tool/commands/run-workflow.yaml");
        }
    }

    // Parses workflow files with SharpYaml through YamlLoader and fetches NuGet-hosted workflows through NuGet.Caching
    dependency RunWorkflow to OtsDependencies::SharpYaml;
    dependency RunWorkflow to YamlLoader;
    dependency RunWorkflow to OtsDependencies::NuGetCaching;

    // Resolves NuGet-embedded workflow file paths through PathHelpers to block path traversal
    dependency RunWorkflow to PathHelpers;
}
