// Copyright (c) 2024 DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

namespace DemaConsulting.SpdxTool.Tests.Commands;

/// <summary>
///     Tests for the 'get-version' command
/// </summary>
[Collection("CommandSequential")]
public class GetVersionTests
{
    /// <summary>
    ///     SPDX file for finding packages
    /// </summary>
    private const string SpdxContents =
        """
        {
          "files": [],
          "packages": [    {
              "SPDXID": "SPDXRef-Package-1",
              "name": "Test Package",
              "versionInfo": "1.0.0",
              "packageFileName": "package1.zip",
              "downloadLocation": "https://github.com/demaconsulting/SpdxTool",
              "licenseConcluded": "MIT"
            },
            {
              "SPDXID": "SPDXRef-Package-2",
              "name": "Another Test Package",
              "versionInfo": "2.0.0",
              "packageFileName": "package2.tar",
              "downloadLocation": "https://github.com/demaconsulting/SpdxModel",
              "licenseConcluded": "MIT"
            }
          ],
          "relationships": [    {
              "spdxElementId": "SPDXRef-DOCUMENT",
              "relatedSpdxElement": "SPDXRef-Package-1",
              "relationshipType": "DESCRIBES"
            }
          ],
          "spdxVersion": "SPDX-2.2",
          "dataLicense": "CC0-1.0",
          "SPDXID": "SPDXRef-DOCUMENT",
          "name": "Test Document",
          "documentNamespace": "https://sbom.spdx.org",
          "creationInfo": {
            "created": "2021-10-01T00:00:00Z",
            "creators": [ "Person: Malcolm Nixon" ]
          },
          "documentDescribes": [ "SPDXRef-Package-1" ]
        }
        """;

    /// <summary>
    ///     Test that get-version command with missing arguments reports an error
    /// </summary>
    [Fact]
    public void GetVersion_Run_MissingArguments_ReportsError()
    {
        // Arrange: N/A — no test fixture required

        // Act: Run the command
        var exitCode = Runner.Run(
            out var output,
            "dotnet",
            "DemaConsulting.SpdxTool.dll",
            "get-version");

        // Assert: Verify error reported
        Assert.Equal(1, exitCode);
        Assert.Contains("'get-version' command missing arguments", output);
    }

    /// <summary>
    ///     Test that get-version command with one argument (missing criteria) reports an error
    /// </summary>
    [Fact]
    public void GetVersion_Run_OneArgument_ReportsError()
    {
        // Arrange: N/A — no test fixture required

        // Act: Run the command with a file path but no criteria
        var exitCode = Runner.Run(
            out var output,
            "dotnet",
            "DemaConsulting.SpdxTool.dll",
            "get-version",
            "some.spdx.json");

        // Assert: Verify error reported
        Assert.Equal(1, exitCode);
        Assert.Contains("'get-version' command missing arguments", output);
    }

    /// <summary>
    ///     Test that get-version command with missing file reports an error
    /// </summary>
    [Fact]
    public void GetVersion_Run_MissingFile_ReportsError()
    {
        // Arrange: N/A — no test fixture required

        // Act: Run the command
        var exitCode = Runner.Run(
            out var output,
            "dotnet",
            "DemaConsulting.SpdxTool.dll",
            "get-version",
            "missing.spdx.json",
            "id=SPDXRef-Package");

        // Assert: Verify error reported
        Assert.Equal(1, exitCode);
        Assert.Contains("File not found: missing.spdx.json", output);
    }

