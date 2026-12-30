## SharpYaml

`SharpYaml` provides YAML parsing for the SpdxTool Commands subsystem. It reads the YAML text of a workflow
file as a stream of parsing events (documents, mappings, sequences, scalars, and aliases, each with a zero-based
position), from which the `YamlLoader` unit builds the tree of nodes that the `RunWorkflow` command and every
workflow step read.

### Purpose

`SharpYaml` was chosen because it is a managed, dependency-free YAML library for the supported runtimes, is
actively maintained on NuGet, carries an MIT license compatible with SpdxTool's own license, is faster and uses
less memory than the library it replaces (YamlDotNet), and exposes a low-level event parser with a fixed nesting
limit, raw scalar text, and positions. These give `YamlLoader` full control over the node tree, without a
predefined schema class, which is required to support the flexible step argument structure used in SpdxTool
workflow files.

### Classification

`SharpYaml` is produced by another project with its own release lifecycle and SpdxTool does not change it. It is
linked into the tool and ships in its package, so it is classified as a runtime OTS software item.

### Features Used

| Feature | Usage in SpdxTool |
| :--- | :--- |
| `Parser.CreateParser(TextReader, int)` | The event parser over the text of one workflow, with the nesting limit |
| `DocumentStart` | Marks the start of each document; anchors belong to one document |
| `MappingStart`/`MappingEnd`, `SequenceStart`/`SequenceEnd` | The nesting that tells a key from a value |
| `Scalar` | The raw text, the tag, and the zero-based start of each scalar |
| `NodeEvent.Anchor`, `NodeEvent.Tag` | The anchor that an alias can name, and the tag that tells keys apart |
| `AnchorAlias` | The name of an alias, which is not a `NodeEvent`, so it is checked explicitly |
| `YamlException` (`Reason`, `Start`, `End`) and `Mark` | Every failure; a zero-based mark becomes a position |

### Integration Pattern

`SharpYaml` is a NuGet package reference, at a plain (minimum) version, of the main `DemaConsulting.SpdxTool` project.
Only the `SharpYaml` and `SharpYaml.Events` namespaces are used; the serializer and the model namespace
(`SharpYaml.Model`, whose loader has no limit on alias expansion) are not consumed. The integration follows these steps:

1. `Parser.CreateParser(reader, 64)` is called with a `StringReader` over the workflow content, so that the
   nesting limit is stated explicitly rather than inherited from the defaults of the library.
2. `YamlLoader` reads the events of the stream, as strict YAML 1.2 with the Core schema, and builds one tree of
   scalar, sequence, and mapping nodes. An alias becomes the node of its anchor, so aliases are never copied.
3. `RunWorkflow` casts the root node of the document to a mapping node to access the workflow-level
   `parameters` and `steps`, and every command reads its inputs from the mapping node of its step.

The behaviors of the library that this design relies on are the following.

- **Text only.** The text is parsed from a string, never from a stream: `RunWorkflow` decodes the bytes, so a
  byte that cannot be decoded has already been replaced and cannot make the parser throw.
- **Fixed limits.** The parser refuses a document nested deeper than 64 levels with a `YamlException` and a mark.
  The limit of 100,000 nodes on the expansion of aliases is `YamlLoader`'s own: the library reports an alias as an
  event and leaves the expansion to the reader, so the loader counts the nodes that its aliases stand for and
  fails at the alias that exceeds the limit.
- **Aliases are not node events.** An `AnchorAlias` does not derive from `NodeEvent`, so a reader that handles
  node events alone never sees it. `YamlLoader` handles an alias explicitly wherever a node may appear, including
  as a mapping key, which must still reach the repeated-key check. An alias whose anchor is not defined earlier in
  its document is an error.
- **Repeated keys are the reader's check.** The parser reports a repeated key as ordinary events, so `YamlLoader`
  refuses it with the position of the repeated key. Keys compare by tag and text, so `a` and `'a'` are the same
  key and a key with an explicit tag is not.
- **A workflow is one document.** The parser reports a `DocumentStart` for each document, and the tree loader of
  the library would use the first and ignore the rest. `YamlLoader` refuses a second `DocumentStart` where it
  starts, with the reason of the parser, `Expected 'StreamEnd', got 'DocumentStart'`.
- **Tags are checked, never applied.** The parser reports the resolved tag of a node. `YamlLoader` refuses a tag
  outside the Core schema (`Encountered an unresolved tag '<tag>'`) and a Core tag that does not fit its node
  (`The tag '<tag>' does not match the value`), so a tag never converts a value.
- **Raw scalar text.** Every scalar is text, whatever its style, so `~`, `null`, `yes`, and `010` keep their
  spelling and each step reads its inputs exactly as written.
- **Merge keys.** `<<` is not expanded, so `YamlLoader` refuses a plain `<<` key rather than ignore it.
- **Zero-based marks.** SharpYaml counts lines and columns from zero. `YamlLoader` converts a mark to the
  one-based line and column of the workflow diagnostics (`Line: L, Col: C, Idx: I`) in one place.

`SharpYaml` throws `YamlException` for malformed YAML. `RunWorkflow` catches it and reports it as a
`CommandErrorException` that names the workflow, the position from the `Start` of the exception, and its `Reason`.
The command units create `YamlException` themselves, with the start and end marks of the step node, to report a
missing or invalid step input, and `Program` classifies `YamlException` as an expected error. Only the
`YamlLoader` unit calls the parser; every other unit reads the node tree that it builds.

### Version Constraints

The package reference is a plain (minimum) version, not a pin, although `SharpYaml` 3.x changes behavior between minor
releases (nesting limit, merge keys, flow indentation). The tests of the OTS requirements record the behavior that
the loader depends on, so an upgrade that changes it fails them first and is handled in the same change as the OTS
requirements, design, and verification evidence. The test `SharpYaml_Assembly_IsTheExpectedPackage` proves only that
the assembly is the `SharpYaml` package. The version number is managed in the project file and in the
SBOM per the OTS Dependencies Design policy.
