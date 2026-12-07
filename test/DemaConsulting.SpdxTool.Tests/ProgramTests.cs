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

using System.Text.RegularExpressions;

namespace DemaConsulting.SpdxTool.Tests;

/// <summary>
///     Unit tests for the Program class.
/// </summary>
/// <remarks>
///     Belongs to the <c>CommandSequential</c> collection because its tests replace <c>Console.Out</c>.
/// </remarks>
[Collection("CommandSequential")]
public partial class ProgramTests
{
    /// <summary>
    ///     Regular expression to match a semantic version string.
    /// </summary>
    /// <returns>A compiled Regex that matches a semantic version string (e.g., 1.2.3 or 1.2.3-preview).</returns>
    [GeneratedRegex(@"\d+\.\d+\.\d+.*")]
    private static partial Regex VersionRegex();

    /// <summary>
    ///     Test that Program.Version is a valid version string.
    /// </summary>
    [Fact]
    public void SpdxTool_Program_Version_IsValidVersionString()
    {
        // Arrange: no setup required

        // Act
        var version = Program.Version;

        // Assert
        Assert.NotNull(version);
        Assert.False(string.IsNullOrWhiteSpace(version));
        Assert.Matches(VersionRegex(), version);
    }

    /// <summary>
    ///     Test that Program.Run with version context writes version to output.
    /// </summary>
    [Fact]
    public void SpdxTool_Program_Run_VersionContext_WritesVersion()
    {
        // Arrange
        using var context = Context.Create(["-v"]);

        // Act: capture console output
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            Program.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert
        Assert.Equal(0, context.ExitCode);
        Assert.Matches(VersionRegex(), writer.ToString());
    }

    /// <summary>
    ///     Test that Program.Run with help context writes usage to output.
    /// </summary>
    [Fact]
    public void SpdxTool_Program_Run_HelpContext_WritesUsage()
    {
        // Arrange
        using var context = Context.Create(["--help"]);

        // Act: capture console output
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            Program.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert
        Assert.Equal(0, context.ExitCode);
        var output = writer.ToString();
        Assert.Contains("Usage: spdx-tool", output);
        Assert.Contains($"{HelpCommand.ToolName} help [topic]", output);
        Assert.EndsWith(HelpCommand.Default.Footer, output.TrimEnd());
    }

    /// <summary>
    ///     Test that Main answers the help verb from the help cards before the options are parsed.
    /// </summary>
    [Fact]
    public void Program_Main_HelpVerb_PrintsHelpIndex()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);

            // Act: invoke Main with the help verb, which is not an option
            var result = Program.Main(["help"]);

            // Assert: the topic index header and a row for every root topic are printed without the banner, and the exit code is success
            var output = outWriter.ToString();
            Assert.Equal(0, result);
            Assert.Contains($"Help topics ({HelpCommand.ToolName} help <topic>):", output);
            foreach (var topic in HelpCommand.RootCardIds)
            {
                Assert.Matches($"(?m)^[ \\t]*{topic}[ \\t]{{2,}}\\S", output);
            }

            Assert.DoesNotContain($"DemaConsulting.SpdxTool {Program.Version}", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Program.Run with no arguments writes error and usage.
    /// </summary>
    [Fact]
    public void SpdxTool_Program_Run_NoArguments_WritesErrorAndUsage()
    {
        // Arrange
        using var context = Context.Create([]);

        // Act: capture console output
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            Program.Run(context);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert
        Assert.Equal(1, context.ExitCode);
        var output = writer.ToString();
        Assert.Contains("Error: Missing arguments", output);
        Assert.Contains("Usage: spdx-tool", output);
    }

    /// <summary>
    ///     Runs Program.Main and captures its console output.
    /// </summary>
    /// <param name="args">Command-line arguments for Program.Main.</param>
    /// <param name="output">The captured console output.</param>
    /// <returns>The exit code returned by Program.Main.</returns>
    private static int RunMain(string[] args, out string output)
    {
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            return Program.Main(args);
        }
        finally
        {
            Console.SetOut(originalOut);
            output = writer.ToString();
        }
    }

    /// <summary>
    ///     Test that Program.Main reports a log folder that cannot be created as an error with exit code 1.
    /// </summary>
    [Fact]
    public void Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne()
    {
        // Arrange: a file standing where the log folder would be
        var blocker = Path.Join(Path.GetTempPath(), $"spdxtool-prog-{Guid.NewGuid():N}.txt");
        File.WriteAllText(blocker, "blocker");

        try
        {
            // Act
            var exitCode = RunMain(["--log", Path.Join(blocker, "output.log"), "--version"], out var output);

            // Assert
            Assert.Equal(1, exitCode);
            Assert.Contains("Error: Cannot create log file", output);
        }
        finally
        {
            File.Delete(blocker);
        }
    }

    /// <summary>
    ///     Test that Program.Main reports an option given as the value of --log as a missing value.
    /// </summary>
    [Fact]
    public void Program_Main_LogFlagFollowedByOption_ReportsMissingValue()
    {
        // Act
        var exitCode = RunMain(["--log", "--silent"], out var output);

        // Assert: no file named --silent is created, and the error names the missing value
        Assert.Equal(1, exitCode);
        Assert.Contains("Error: Missing log output filename", output);
        Assert.False(File.Exists("--silent"));
    }

    /// <summary>
    ///     Test that IsExpectedError classifies argument, file, and data failures as expected.
    /// </summary>
    [Fact]
    public void Program_IsExpectedError_ExpectedFailure_ReturnsTrue()
    {
        // Assert: each failure type that comes from user input is expected
        Assert.True(Program.IsExpectedError(new ArgumentException("bad")));
        Assert.True(Program.IsExpectedError(new InvalidOperationException("bad")));
        Assert.True(Program.IsExpectedError(new IOException("bad")));
        Assert.True(Program.IsExpectedError(new FileNotFoundException("bad")));
        Assert.True(Program.IsExpectedError(new UnauthorizedAccessException("bad")));
        Assert.True(Program.IsExpectedError(new NotSupportedException("bad")));
        Assert.True(Program.IsExpectedError(new FormatException("bad")));
        Assert.True(Program.IsExpectedError(new InvalidDataException("bad")));
        Assert.True(Program.IsExpectedError(new System.Text.Json.JsonException("bad")));
        Assert.True(Program.IsExpectedError(new YamlDotNet.Core.YamlException("bad")));
        Assert.True(Program.IsExpectedError(new HttpRequestException("bad")));
    }

    /// <summary>
    ///     Test that IsExpectedError does not classify programming errors as expected.
    /// </summary>
    [Fact]
    public void Program_IsExpectedError_UnexpectedFailure_ReturnsFalse()
    {
        // Assert: defects are not expected failures
        Assert.False(Program.IsExpectedError(new NullReferenceException("bad")));
        Assert.False(Program.IsExpectedError(new IndexOutOfRangeException("bad")));
    }
}
