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

using DemaConsulting.SpdxTool.Utility;
using SharpYaml;

namespace DemaConsulting.SpdxTool.Tests.Utility;

/// <summary>
///     Tests for the YAML loader and its node tree
/// </summary>
/// <remarks>
///     Unit tests for <see cref="YamlLoader"/> and the node types of <c>YamlNodes.cs</c>. Each test exercises
///     one behavior of the loader: the tree it builds, the raw scalar text, the documents of a stream, the
///     key and alias checks, the fixed limits, and the reasons and positions of failures.
/// </remarks>
public class YamlLoaderTests
{
    /// <summary>
    ///     Test that a mapping holding a sequence and scalars loads into the node tree
    /// </summary>
    [Fact]
    public void YamlLoader_Load_MappingSequenceAndScalars_BuildsTree()
    {
        // Arrange: a mapping with a scalar, a nested mapping and a sequence
        const string text = "name: tool\ninputs:\n  file: a.json\nitems:\n  - one\n  - two\n";

        // Act: load the text
        var document = YamlLoader.Load(text);

        // Assert: the root is a mapping that holds each node type in order
        var root = Assert.IsType<YamlMappingNode>(document);
        var inputs = Assert.IsType<YamlMappingNode>(root.Children["inputs"]);
        var items = Assert.IsType<YamlSequenceNode>(root.Children["items"]);
        Assert.Multiple(
            () => Assert.Equal("tool", Assert.IsType<YamlScalarNode>(root.Children["name"]).Value),
            () => Assert.Equal("a.json", inputs.Children["file"].ToString()),
            () => Assert.Equal(["one", "two"], items.Children.Select(child => child.ToString())),
            () => Assert.Equal(["name", "inputs", "items"], root.Children.Keys.Select(key => key.ToString())));
    }

    /// <summary>
    ///     Test that every scalar keeps the text that was written, whatever its spelling or style
    /// </summary>
    [Fact]
    public void YamlLoader_Load_ScalarSpellings_KeepRawText()
    {
        // Arrange: null spellings, an empty value, booleans, numbers, and quoted and block scalars
        const string text = "a: ~\nb: null\nc:\nd: yes\ne: 010\nf: 1.10\ng: \"q\"\nh: 'r'\ni: |\n  l1\n  l2\n";

        // Act: load the text
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load(text));
        string Value(string key) => root.Children[key].ToString();

