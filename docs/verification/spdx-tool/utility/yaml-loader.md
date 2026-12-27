### YamlLoader

#### Verification Approach

`YamlLoader` and its node types are verified with focused unit tests in
`test/DemaConsulting.SpdxTool.Tests/Utility/YamlLoaderTests.cs`. The tests load texts through the real SharpYaml
parser and check the tree, the checks of keys and aliases, the fixed limits, and the reasons and positions of
failures. The RunWorkflow tests in `test/DemaConsulting.SpdxTool.Tests/Commands/RunWorkflowTests.cs` add
end-to-end evidence that the same behaviors reach the user as workflow diagnostics.

#### Test Environment

Tests execute in the xUnit v3 environment as part of `DemaConsulting.SpdxTool.Tests`. No external service or file
system access is required because the loader is a pure in-process helper.

#### Acceptance Criteria

Verification is acceptable when every document is loaded with the raw text of its scalars, a repeated key or an
alias without an anchor fails with a position, a text beyond the nesting or alias limit fails cleanly, and a defect
in any document is reported with a reason and a position.

#### Test Scenarios

**Tree and Raw Text**: a mapping, a sequence, and scalars load into the node types in order, and every scalar
keeps its spelling (`~`, `null`, `yes`, `010`, `1.10`, quoted and block scalars). This scenario is tested by
`YamlLoader_Load_MappingSequenceAndScalars_BuildsTree` and `YamlLoader_Load_ScalarSpellings_KeepRawText`.

**Documents**: every document of a stream is loaded in order, a document with only a marker is an empty scalar, an empty
or comment-only text has no document, and a defect in a later document fails the load. This scenario is tested by
`YamlLoader_Load_MultipleDocuments_ReturnsOneRootPerDocument`, `YamlLoader_Load_EmptyStream_ReturnsNoDocuments`, and
`YamlLoader_Load_MalformedSecondDocument_Throws`.

**Marks and Description**: nodes keep the zero-based start and end marks, a position is described one-based with the
character index, and the nodes describe themselves in flow style. This scenario is tested by
`YamlLoader_Load_Nodes_KeepStartAndEndMarks`, `YamlNode_ToString_DescribesNodeInFlowStyle`, and
`YamlMappingNode_CollectionInitializer_AddsEntriesLookedUpByString`.

**Repeated Keys**: a repeated key fails at the repeated key; quoted and plain keys of the same text repeat each
other while a tag tells keys apart; an alias used as a key still reaches the check; a sequence key repeats by
content. This scenario is tested by `YamlLoader_Load_DuplicateKey_ThrowsAtRepeatedKey`,
`YamlLoader_Load_QuotedAndTaggedKeys_CompareByTagAndText`, `YamlLoader_Load_AliasKey_StillChecksDuplicateKey`, and
`YamlLoader_Load_SequenceKeyRepeated_ThrowsByContent`.

**Anchors and Aliases**: an alias is the node of its anchor, a redefined anchor is replaced, an alias without an
anchor defined earlier in its document (unknown, forward, of another document, or inside its own anchor) fails at
the start of the text, and a merge key is an ordinary key. This scenario is tested by
`YamlLoader_Load_Alias_IsTheNodeOfItsAnchor`, `YamlLoader_Load_UnknownAlias_ThrowsAtStartOfText`,
`YamlLoader_Load_AliasInsideItsOwnAnchor_Throws`, and `YamlLoader_Load_MergeKey_IsOrdinaryKey`.

**Nesting Limit**: 64 nested sequences load, 65 fail with a reason that names the depth and a position, and 100,000
levels fail without a stack overflow. This scenario is tested by
`YamlLoader_Load_NestingLimit_LoadsToLimitAndRefusesDeeper` and
`YamlLoader_Load_NestingOneHundredThousand_FailsWithoutStackOverflow`.

**Alias Expansion Limit**: aliases that expand to about a thousand nodes load, and aliases that fan out to more than
100,000 nodes fail at the alias that exceeds the limit. This scenario is tested by
`YamlLoader_Load_AliasExpansionWithinLimit_Loads` and `YamlLoader_Load_AliasExpansionBeyondLimit_Throws`.

**Error Reporting**: a syntax error and a control character fail with a reason and a position, the reason of a
failure without one is its message, and a null text is rejected. This scenario is tested by
`YamlLoader_Load_SyntaxError_ReportsReasonAndPosition`, `YamlLoader_Load_ControlCharacter_ThrowsWithPosition`,
`YamlLoader_Reason_FailureWithoutReason_ReturnsMessage`, and `YamlLoader_Load_NullText_ThrowsArgumentNullException`.

**Workflow Diagnostics**: the run-workflow command reports a step error, a repeated key, a syntax error, a nesting
or alias limit, and an unknown alias with the workflow name and the position, and runs a workflow that reuses values
through anchors and aliases. This scenario is tested by `RunWorkflow_Run_StepMissingInput_ReportsStepPosition`,
`RunWorkflow_Run_DuplicateKey_ReportsPositionOfRepeatedKey`, `RunWorkflow_Run_SyntaxError_ReportsLineAndColumn`,
`RunWorkflow_Run_NestingBeyondLimit_ReportsPosition`, `RunWorkflow_Run_AliasExpansionBeyondLimit_ReportsPosition`,
`RunWorkflow_Run_UnknownAlias_ReportsStartOfWorkflow`, and `RunWorkflow_Run_AnchorsAndAliases_ReuseValues`.
