### YamlLoader

![YamlLoader Structure](UtilityView.svg)

#### Purpose

YamlLoader loads the document of a workflow YAML text into a tree of scalar, sequence, and mapping nodes. It
reads the parsing events of SharpYaml forward, one at a time, and builds its own nodes from them, so that every
workflow step reads its inputs as the text the author wrote and reports a problem at the position of its step. The
unit lives in `YamlLoader.cs`; the node types it builds are in `YamlNodes.cs`. The text is read as strict YAML 1.2
with the Core schema and is never relaxed or pre-processed.

#### Data Model

The node types are public because the `Command` base class takes a `YamlMappingNode` in its public contract.

- `YamlNode` - abstract base with the zero-based `Start` and `End` marks of SharpYaml, an implicit conversion from
  `string` (a scalar without a tag, so a mapping is searched by a string key), and a flow-style `ToString`.
- `YamlScalarNode` - the raw `Value` text (empty for a scalar with no text) and the `Tag` (empty when it has none).
- `YamlSequenceNode` - the `Children` in document order, and the `Tag`.
- `YamlMappingNode` - the `Children` dictionary in document order, keyed by `YamlNodeComparer`.
- `YamlNodeComparer` - compares keys: scalars by tag and text, sequences by tag and children, and mappings by
  identity.

#### Key Methods

**Load(string)**: Loads the document of the text.

- *Parameters*: `string text` - the YAML text; never a stream, so that a byte that cannot be decoded has already
  been replaced by the caller's reader.
- *Returns*: `YamlNode?` - the root node of the document; null for an empty or comment-only text. A document that
  holds only a marker has an empty scalar as its root.
- *Access*: internal (the test assembly accesses it via `InternalsVisibleTo`).
- *Preconditions*: `text` is not null.
- *Post-conditions*: Every alias is the node of its anchor, with no copy. A key is never repeated within a
  mapping, and no merge key is used. The text holds at most one document, and every tag is in the Core schema and fits
  the node that carries it. The limits of the nesting and of the alias expansion hold.

**Describe(Mark)**: Formats a mark as `Line: L, Col: C, Idx: I`, with the line and column counted from one and the
character index from zero, as the workflow diagnostics have always shown a position.

**Reason(YamlException)**: Returns the reason of a failure without the zero-based position that SharpYaml puts in
front of its message, or the message when the failure has no reason.

**TreeBuilder** (private): Reads the events and builds the nodes. The recursion is bounded by the nesting limit of
the parser. An anchor is defined once its node is complete, so an alias can never refer to a node that contains it;
anchors are cleared at each document start. A second `DocumentStart` fails the load where it starts, before its
content is read. A tag is checked as its node starts: it must be one of the seven Core tags (`!!null`, `!!bool`,
`!!int`, `!!float`, `!!str`, `!!seq`, `!!map`), and it must fit the node (`!!seq` only on a sequence, `!!map` only
on a mapping, `!!str` on any scalar, and `!!null`, `!!bool`, `!!int`, and `!!float` only on text that the Core
schema reads as that type), so a tag never converts a value; the text of a scalar is kept as written. A plain `<<`
key is refused at the key. For each alias the builder adds the number of nodes that the anchor
stands for to a counter of the document, and fails once the counter exceeds the limit.

#### Fixed Limits

- `MaxNestingDepth` = 64 levels of mappings and sequences, passed to `Parser.CreateParser`.
- `MaxAliasExpansion` = 100,000 nodes that the aliases of one document may stand for.

Both are constants of the unit, not the defaults of the library, so that the limit is stated here and survives a
change of those defaults.

#### Error Handling

**YamlException** - thrown, with the mark of the problem, for malformed text (a subclass of the library for a
syntax error), for a character outside the YAML character set, for nesting beyond the limit, for alias expansion
beyond the limit, for a key repeated in a mapping (`Duplicate key <key>`, at the repeated key; an alias key at its
anchor), for a merge key (`Merge keys (<<) are not supported`, at the key), for a second document
(`Expected 'StreamEnd', got 'DocumentStart'`, where the second document starts), for a tag outside the Core schema
(`Encountered an unresolved tag '<tag>'`, at the tagged node), for a Core tag that does not match its value (`The tag
'<tag>' does not match the value`, at the value), and for an alias whose anchor is not defined earlier in its document
(`The anchor '<name>' does not exists`, at the start of the text). **ArgumentNullException** - thrown for a null
text.

#### Dependencies

- SharpYaml (`Parser`, the events, `Mark`, `YamlException`)

#### Callers

- RunWorkflow - loads the workflow text and reads the root and the `steps` of its document
- Command and every command - read the node types for the inputs of a step