        // Assert: the text is exactly what was written
        Assert.Multiple(
            () => Assert.Equal("~", Value("a")),
            () => Assert.Equal("null", Value("b")),
            () => Assert.Equal(string.Empty, Value("c")),
            () => Assert.Equal("yes", Value("d")),
            () => Assert.Equal("010", Value("e")),
            () => Assert.Equal("1.10", Value("f")),
            () => Assert.Equal("q", Value("g")),
            () => Assert.Equal("r", Value("h")),
            () => Assert.Equal("l1\nl2\n", Value("i")));
    }

    /// <summary>
    ///     Test that a second document is an error at the place where it starts, whatever it holds
    /// </summary>
    [Theory]
    [InlineData("a: 1\n---\nb: 2\n", 1, 0, 5)]
    [InlineData("a: 1\n...\n---\nb: 2\n", 2, 0, 9)]
    [InlineData("a: 1\n---\n", 1, 0, 5)]
    [InlineData("---\na: 1\n---\n[unclosed\n", 2, 0, 9)]
    [InlineData("a: &x 1\n---\nb: *x\n", 1, 0, 8)]
    public void YamlLoader_Load_SecondDocument_ThrowsAtItsStart(string text, int line, int column, int index)
    {
        // Act: load text that holds a second document: valid, empty, malformed, or aliasing the first
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(text));

        // Assert: the error is at the start of the second document, before its content is read
        Assert.Multiple(
            () => Assert.Equal("Expected 'StreamEnd', got 'DocumentStart'", failure.Reason),
            () => Assert.Equal(line, failure.Start.Line),
            () => Assert.Equal(column, failure.Start.Column),
            () => Assert.Equal(index, failure.Start.Index));
    }

    /// <summary>
    ///     Test that explicit document markers around one document are still one document
    /// </summary>
    [Fact]
    public void YamlLoader_Load_DocumentMarkers_AreOneDocument()
    {
        // Act: load one document with a start and an end marker
        var root = YamlLoader.Load("---\na: 1\n...\n");

        // Assert: the document is the mapping
        Assert.Equal("1", Assert.IsType<YamlMappingNode>(root).Children["a"].ToString());
    }

    /// <summary>
    ///     Test that a tag outside the YAML Core schema is an error at the tagged node
    /// </summary>
    [Theory]
    [InlineData("a: !foo x\n", "!foo", 0, 3)]
    [InlineData("a: !!timestamp 2001-01-01\n", "tag:yaml.org,2002:timestamp", 0, 3)]
    [InlineData("a: !!binary aGk=\n", "tag:yaml.org,2002:binary", 0, 3)]
    [InlineData("a: !!set {x}\n", "tag:yaml.org,2002:set", 0, 3)]
    [InlineData("a: !custom\n  b: 1\n", "!custom", 0, 3)]
    [InlineData("!!pairs\na: 1\n", "tag:yaml.org,2002:pairs", 0, 0)]
    public void YamlLoader_Load_TagOutsideCoreSchema_ThrowsAtNode(string text, string tag, int line, int column)
    {
        // Act: load text with a tag that the Core schema does not define
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(text));

        // Assert: the error names the tag and is at the tagged node
        Assert.Multiple(
            () => Assert.Equal($"Encountered an unresolved tag '{tag}'", failure.Reason),
            () => Assert.Equal(line, failure.Start.Line),
            () => Assert.Equal(column, failure.Start.Column));
    }

    /// <summary>
    ///     Test that a Core tag that does not match its value is an error, so a tag never converts a value
    /// </summary>
    [Theory]
    [InlineData("!!int abc")]
    [InlineData("!!int 1_000")]
    [InlineData("!!int 0b11")]
    [InlineData("!!int 1:30")]
    [InlineData("!!int ''")]
    [InlineData("!!int 1.5")]
    [InlineData("!!bool yes")]
    [InlineData("!!bool on")]
    [InlineData("!!bool 'tRuE'")]
    [InlineData("!!float 1_0.5")]
    [InlineData("!!float abc")]
    [InlineData("!!null x")]
    [InlineData("!!seq x")]
    [InlineData("!!map x")]
    [InlineData("!!seq {a: b}")]
    [InlineData("!!map [a]")]
    public void YamlLoader_Load_CoreTagNotMatchingValue_ThrowsAtValue(string value)
    {
        // Act: load a value with a Core tag that its text does not fit
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load($"a: {value}\n"));

        // Assert: the error says that the tag does not match, and is at the value
        Assert.Multiple(
            () => Assert.Contains("does not match the value", failure.Reason, StringComparison.Ordinal),
            () => Assert.Equal(0, failure.Start.Line),
            () => Assert.Equal(3, failure.Start.Column));
    }

    /// <summary>
    ///     Test that a Core tag on a value that fits it is accepted and the written text is kept
    /// </summary>
    [Theory]
    [InlineData("!!str 123", "123")]
    [InlineData("!!str true", "true")]
    [InlineData("!!str", "")]
    [InlineData("!!int 123", "123")]
    [InlineData("!!int 0x1F", "0x1F")]
    [InlineData("!!int '42'", "42")]
    [InlineData("!!bool true", "true")]
    [InlineData("!!bool FALSE", "FALSE")]
    [InlineData("!!float 1.5e3", "1.5e3")]
    [InlineData("!!float 12", "12")]
    [InlineData("!!float .inf", ".inf")]
    [InlineData("!!null ~", "~")]
    [InlineData("!!null", "")]
    public void YamlLoader_Load_CoreTagMatchingValue_KeepsWrittenText(string value, string expected)
    {
        // Act: load a value with a Core tag that its text fits
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load($"a: {value}\n"));

        // Assert: the tag did not convert the text
        Assert.Equal(expected, root.Children["a"].ToString());
    }

    /// <summary>
    ///     Test that a Core collection tag on a collection that fits it, and a tag on a key, are accepted
    /// </summary>
    [Fact]
    public void YamlLoader_Load_CoreTagsOnCollectionsAndKeys_AreAccepted()
    {
        // Act: load tags that fit: a mapping, a string key, and a sequence value
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load("!!map\n!!str a: !!map\n  b: !!seq [1]\n"));

        // Assert: the nodes are loaded
        var a = Assert.IsType<YamlMappingNode>(root.Children.Single().Value);
        Assert.IsType<YamlSequenceNode>(a.Children["b"]);
    }

    /// <summary>
    ///     Test that an empty or comment-only stream has no document
    /// </summary>
    [Fact]
    public void YamlLoader_Load_EmptyStream_ReturnsNull()
    {
        // Act / Assert: an empty text and a comment-only text hold no document
        Assert.Multiple(
            () => Assert.Null(YamlLoader.Load(string.Empty)),
            () => Assert.Null(YamlLoader.Load("# only a comment\n")));
    }

    /// <summary>
    ///     Test that a null text is rejected
    /// </summary>
    [Fact]
    public void YamlLoader_Load_NullText_ThrowsArgumentNullException()
    {
        // Act / Assert: a null text is refused before any parsing
        Assert.Throws<ArgumentNullException>(() => YamlLoader.Load(null!));
    }

    /// <summary>
    ///     Test that a key repeated in one mapping fails at the repeated key
    /// </summary>
    [Fact]
    public void YamlLoader_Load_DuplicateKey_ThrowsAtRepeatedKey()
    {
        // Act: load a mapping that repeats a key on its third line
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: 1\nb: 2\na: 3\n"));

        // Assert: the reason names the key and the position is the repeated key (zero-based line 2, column 0)
        Assert.Multiple(
            () => Assert.Equal("Duplicate key a", failure.Reason),
            () => Assert.Equal(2, failure.Start.Line),
            () => Assert.Equal(0, failure.Start.Column),
            () => Assert.Equal("Line: 3, Col: 1, Idx: 10", YamlLoader.Describe(failure.Start)));
    }

    /// <summary>
    ///     Test that quoted and plain keys with the same text repeat each other, and that a tag tells keys apart
    /// </summary>
    [Fact]
    public void YamlLoader_Load_QuotedAndTaggedKeys_CompareByTagAndText()
    {
        // Act: a quoted key repeats a plain key; a tagged key is another key
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: 1\n\"a\": 2\n"));
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load("a: 1\n!!str a: 2\n"));

        // Assert: the quoted key is a repeat, the tagged key is kept separately and is not found by the plain text
        Assert.Multiple(
            () => Assert.Equal("Duplicate key a", failure.Reason),
            () => Assert.Equal(2, root.Children.Count),
            () => Assert.Equal("1", root.Children["a"].ToString()));
    }

    /// <summary>
    ///     Test that an alias used as a mapping key still reaches the repeated-key check
    /// </summary>
    [Fact]
    public void YamlLoader_Load_AliasKey_StillChecksDuplicateKey()
    {
        // Arrange: an anchored key on line 2 and the alias of it used as a second key
        const string text = "x: 0\n&k key: 1\n*k : 2\n";

        // Act: load the text
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(text));

        // Assert: the repeat is reported at the anchor that the alias stands for
        Assert.Multiple(
            () => Assert.Equal("Duplicate key key", failure.Reason),
            () => Assert.Equal(1, failure.Start.Line));
    }

    /// <summary>
    ///     Test that a sequence used as a key repeats by content
    /// </summary>
    [Fact]
    public void YamlLoader_Load_SequenceKeyRepeated_ThrowsByContent()
    {
        // Act: load a mapping whose two complex keys are the same sequence
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("? [a, b]\n: 1\n? [a, b]\n: 2\n"));

        // Assert: the reason describes the key in flow style
        Assert.Equal("Duplicate key [ a, b ]", failure.Reason);
    }

    /// <summary>
    ///     Test that an alias becomes the node of its anchor, and that a redefined anchor is replaced
    /// </summary>
    [Fact]
    public void YamlLoader_Load_Alias_IsTheNodeOfItsAnchor()
    {
        // Arrange: an anchored sequence used twice, and an anchor defined twice
        const string text = "a: &s [x, y]\nb: *s\nc: &t first\nd: &t second\ne: *t\n";

        // Act: load the text
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load(text));

        // Assert: the alias is the same node, and the later anchor wins
        Assert.Multiple(
            () => Assert.Same(root.Children["a"], root.Children["b"]),
            () => Assert.Equal("second", root.Children["e"].ToString()));
    }

    /// <summary>
    ///     Test that an alias whose anchor is not defined earlier in its document fails at the start of the text
    /// </summary>
    [Fact]
    public void YamlLoader_Load_UnknownAlias_ThrowsAtStartOfText()
    {
        // Act: load an alias with no anchor, and an alias before its anchor
        var unknown = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: *x\n"));
        var forward = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: *x\nb: &x 1\n"));

        // Assert: each fails with the same reason at the start of the text
        Assert.Multiple(
            () => Assert.Equal("The anchor 'x' does not exists", unknown.Reason),
            () => Assert.Equal("The anchor 'x' does not exists", forward.Reason),
            () => Assert.Equal("Line: 1, Col: 1, Idx: 0", YamlLoader.Describe(unknown.Start)));
    }

    /// <summary>
    ///     Test that an anchor is defined only once its node is complete
    /// </summary>
    [Fact]
    public void YamlLoader_Load_AliasInsideItsOwnAnchor_Throws()
    {
        // Act: load a sequence that holds an alias of itself
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: &s [*s]\n"));

        // Assert: the alias is unknown, so no cyclic tree is ever built
        Assert.Equal("The anchor 's' does not exists", failure.Reason);
    }

    /// <summary>
    ///     Test that a merge key is an error at the key, so it is never ignored without notice
    /// </summary>
    [Fact]
    public void YamlLoader_Load_MergeKey_ThrowsAtKey()
    {
        // Act: load a mapping with a merge key whose value is an alias
        var failure = Assert.ThrowsAny<YamlException>(
            () => YamlLoader.Load("base: &b {x: 1}\nsub:\n  <<: *b\n"));
        var quoted = YamlLoader.Load("'<<': 1\n");

        // Assert: the merge key is refused with its position; a quoted key is only text
        Assert.Multiple(
            () => Assert.Equal("Merge keys (<<) are not supported", failure.Reason),
            () => Assert.Equal("Line: 3, Col: 3, Idx: 23", YamlLoader.Describe(failure.Start)),
            () => Assert.Equal("1", Assert.IsType<YamlMappingNode>(quoted).Children["<<"].ToString()));
    }

    /// <summary>
    ///     Test that a document nested to the limit loads and a deeper one fails with a position
    /// </summary>
    [Fact]
    public void YamlLoader_Load_NestingLimit_LoadsToLimitAndRefusesDeeper()
    {
        // Arrange: a flow sequence nested to the limit and one level deeper
        var atLimit = new string('[', YamlLoader.MaxNestingDepth) + new string(']', YamlLoader.MaxNestingDepth);
        var tooDeep = new string('[', YamlLoader.MaxNestingDepth + 1) + new string(']', YamlLoader.MaxNestingDepth + 1);

        // Act: load both
        var loaded = YamlLoader.Load(atLimit);
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(tooDeep));

        // Assert: the first loads, the second fails with a position and not with a crash
        Assert.Multiple(
            () => Assert.IsType<YamlSequenceNode>(loaded),
            () => Assert.Contains("nesting depth", failure.Reason, StringComparison.Ordinal),
            () => Assert.Equal(0, failure.Start.Line),
            () => Assert.True(failure.Start.Column > 0));
    }

    /// <summary>
    ///     Test that a nesting of a hundred thousand levels fails cleanly
    /// </summary>
    [Fact]
    public void YamlLoader_Load_NestingOneHundredThousand_FailsWithoutStackOverflow()
    {
        // Arrange: flow nesting far beyond anything a stack can hold
        var text = new string('[', 100_000);

        // Act / Assert: an ordinary failure, and the test process survives
        Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(text));
    }

    /// <summary>
    ///     Test that aliases that expand beyond the limit fail at the alias that exceeds it
    /// </summary>
    [Fact]
    public void YamlLoader_Load_AliasExpansionBeyondLimit_Throws()
    {
        // Arrange: five levels of ten aliases each expand to more than 100,000 nodes
        var text = "a: &a [x, x, x, x, x, x, x, x, x, x]\n" +
                   string.Concat(new[] { "b", "c", "d", "e" }.Zip(new[] { "a", "b", "c", "d" }, (name, previous) =>
                       $"{name}: &{name} [{string.Join(", ", Enumerable.Repeat($"*{previous}", 10))}]\n"));

        // Act: load the text
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load(text));

        // Assert: the reason names the limit and the failure is on the line of the alias that exceeded it
        Assert.Multiple(
            () => Assert.Contains("100000", failure.Reason, StringComparison.Ordinal),
            () => Assert.Equal(4, failure.Start.Line));
    }

    /// <summary>
    ///     Test that aliases within the limit load
    /// </summary>
    [Fact]
    public void YamlLoader_Load_AliasExpansionWithinLimit_Loads()
    {
        // Arrange: three levels of ten aliases each expand to about a thousand nodes
        const string text = "a: &a [x, x, x, x, x, x, x, x, x, x]\n" +
                            "b: &b [*a, *a, *a, *a, *a, *a, *a, *a, *a, *a]\n" +
                            "c: [*b, *b, *b, *b, *b, *b, *b, *b, *b, *b]\n";

        // Act / Assert: the text loads
        Assert.NotNull(YamlLoader.Load(text));
    }

    /// <summary>
    ///     Test that a syntax error carries a reason and a position
    /// </summary>
    [Fact]
    public void YamlLoader_Load_SyntaxError_ReportsReasonAndPosition()
    {
        // Act: load a flow sequence that is never closed
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("steps: [\n"));

        // Assert: a reason without the position of the library, and a one-based description of the mark
        Assert.Multiple(
            () => Assert.False(string.IsNullOrEmpty(YamlLoader.Reason(failure))),
            () => Assert.Equal(failure.Reason, YamlLoader.Reason(failure)),
            () => Assert.StartsWith("Line: 2, Col: 1, ", YamlLoader.Describe(failure.Start), StringComparison.Ordinal));
    }

    /// <summary>
    ///     Test that a control character outside the YAML character set fails with a position
    /// </summary>
    [Fact]
    public void YamlLoader_Load_ControlCharacter_ThrowsWithPosition()
    {
        // Act: load a scalar that holds U+0001
        var failure = Assert.ThrowsAny<YamlException>(() => YamlLoader.Load("a: b\u0001c\n"));

        // Assert: the failure names the character set and the position of the character
        Assert.Multiple(
            () => Assert.Contains("character set", failure.Reason, StringComparison.Ordinal),
            () => Assert.Equal(0, failure.Start.Line),
            () => Assert.Equal(4, failure.Start.Column));
    }

    /// <summary>
    ///     Test that the reason of a failure without a reason is its message
    /// </summary>
    [Fact]
    public void YamlLoader_Reason_FailureWithoutReason_ReturnsMessage()
    {
        // Arrange: a failure created from a message only
        var failure = new YamlException("plain message");

        // Act / Assert: the message is the reason, and a null failure is refused
        Assert.Multiple(
            () => Assert.Equal(failure.Message, YamlLoader.Reason(failure)),
            () => Assert.Throws<ArgumentNullException>(() => YamlLoader.Reason(null!)));
    }

    /// <summary>
    ///     Test that a node keeps the marks of its start and end
    /// </summary>
    [Fact]
    public void YamlLoader_Load_Nodes_KeepStartAndEndMarks()
    {
        // Act: load a mapping whose second entry starts on the second line
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load("a: 1\nb: [x]\n"));
        var sequence = root.Children["b"];

        // Assert: the marks are zero-based as SharpYaml counts them
        Assert.Multiple(
            () => Assert.Equal(0, root.Start.Line),
            () => Assert.Equal(1, sequence.Start.Line),
            () => Assert.Equal(3, sequence.Start.Column),
            () => Assert.True(sequence.End.Column > sequence.Start.Column));
    }

    /// <summary>
    ///     Test that the nodes describe themselves in flow style
    /// </summary>
    [Fact]
    public void YamlNode_ToString_DescribesNodeInFlowStyle()
    {
        // Arrange: a scalar, an empty sequence and mapping, and nested collections
        var root = Assert.IsType<YamlMappingNode>(YamlLoader.Load("a: [x, {k: v}]\nb: []\nc: {}\n"));

        // Act / Assert: scalars are their text, collections are flow style with a space inside the brackets
        Assert.Multiple(
            () => Assert.Equal("[ x, { { k, v } } ]", root.Children["a"].ToString()),
            () => Assert.Equal("[  ]", root.Children["b"].ToString()),
            () => Assert.Equal("{  }", root.Children["c"].ToString()),
            () => Assert.Equal("{ { a, [ x, { { k, v } } ] }, { b, [  ] }, { c, {  } } }", root.ToString()));
    }

    /// <summary>
    ///     Test that a node tree can be built in code, as the tests of the commands do
    /// </summary>
    [Fact]
    public void YamlMappingNode_CollectionInitializer_AddsEntriesLookedUpByString()
    {
        // Arrange: a mapping built with the collection initializer, string keys and a nested node
        var inputs = new YamlMappingNode { { "output", "my-var" } };
        var step = new YamlMappingNode { { "inputs", inputs }, { "command", "set-variable" } };
        var list = new YamlSequenceNode { "one", "two" };

        // Act / Assert: string keys find the entries, a repeated key is refused, and the marks are the defaults
        Assert.Multiple(
            () => Assert.Same(inputs, step.Children["inputs"]),
            () => Assert.Equal("set-variable", step.Children["command"].ToString()),
            () => Assert.Equal(["one", "two"], list.Select(child => child.ToString())),
            () => Assert.Throws<ArgumentException>(() => step.Add("command", "again")),
            () => Assert.Equal("Line: 1, Col: 1, Idx: 0", YamlLoader.Describe(step.Start)));
    }
}
