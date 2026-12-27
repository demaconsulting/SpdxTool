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

using SharpYaml;
using SharpYaml.Events;

namespace DemaConsulting.SpdxTool.Utility;

/// <summary>
///     Loads every document of a YAML text into a tree of <see cref="YamlNode"/> objects, within fixed limits.
/// </summary>
/// <remarks>
///     <para>
///         The loader reads the parsing events of SharpYaml forward, one at a time, and builds its own tree of
///         scalar, sequence and mapping nodes: the raw text of each scalar, its tag, its anchor and its marks.
///         Workflow files are therefore read as the text the author wrote, with no type resolution, and the
///         commands read their inputs by the node API they have always used.
///     </para>
///     <para>
///         The recursion is bounded by a nesting limit of <see cref="MaxNestingDepth"/> levels (a deeper document
///         would overflow the stack, which ends the process and cannot be caught), and the aliases of a document
///         may stand for at most <see cref="MaxAliasExpansion"/> nodes (an alias bomb). Both limits are fixed
///         constants, not the defaults of the library, and both fail as an ordinary <see cref="YamlException"/>
///         with a position.
///     </para>
///     <para>
///         An alias becomes the node of its anchor, so aliases are never copied; an anchor is defined once its
///         node is complete, so an alias can never refer to a node that contains it, and anchors belong to one
///         document. A key repeated in one mapping fails the load at the repeated key. Merge keys (<c>&lt;&lt;</c>)
///         are ordinary keys. Every document of the stream is read, so a defect in a later document fails the load.
///     </para>
/// </remarks>
internal static class YamlLoader
{
    /// <summary>
    ///     The fixed nesting limit, in levels of mappings and sequences.
    /// </summary>
    internal const int MaxNestingDepth = 64;

    /// <summary>
    ///     The fixed limit on the number of nodes that the aliases of a document may expand to.
    /// </summary>
    internal const long MaxAliasExpansion = 100_000;

    /// <summary>
    ///     Loads every document of the text.
    /// </summary>
    /// <remarks>
    ///     The text is parsed as a string, never as a stream, so that a byte that cannot be decoded has already
    ///     been replaced by the caller's reader and cannot make the parser throw.
    /// </remarks>
    /// <param name="text">The YAML text.</param>
    /// <returns>
    ///     The root nodes of the documents, in order; empty for an empty or comment-only stream. A document that
    ///     holds only a marker (<c>---</c>) has an empty scalar as its root.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
    /// <exception cref="YamlException">
    ///     Thrown when the text is not valid YAML, is nested beyond <see cref="MaxNestingDepth"/> levels, expands
    ///     aliases beyond <see cref="MaxAliasExpansion"/> nodes, repeats a key within one mapping, or uses an alias
    ///     with no anchor before it; the exception carries the position of the problem.
    /// </exception>
    internal static List<YamlNode> Load(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        using var reader = new StringReader(text);
        return new TreeBuilder(Parser.CreateParser(reader, MaxNestingDepth)).Read();
    }

    /// <summary>
    ///     Describes a mark for a message shown to the user, as the workflow diagnostics have always shown it.
    /// </summary>
    /// <remarks>
    ///     SharpYaml counts lines and columns from zero; the description counts them from one, and the index
    ///     (the offset of the character in the text) from zero.
    /// </remarks>
    /// <param name="mark">The mark.</param>
    /// <returns>The text <c>Line: L, Col: C, Idx: I</c>.</returns>
    internal static string Describe(Mark mark) =>
        $"Line: {mark.Line + 1}, Col: {mark.Column + 1}, Idx: {mark.Index}";

    /// <summary>
    ///     Gets what is wrong from a YAML failure, without the position that SharpYaml puts in front of it.
    /// </summary>
    /// <param name="exception">The failure.</param>
    /// <returns>The reason of the failure, or its message when it has no reason.</returns>
    internal static string Reason(YamlException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return string.IsNullOrEmpty(exception.Reason) ? exception.Message : exception.Reason;
    }

    /// <summary>
    ///     Builds the tree of every document of a text from the parsing events, within the fixed limits.
    /// </summary>
    /// <param name="parser">The event parser, before its first event.</param>
    private sealed class TreeBuilder(IParser parser)
    {
        /// <summary>
        ///     The completed nodes that carry an anchor in the current document, with the number of nodes each
        ///     stands for.
        /// </summary>
        private readonly Dictionary<string, (YamlNode Node, long Size)> _anchors = new(StringComparer.Ordinal);

