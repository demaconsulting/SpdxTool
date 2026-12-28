package SpdxTool_YamlLoader {
    private import SoftwareItemMetadata::*;

    part def YamlLoader {
        doc /* Loads the single document of a workflow YAML text, read as strict YAML 1.2 with the Core schema, into a tree of scalar, sequence and mapping nodes within fixed nesting and alias limits. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SpdxTool/Utility/YamlLoader.cs", "src/DemaConsulting.SpdxTool/Utility/YamlNodes.cs");
            testFiles = ("test/DemaConsulting.SpdxTool.Tests/Utility/YamlLoaderTests.cs");
            designFiles = ("docs/design/spdx-tool/utility/yaml-loader.md");
            verificationFiles = ("docs/verification/spdx-tool/utility/yaml-loader.md");
            requirementFiles = ("docs/reqstream/spdx-tool/utility/yaml-loader.yaml");
        }
    }

    // Reads the parsing events of SharpYaml and builds its own node tree from them
    dependency YamlLoader to OtsDependencies::SharpYaml;
}
