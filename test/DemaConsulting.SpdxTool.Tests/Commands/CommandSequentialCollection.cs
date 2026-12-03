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

// cspell:ignore Xunit
using Xunit;

namespace DemaConsulting.SpdxTool.Tests.Commands;

/// <summary>
///     xUnit v3 collection definition that runs, one at a time and never in parallel with other tests,
///     every test class that touches process-wide state: command tests that write fixed-name files
///     ("spdx.json", "workflow.yaml") to the working directory or set environment variables, the
///     self-test classes that change the current directory to <c>validate.tmp</c>, and the classes that
///     replace <c>Console.Out</c> (<see cref="ProgramTests"/> and the self-test tests).
/// </summary>
[CollectionDefinition("CommandSequential", DisableParallelization = true)]
public class CommandSequentialCollection { }
