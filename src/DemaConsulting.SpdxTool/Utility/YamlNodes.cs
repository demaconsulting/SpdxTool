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

using System.Collections;
using System.Text;
using SharpYaml;

namespace DemaConsulting.SpdxTool.Utility;

/// <summary>
///     A node of the tree that <see cref="YamlLoader"/> builds from the parsing events of a YAML text.
/// </summary>
/// <remarks>
///     The tree holds the raw text of every scalar, whatever its style, so a workflow step reads
///     every value as the text the author wrote. A node keeps the zero-based marks of SharpYaml;
///     <see cref="YamlLoader.Describe(Mark)"/> converts them to the one-based line and column that
///     the diagnostics show.
/// </remarks>
public abstract class YamlNode
{
    /// <summary>
    ///     Gets the mark where the node starts. A node that an alias refers to keeps the mark of its anchor.
    /// </summary>
    public Mark Start { get; internal set; }

    /// <summary>
    ///     Gets the mark where the node ends.
    /// </summary>
    public Mark End { get; internal set; }

    /// <summary>
    ///     Converts the text of a scalar into a scalar node, so that a mapping can be searched by a string key.
    /// </summary>
    /// <param name="value">The text of the scalar.</param>
    /// <returns>A scalar node without an explicit tag.</returns>
    public static implicit operator YamlNode(string value) => new YamlScalarNode(value);

    /// <summary>
    ///     Describes the node in flow style: the text of a scalar, <c>[ a, b ]</c> for a sequence and
    ///     <c>{ { k, v } }</c> for a mapping.
    /// </summary>
    /// <returns>The description of the node.</returns>
    public abstract override string ToString();
}

/// <summary>
///     A scalar node: the raw text of the scalar, whatever its style, and its tag.
/// </summary>
public sealed class YamlScalarNode : YamlNode
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="YamlScalarNode"/> class without an explicit tag.
    /// </summary>
    /// <param name="value">The text of the scalar.</param>
    public YamlScalarNode(string value)
        : this(value, string.Empty)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="YamlScalarNode"/> class.
    /// </summary>
    /// <param name="value">The text of the scalar.</param>
    /// <param name="tag">The explicit tag of the scalar; empty when it has none.</param>
    public YamlScalarNode(string value, string tag)
    {
        Value = value;
        Tag = tag;
    }

    /// <summary>
    ///     Gets the text of the scalar; empty for a scalar with no text.
    /// </summary>
    public string Value { get; }

    /// <summary>
    ///     Gets the explicit tag of the scalar; empty when it has none.
    /// </summary>
    public string Tag { get; }

    /// <inheritdoc />
    public override string ToString() => Value;
}

/// <summary>
///     A sequence node: its child nodes in document order and its tag.
/// </summary>
public sealed class YamlSequenceNode : YamlNode, IEnumerable<YamlNode>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="YamlSequenceNode"/> class without an explicit tag.
    /// </summary>
    public YamlSequenceNode()
        : this(string.Empty)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="YamlSequenceNode"/> class.
    /// </summary>
    /// <param name="tag">The explicit tag of the sequence; empty when it has none.</param>
    public YamlSequenceNode(string tag)
    {
        Tag = tag;
    }

    /// <summary>
    ///     Gets the explicit tag of the sequence; empty when it has none.
    /// </summary>
    public string Tag { get; }

    /// <summary>
    ///     Gets the child nodes in document order.
    /// </summary>
    public List<YamlNode> Children { get; } = [];

    /// <summary>
    ///     Adds a child node at the end of the sequence.
    /// </summary>
    /// <param name="child">The child node.</param>
    public void Add(YamlNode child) => Children.Add(child);

    /// <inheritdoc />
    public IEnumerator<YamlNode> GetEnumerator() => Children.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    public override string ToString() => $"[ {string.Join(", ", Children.Select(child => child.ToString()))} ]";
}

/// <summary>
///     A mapping node: its entries in document order, looked up by key.
/// </summary>
public sealed class YamlMappingNode : YamlNode, IEnumerable<KeyValuePair<YamlNode, YamlNode>>
{
    /// <summary>
    ///     Gets the entries in document order. Keys compare by <see cref="YamlNodeComparer"/>, so a key
    ///     repeated in one mapping is detected while the tree is built.
    /// </summary>
    public Dictionary<YamlNode, YamlNode> Children { get; } = new(YamlNodeComparer.Instance);

    /// <summary>
    ///     Adds an entry at the end of the mapping.
    /// </summary>
    /// <param name="key">The key node.</param>
    /// <param name="value">The value node.</param>
    /// <exception cref="ArgumentException">Thrown when the mapping already has the key.</exception>
    public void Add(YamlNode key, YamlNode value) => Children.Add(key, value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<YamlNode, YamlNode>> GetEnumerator() => Children.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    public override string ToString()
    {
        var builder = new StringBuilder("{ ");
        var first = true;
        foreach (var (key, value) in Children)
        {
            if (!first)
            {
                builder.Append(", ");
            }

            first = false;
            builder.Append("{ ").Append(key).Append(", ").Append(value).Append(" }");
        }

        return builder.Append(" }").ToString();
    }
}

/// <summary>
///     Compares nodes as mapping keys: scalars by tag and text, sequences by tag and children, and
///     mappings by identity (an alias of a mapping is the same mapping).
/// </summary>
public sealed class YamlNodeComparer : IEqualityComparer<YamlNode>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="YamlNodeComparer"/> class.
    /// </summary>
    private YamlNodeComparer()
    {
    }

    /// <summary>
    ///     Gets the shared instance.
    /// </summary>
    public static YamlNodeComparer Instance { get; } = new();

    /// <summary>
    ///     Determines whether two nodes are the same mapping key.
    /// </summary>
    /// <param name="x">The first node.</param>
    /// <param name="y">The second node.</param>
    /// <returns><see langword="true"/> when the nodes are the same key.</returns>
    public bool Equals(YamlNode? x, YamlNode? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        switch (x)
        {
            case YamlScalarNode xs when y is YamlScalarNode ys:
                return string.Equals(xs.Tag, ys.Tag, StringComparison.Ordinal)
                       && string.Equals(xs.Value, ys.Value, StringComparison.Ordinal);

            case YamlSequenceNode xq when y is YamlSequenceNode yq:
                return string.Equals(xq.Tag, yq.Tag, StringComparison.Ordinal)
                       && xq.Children.Count == yq.Children.Count
                       && xq.Children.Zip(yq.Children).All(pair => Equals(pair.First, pair.Second));

            default:
                return false;
        }
    }

    /// <summary>
    ///     Gets a hash code that is equal for nodes that <see cref="Equals(YamlNode?, YamlNode?)"/>
    ///     treats as the same key.
    /// </summary>
    /// <param name="obj">The node.</param>
    /// <returns>The hash code.</returns>
    public int GetHashCode(YamlNode obj)
    {
        switch (obj)
        {
            case YamlScalarNode scalar:
                return HashCode.Combine(scalar.Tag, scalar.Value);

            case YamlSequenceNode sequence:
                var hash = new HashCode();
                hash.Add(sequence.Tag);
                foreach (var child in sequence.Children)
                {
                    hash.Add(GetHashCode(child));
                }

                return hash.ToHashCode();

            default:
                return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }
    }
}
