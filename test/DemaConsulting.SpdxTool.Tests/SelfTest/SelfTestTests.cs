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

using DemaConsulting.SpdxTool.SelfTest;

namespace DemaConsulting.SpdxTool.Tests.SelfTest;

/// <summary>
///     Tests for the SelfTest subsystem.
/// </summary>
/// <remarks>
///     This class belongs to the <c>CommandSequential</c> xUnit collection defined in
///     <see cref="Commands.CommandSequentialCollection"/>, which enforces serial execution to prevent
///     races on the process-wide current directory and <c>Console.Out</c> caused by the
///     <c>ValidateXxx</c> step classes and <see cref="Validate.Run"/> respectively.
/// </remarks>
[Collection("CommandSequential")]
public class SelfTestTests
{
    /// <summary>
    ///     Test that Validate.Run succeeds with a --validate context
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenarios <c>SpdxTool-SelfTest-Orchestrate</c> (orchestration and
    ///     outcome collection), <c>SpdxTool-SelfTest-Orchestrate-SummaryReport</c> (pass/fail
    ///     summary written to the output stream), and
    ///     <c>SpdxTool-SelfTest-Orchestrate-SystemInfoHeader</c> (system-information header fields
    ///     present in captured output). The test confirms that all validation steps complete without
    ///     errors and that the expected system-information header fields appear in the captured output.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_ValidContext_Succeeds()
    {
        // Arrange: create context with --validate flag; capture console output
        using var context = Context.Create(["--validate"]);
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            // Act: run the self-test subsystem directly
            Validate.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert: no errors
        Assert.Equal(0, context.ExitCode);

        // Assert: system-information header fields are present in the output
        var output = writer.ToString();
        Assert.Contains("SpdxTool Version", output);
        Assert.Contains("Machine Name", output);
        Assert.Contains("OS Version", output);
        Assert.Contains("DotNet Runtime", output);
        Assert.Contains("Time Stamp", output);

        // Assert: pass/fail summary is written to the output (SpdxTool-SelfTest-Orchestrate-SummaryReport)
        Assert.Contains("Total Tests", output);
        Assert.Contains("Passed", output);
        Assert.Contains("Validation Passed", output);
    }

    /// <summary>
    ///     Test that Validate.Run succeeds with depth control
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-DepthHeading</c>: when
    ///     <c>--depth 2</c> is supplied, the self-test report uses level-2 Markdown headers in its
    ///     output, confirming that depth-controlled output is applied to the validation result summary.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_WithDepth_Succeeds()
    {
        // Arrange: create context with --validate --depth flags; capture console output
        using var context = Context.Create(["--validate", "--depth", "2"]);
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            // Act: run the self-test subsystem directly
            Validate.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert: no errors and depth-structured output was produced (depth=2 produces "## " header)
        Assert.Equal(0, context.ExitCode);
        var output = writer.ToString();
        Assert.Contains("## ", output);
    }

    /// <summary>
    ///     Test that Validate.Run generates a TRX result file
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-SerializeResults</c>
    ///     (TRX format): when a <c>.trx</c> result file path is supplied, the self-test subsystem
    ///     writes a TRX-format result file containing the expected validation result header text.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_WithTrxResult_GeneratesTrxFile()
    {
        var resultFile = Path.Join(Path.GetTempPath(), $"spdxtool-st-{Guid.NewGuid():N}.trx");

        try
        {
            // Arrange: create context with --validate --result flags
            using var context = Context.Create(["--validate", "--result", resultFile]);

            // Act: run the self-test subsystem directly
            Validate.Run(context);

            // Assert: file created and contains expected content
            Assert.Equal(0, context.ExitCode);
            Assert.True(File.Exists(resultFile));
            var results = File.ReadAllText(resultFile).Replace("\r\n", "\n");
            Assert.Contains("DemaConsulting.SpdxTool Validation Results -", results);
        }
        finally
        {
            File.Delete(resultFile);
        }
    }

    /// <summary>
    ///     Test that Validate.Run generates a JUnit XML result file
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-SerializeResults</c>
    ///     (JUnit XML format): when a <c>.xml</c> result file path is supplied, the self-test
    ///     subsystem auto-detects the JUnit format from the extension and writes a JUnit XML result
    ///     file containing the expected validation result header text.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_WithJUnitResult_GeneratesJUnitFile()
    {
        var resultFile = Path.Join(Path.GetTempPath(), $"spdxtool-st-{Guid.NewGuid():N}.xml");

        try
        {
            // Arrange: create context with --validate --result flags
            using var context = Context.Create(["--validate", "--result", resultFile]);

            // Act: run the self-test subsystem directly
            Validate.Run(context);

            // Assert: file created and contains expected content
            Assert.Equal(0, context.ExitCode);
            Assert.True(File.Exists(resultFile));
            var results = File.ReadAllText(resultFile);
            Assert.Contains("DemaConsulting.SpdxTool Validation Results -", results);
        }
        finally
        {
            File.Delete(resultFile);
        }
    }

    /// <summary>
    ///     Test that Validate.Run reports an error for unsupported result file extension
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-UnsupportedExtension</c>:
    ///     when a result file with an unsupported extension (e.g., <c>.txt</c>) is supplied,
    ///     the self-test subsystem reports an error and does not create the result file, ensuring
    ///     users detect configuration mistakes immediately rather than silently getting no output.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_UnsupportedResultExtension_ReportsError()
    {
        var resultFile = Path.Join(Path.GetTempPath(), $"spdxtool-st-{Guid.NewGuid():N}.txt");

        // Arrange: create context with --validate --result flags and unsupported .txt extension
        using var context = Context.Create(["--validate", "--result", resultFile]);

        // Act: run the self-test subsystem directly
        Validate.Run(context);

        // Assert: error reported for unsupported extension, no file created
        Assert.Equal(1, context.ExitCode);
        Assert.False(File.Exists(resultFile));
    }

    /// <summary>
    ///     Runs Validate.Run with the supplied arguments and captures the console output.
    /// </summary>
    /// <param name="args">Command-line arguments for the context.</param>
    /// <param name="output">The captured console output.</param>
    /// <returns>The exit code of the context.</returns>
    private static int RunValidate(string[] args, out string output)
    {
        using var context = Context.Create(args);
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            Validate.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
            output = writer.ToString();
        }

        return context.ExitCode;
    }