        /// <summary>
        ///     The number of nodes that the aliases of the current document stand for.
        /// </summary>
        private long _expanded;

        /// <summary>
        ///     Reads the whole stream and returns the root of every document.
        /// </summary>
        /// <returns>The root nodes of the documents, in order.</returns>
        /// <exception cref="YamlException">Thrown for a defect of the text.</exception>
        public List<YamlNode> Read()
        {
            var roots = new List<YamlNode>();

            // The stream start, then each document until the end of the stream
            parser.MoveNext();
            while (parser.MoveNext() && parser.Current is DocumentStart)
            {
                _anchors.Clear();
                _expanded = 0;
                parser.MoveNext();
                roots.Add(BuildNode(out _));
            }

            return roots;
        }

        /// <summary>
        ///     Builds the node that starts at the current event and leaves the parser after it.
        /// </summary>
        /// <param name="size">The number of nodes the node stands for, aliases included.</param>
        /// <returns>The node.</returns>
        /// <exception cref="YamlException">Thrown for a defect of the text.</exception>
        private YamlNode BuildNode(out long size)
        {
            switch (parser.Current)
            {
                case Scalar scalar:
                    var scalarAnchor = scalar.Anchor;
                    var scalarNode = new YamlScalarNode(scalar.Value ?? string.Empty, scalar.Tag ?? string.Empty)
                    {
                        Start = scalar.Start,
                        End = scalar.End
                    };
                    size = 1;
                    parser.MoveNext();
                    return Register(scalarAnchor, scalarNode, size);

                case SequenceStart sequenceStart:
                    var sequenceAnchor = sequenceStart.Anchor;
                    var sequenceNode = new YamlSequenceNode(sequenceStart.Tag ?? string.Empty)
                    {
                        Start = sequenceStart.Start
                    };
                    size = 1;
                    parser.MoveNext();
                    while (parser.Current is not SequenceEnd)
                    {
                        sequenceNode.Children.Add(BuildNode(out var childSize));
                        size += childSize;
                    }

                    sequenceNode.End = parser.Current.End;
                    parser.MoveNext();
                    return Register(sequenceAnchor, sequenceNode, size);

                case MappingStart mappingStart:
                    var mappingAnchor = mappingStart.Anchor;
                    var mappingNode = new YamlMappingNode { Start = mappingStart.Start };
                    size = 1;
                    parser.MoveNext();
                    while (parser.Current is not MappingEnd)
                    {
                        var key = BuildNode(out var keySize);
                        var value = BuildNode(out var valueSize);
                        if (!mappingNode.Children.TryAdd(key, value))
                        {
                            throw new YamlException(key.Start, key.End, $"Duplicate key {key}");
                        }

                        size += keySize + valueSize;
                    }

                    mappingNode.End = parser.Current.End;
                    parser.MoveNext();
                    return Register(mappingAnchor, mappingNode, size);

                case AnchorAlias alias:
                    // An alias is not a NodeEvent, so it is handled on its own, as a key too
                    if (!_anchors.TryGetValue(alias.Value, out var target))
                    {
                        throw new YamlException(default, default, $"The anchor '{alias.Value}' does not exists");
                    }

                    _expanded += target.Size;
                    if (_expanded > MaxAliasExpansion)
                    {
                        throw new YamlException(
                            alias.Start,
                            alias.End,
                            $"Aliases expand to more than {MaxAliasExpansion} nodes, the limit of workflow files.");
                    }

                    size = target.Size;
                    parser.MoveNext();
                    return target.Node;

                default:
                    throw new InvalidOperationException($"Unexpected YAML event {parser.Current?.GetType().Name}.");
            }
        }

        /// <summary>
        ///     Defines the anchor of a completed node, when its event carried one.
        /// </summary>
        /// <remarks>
        ///     The anchor is read from the event before the parser advances, because the parser may reuse an event
        ///     object for the next event.
        /// </remarks>
        /// <typeparam name="T">The type of the node.</typeparam>
        /// <param name="anchor">The anchor of the event that started the node; null or empty when it had none.</param>
        /// <param name="node">The completed node.</param>
        /// <param name="size">The number of nodes the node stands for.</param>
        /// <returns>The node.</returns>
        private T Register<T>(string? anchor, T node, long size)
            where T : YamlNode
        {
            if (!string.IsNullOrEmpty(anchor))
            {
                _anchors[anchor] = (node, size);
            }

            return node;
        }
    }
}
