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

using System.Reflection;
using System.Text.Json;
using DemaConsulting.SpdxTool.Commands;
using YamlDotNet.Core;
using Validate = DemaConsulting.SpdxTool.SelfTest.Validate;

namespace DemaConsulting.SpdxTool;

/// <summary>
///     Entry point and top-level dispatcher for the SPDX tool command-line application.
/// </summary>
/// <remarks>
///     First offers the arguments to <see cref="HelpCommand"/>, which answers <c>help</c> from the help
///     cards. Otherwise constructs a Context from the command-line arguments and dispatches execution to
///     the version reporter, usage printer, self-validation suite, or the matching registered command. All
///     mutable runtime state is held in Context so Program methods are stateless and independently testable.
/// </remarks>
public static class Program
{
    /// <summary>
    ///     Gets the version of this assembly.
    /// </summary>
    /// <remarks>
    ///     Reads <see cref="AssemblyInformationalVersionAttribute"/> from the entry assembly at
    ///     startup. Falls back to <c>"Unknown"</c> when the attribute is absent (e.g., in unit-test
    ///     host processes). The value is determined once at class initialization and is read-only
    ///     thereafter.
    /// </remarks>
    public static readonly string Version =
        typeof(Program)
            .Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? "Unknown";

    /// <summary>
    ///     Application entry point
    /// </summary>
    /// <param name="args">Command-line arguments. May be empty (triggers error and usage output); must not be null.</param>
    /// <returns>
    ///     The exit code: the exit code of the help command when it answered, otherwise
    ///     context.ExitCode (1 if any errors were recorded, 0 otherwise), or 1 when the arguments are invalid.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         The <c>help</c> command is answered first, by <see cref="HelpCommand"/>, before the
    ///         command-line options are parsed, so the banner, <c>--silent</c>, and <c>--log</c> do not
    ///         apply to it. Its exit code is returned as is.
    ///     </para>
    ///     <para>
    ///         Expected failures (see <see cref="IsExpectedError"/>), such as the
    ///         InvalidOperationException from Context.Create for a missing argument or invalid depth,
    ///         are reported as 'Error: {message}' with exit code 1. All other unhandled exceptions are
    ///         reported (message only, no stack trace) and re-thrown.
    ///     </para>
    /// </remarks>
    public static int Main(string[] args)
    {
        try
        {
            // Answer the help command before the options are parsed
            if (HelpCommand.Default.TryRun(args, out var helpExitCode))
            {
                return helpExitCode;
            }

            using var context = Context.Create(args);
            Run(context);
            return context.ExitCode;
        }
        catch (Exception e) when (IsExpectedError(e))
        {
            // Report expected failures (bad arguments, file or data problems) and return error code
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {e.Message}");
            Console.ResetColor();
            return 1;
        }
        catch (Exception e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {e.Message}");
            Console.ResetColor();
            throw;
        }
    }

    /// <summary>
    ///     Determines whether an exception is an expected failure that is reported as a plain error.
    /// </summary>
    /// <param name="ex">The exception to classify. Must not be null.</param>
    /// <returns>
    ///     <see langword="true"/> for argument and operation errors, file-system errors
    ///     (<see cref="IOException"/> and its subclasses, <see cref="UnauthorizedAccessException"/>,
    ///     <see cref="NotSupportedException"/>), bad-data errors (<see cref="FormatException"/>,
    ///     <see cref="InvalidDataException"/>, <see cref="JsonException"/>, <see cref="YamlException"/>), and
    ///     network errors (<see cref="HttpRequestException"/>); otherwise <see langword="false"/>.
    /// </returns>
    /// <remarks>
    ///     These failures come from what the user supplied (arguments, files, SPDX JSON, workflow YAML,
    ///     or a workflow URL), so a one-line <c>Error:</c> message and exit code 1 serve the user better
    ///     than a stack trace. Stateless and thread-safe.
    /// </remarks>
    internal static bool IsExpectedError(Exception ex) =>
        ex is ArgumentException
            or InvalidOperationException
            or IOException
            or UnauthorizedAccessException
            or NotSupportedException
            or FormatException
            or InvalidDataException
            or JsonException
            or YamlException
            or HttpRequestException;

    /// <summary>
    ///     Run the program context
    /// </summary>
    /// <param name="context">Program context</param>
    /// <remarks>
    ///     Each call to context.WriteError increments the error counter; the caller should check
    ///     context.ExitCode after Run returns to determine whether any errors occurred.
    ///     CommandUsageException is caught, reported as <c>Error: {message}</c>, and usage
    ///     information is printed; CommandErrorException is caught and reported as
    ///     <c>Error: {message}</c> without printing usage. An expected failure (see <see cref="IsExpectedError"/>)
    ///     is reported as <c>Error: {message}</c>. Any other exception is caught and reported via
    ///     context.WriteError using ex.ToString() — which includes the full stack trace — so
    ///     that unexpected failures during command execution produce diagnostic output useful
    ///     for debugging in CI environments.
    /// </remarks>
    public static void Run(Context context)
    {
        // Handle version query
        if (context.Version)
        {
            context.WriteLine(Version);
            return;
        }

        // Print version banner
        context.WriteLine($"DemaConsulting.SpdxTool {Version}\n");

        // Handle help query
        if (context.Help)
        {
            PrintUsage(context);
            return;
        }

        // Handle self-validation
        if (context.Validate)
        {
            Validate.Run(context);
            return;
        }

        // Handle missing arguments
        if (context.Arguments.Count == 0)
        {
            context.WriteError("Error: Missing arguments");
            PrintUsage(context);
            return;
        }

        try
        {
            var command = context.Arguments.First();
            if (CommandsRegistry.Commands.TryGetValue(command, out var entry))
            {
                // Run the command
                entry.Instance.Run(context, [.. context.Arguments.Skip(1)]);
            }
            else
            {
                // Report unknown command
                context.WriteError($"Error: Unknown command '{command}'");
                PrintUsage(context);
            }
        }
        catch (CommandUsageException ex)
        {
            // Report usage exception and usage information
            context.WriteError($"Error: {ex.Message}");
            PrintUsage(context);
        }
        catch (CommandErrorException ex)
        {
            // Report error exception
            context.WriteError($"Error: {ex.Message}");
        }
        catch (Exception ex) when (IsExpectedError(ex))
        {
            // Report expected failures (file or data problems) as a plain error
            context.WriteError($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Report unknown exception
            context.WriteError(ex.ToString());
        }
    }

    /// <summary>
    ///     Print usage information, ending with a pointer to the built-in help topics
    /// </summary>
    /// <param name="context">Program context</param>
    /// <remarks>
    ///     Shared by multiple error paths (missing arguments, unknown command, usage exception)
    ///     and the help flag handler so that usage output is consistent regardless of the trigger.
    /// </remarks>
    public static void PrintUsage(Context context)
    {
        context.WriteLine(
            $"""
            Usage: {HelpCommand.ToolName} [options] <command> [arguments]
                   {HelpCommand.ToolName} help [topic]

            Options:
              -h, -?, --help                           Show this help message and exit
              -v, --version                            Show version information and exit
              -l, --log <log-file>                     Log output to file
              -s, --silent                             Silence console output
                  --validate                           Perform self-validation
              -r, --result <file>                      Self-validation result file (.trx or .xml for JUnit)
                  --depth <level>                      Self-validation report depth level

            Commands:
            """);
        foreach (var command in CommandsRegistry.Commands.Values)
        {
            context.WriteLine($"  {command.CommandLine,-40} {command.Summary}");
        }

        context.WriteLine("");
        context.WriteLine(HelpCommand.Default.Footer);
    }
}
