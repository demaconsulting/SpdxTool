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
///     every test class that touches process-wide state: classes that read or write files relative to
///     the current directory (command, log, integration, and SPDX helper tests), set environment
///     variables, change the current directory (the self-test classes, through <c>validate.tmp</c>), or
///     write to or replace <c>Console.Out</c> in-process (<see cref="ProgramTests"/>,
///     <see cref="ContextTests"/>, and the self-test tests). Classes that only start the tool out of
///     process without fixed relative paths, or touch none of this state, stay outside it.
/// </summary>
[CollectionDefinition("CommandSequential", DisableParallelization = true)]
public class CommandSequentialCollection { }