    /// <summary>
    ///     Test that get-version command on command line returns the package version
    /// </summary>
    [Fact]
    public void GetVersion_Run_OnCommandLine_ReturnsPackageVersion()
    {
        var spdxFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            // Arrange: Write the SPDX files
            File.WriteAllText(spdxFile, SpdxContents);

            // Act: Run the command
            var exitCode = Runner.Run(
                out var output,
                "dotnet",
                "DemaConsulting.SpdxTool.dll",
                "get-version",
                spdxFile,
                "id=SPDXRef-Package-2");

            // Assert: Verify package version is written to output
            Assert.Equal(0, exitCode);
            Assert.Contains("2.0.0", output);
        }
        finally
        {
            File.Delete(spdxFile);
        }
    }

    /// <summary>
    ///     Test that get-version command in workflow returns the package version
    /// </summary>
    [Fact]
    public void GetVersion_Run_InWorkflow_ReturnsPackageVersion()
    {
        var spdxFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        var workflowFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        const string versionRef = "${{ version }}";
        var workflowContents =
            $"""
            steps:
            - command: get-version
              inputs:
                spdx: {spdxFile}
                id: SPDXRef-Package-2
                output: version
            - command: print
              inputs:
                text:
                - Found version {versionRef}
            """;

        try
        {
            // Arrange: Write the SPDX files
            File.WriteAllText(spdxFile, SpdxContents);
            File.WriteAllText(workflowFile, workflowContents);

            // Act: Run the command
            var exitCode = Runner.Run(
                out var output,
                "dotnet",
                "DemaConsulting.SpdxTool.dll",
                "run-workflow",
                workflowFile);

            // Assert: Verify package version
            Assert.Equal(0, exitCode);
            Assert.Contains("Found version 2.0.0", output);
        }
        finally
        {
            File.Delete(spdxFile);
            File.Delete(workflowFile);
        }
    }

    /// <summary>
    ///     Test that get-version command in a workflow step reports an error when the required 'output' input is absent
    /// </summary>
    [Fact]
    public void GetVersion_Run_MissingWorkflowOutput_ReportsError()
    {
        // Arrange: workflow step has 'spdx' but omits the required 'output' input
        const string workflowContents =
            """
            steps:
            - command: get-version
              inputs:
                spdx: some.spdx.json
            """;

        var workflowFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            // Arrange: write the workflow file
            File.WriteAllText(workflowFile, workflowContents);

            // Act: Run the workflow
            var exitCode = Runner.Run(
                out var output,
                "dotnet",
                "DemaConsulting.SpdxTool.dll",
                "run-workflow",
                workflowFile);

            // Assert: error reported for the specific missing 'output' input
            Assert.Equal(1, exitCode);
            Assert.Contains("'get-version' command missing 'output' input", output);
        }
        finally
        {
            File.Delete(workflowFile);
        }
    }

    /// <summary>
    ///     Test that get-version command in a workflow step reports an error when required inputs are absent
    /// </summary>
    [Fact]
    public void GetVersion_Run_MissingWorkflowInputs_ReportsError()
    {
        // Arrange: workflow step omits the required 'spdx' input
        const string workflowContents =
            """
            steps:
            - command: get-version
              inputs:
                output: version
            """;

        var workflowFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            // Arrange: write the workflow file
            File.WriteAllText(workflowFile, workflowContents);

            // Act: Run the workflow
            var exitCode = Runner.Run(
                out var output,
                "dotnet",
                "DemaConsulting.SpdxTool.dll",
                "run-workflow",
                workflowFile);

            // Assert: error reported for the specific missing 'spdx' input
            Assert.Equal(1, exitCode);
            Assert.Contains("'get-version' command missing 'spdx' input", output);
        }
        finally
        {
            File.Delete(workflowFile);
        }
    }

    /// <summary>
    ///     Test that get-version command reports an error when no package matches the supplied criteria
    /// </summary>
    [Fact]
    public void GetVersion_Run_PackageNotFound_ReportsError()
    {
        var spdxFile = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            // Arrange: Write the SPDX file
            File.WriteAllText(spdxFile, SpdxContents);

            // Act: Run the command with an ID that does not exist in the document
            var exitCode = Runner.Run(
                out var output,
                "dotnet",
                "DemaConsulting.SpdxTool.dll",
                "get-version",
                spdxFile,
                "id=SPDXRef-DoesNotExist");

            // Assert: error reported and exit code is non-zero
            Assert.Equal(1, exitCode);
            Assert.Contains("not found", output);
        }
        finally
        {
            File.Delete(spdxFile);
        }
    }
}