    /// <summary>
    ///     Test that Validate.Run creates the missing folder of the result file.
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-SerializeResults</c>: a result
    ///     file in a folder that does not exist yet is written after its folder is created.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_WithResultInMissingFolder_WritesFile()
    {
        // Arrange: a result path inside a folder that does not exist yet
        var root = Path.Join(Path.GetTempPath(), $"spdxtool-st-{Guid.NewGuid():N}");
        var resultFile = Path.Join(root, "results", "validation.trx");

        try
        {
            // Act
            var exitCode = RunValidate(["--validate", "--result", resultFile], out _);

            // Assert
            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(resultFile));
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, true);
            }
        }
    }

    /// <summary>
    ///     Test that Validate.Run reports a result folder that cannot be created as an error.
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-SerializeResults</c>: a result
    ///     file whose folder is an existing file is reported through the context with exit code 1.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_ResultFolderCannotBeCreated_ReportsError()
    {
        // Arrange: a file standing where the result folder would be
        var blocker = Path.Join(Path.GetTempPath(), $"spdxtool-st-{Guid.NewGuid():N}.txt");
        File.WriteAllText(blocker, "blocker");

        try
        {
            // Act
            var exitCode = RunValidate(["--validate", "--result", Path.Join(blocker, "validation.trx")], out var output);

            // Assert
            Assert.Equal(1, exitCode);
            Assert.Contains("Error: Failed to write results file:", output);
            Assert.DoesNotContain("Error: Error:", output);
        }
        finally
        {
            File.Delete(blocker);
        }
    }

    /// <summary>
    ///     Test that every row of the system-information table has the same width.
    /// </summary>
    /// <remarks>
    ///     Verifies requirement scenario <c>SpdxTool-SelfTest-Orchestrate-SystemInfoHeader</c>: the header,
    ///     separator, and information rows use the same column widths.
    /// </remarks>
    [Fact]
    public void SelfTest_Validate_InformationTable_AllRowsHaveSameWidth()
    {
        // Act
        RunValidate(["--validate"], out var output);

        // Assert: the table rows (lines starting with '|' before the first blank line after the table) align
        var rows = output.Replace("\r\n", "\n")
            .Split('\n')
            .SkipWhile(line => !line.StartsWith('|'))
            .TakeWhile(line => line.StartsWith('|'))
            .ToList();
        Assert.Equal(7, rows.Count);
        Assert.All(rows, row => Assert.Equal(rows[0].Length, row.Length));
    }
}
