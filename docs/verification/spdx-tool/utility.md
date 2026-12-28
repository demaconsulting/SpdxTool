## Utility

### Verification Approach

The Utility subsystem is verified with focused unit tests in
`test/DemaConsulting.SpdxTool.Tests/Utility/`. The tests verify the temporary-directory behavior
implemented by `TemporaryDirectory`, the containment checks used by `PathHelpers`, the
wildcard-to-regular-expression behavior implemented by `Wildcard`, and the YAML loading
implemented by `YamlLoader`.

### Test Environment

N/A - the subsystem is verified in the standard xUnit v3 environment with no special setup beyond
the test runner because the utility units are pure in-process helpers.

### Acceptance Criteria

Verification is acceptable when temporary directories are created under the current working
directory, unique paths are generated, disposal cleans up the directory tree, path traversal and
rooted-path inputs are rejected, safe relative paths are preserved, wildcard matching behaves
correctly for exact, `*`, and `?` patterns, and YAML workflow text loads into a tree with positions
and fails with a position beyond the fixed limits.

### Test Scenarios

**PathTraversalProtection**: path traversal inputs containing parent-directory segments are
rejected. This scenario is tested by
`PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException` and
`PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException`.

**TemporaryDirectoryLifecycle**: temporary directories are created beneath the current working
directory, produce unique paths, expose safe file resolution, and delete their contents on
disposal. This scenario is tested by `TemporaryDirectory_Constructor_CreatesDirectory`,
`TemporaryDirectory_Constructor_CreatesUniqueDirectories`,
`TemporaryDirectory_GetFilePath_SimpleFile_ReturnsPathUnderDirectory`,
`TemporaryDirectory_GetFilePath_NestedPath_CreatesIntermediateDirectories`,
`TemporaryDirectory_GetFilePath_TraversalAttempt_ThrowsArgumentException`,
`TemporaryDirectory_Dispose_DeletesDirectory`, and
`TemporaryDirectory_Dispose_AlreadyDeleted_DoesNotThrow`.

**AbsolutePathRejection**: absolute path inputs are rejected regardless of content. This scenario
is tested by `PathHelpers_SafePathCombine_AbsolutePath_ThrowsArgumentException` and
`PathHelpers_SafePathCombine_WindowsAbsolutePath_ThrowsArgumentException`.

**NullArgumentRejection**: null base-path or relative-path arguments are rejected with
ArgumentNullException. This scenario is tested by
`PathHelpers_SafePathCombine_NullBasePath_ThrowsArgumentNullException` and
`PathHelpers_SafePathCombine_NullRelativePath_ThrowsArgumentNullException`.

**ValidRelativePaths**: nested relative paths remain valid and combine under the intended base
directory. This scenario is tested by `PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly`,
`PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly`,
`PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly`, and
`PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath`.

**AsteriskWildcard**: asterisk wildcards match variable-length substrings without losing
case-insensitive behavior. This scenario is tested by
`Wildcard_IsMatch_AsteriskPattern_MatchesMultipleChars`.

**QuestionMarkWildcard**: question mark wildcards match exactly one character. This scenario is
tested by `Wildcard_IsMatch_QuestionMarkPattern_MatchesSingleChar`.

**ExactMatch**: exact patterns match equal strings case-insensitively and do not match
strings that differ in content or length. This scenario is tested by
`Wildcard_IsMatch_ExactMatch_ReturnsTrue`.

**NullArguments**: null input or pattern arguments throw ArgumentNullException immediately.
This scenario is tested by `Wildcard_IsMatch_NullInput_ThrowsArgumentNullException` and
`Wildcard_IsMatch_NullPattern_ThrowsArgumentNullException`.

**EmptyStringBoundary**: empty input and empty pattern boundary conditions are handled
correctly — an empty input matches an empty pattern, a non-empty input does not match an
empty pattern, and an asterisk matches the empty string. This scenario is tested by
`Wildcard_IsMatch_EmptyInputs_BehavesCorrectly`.

**YamlLoaderTree**: workflow YAML loads into a tree of nodes that keep the raw text of every scalar and the
position of every node. This scenario is tested by `YamlLoader_Load_MappingSequenceAndScalars_BuildsTree` and
`YamlLoader_Load_ScalarSpellings_KeepRawText`.

**YamlLoaderKeysAndAliases**: a repeated key, including one given by an alias, fails at the repeated key, and an
alias without an anchor defined earlier fails. This scenario is tested by
`YamlLoader_Load_DuplicateKey_ThrowsAtRepeatedKey`, `YamlLoader_Load_AliasKey_StillChecksDuplicateKey`, and
`YamlLoader_Load_UnknownAlias_ThrowsAtStartOfText`.

**YamlLoaderStrictYaml**: a second document, a merge key, a tag outside the Core schema, and a Core tag that does not
match its value fail at the place of the problem. This scenario is tested by
`YamlLoader_Load_SecondDocument_ThrowsAtItsStart`, `YamlLoader_Load_MergeKey_ThrowsAtKey`,
`YamlLoader_Load_TagOutsideCoreSchema_ThrowsAtNode`, and `YamlLoader_Load_CoreTagNotMatchingValue_ThrowsAtValue`.

**YamlLoaderLimits**: a text nested beyond 64 levels or with aliases that expand beyond 100,000 nodes fails with a
position. This scenario is tested by `YamlLoader_Load_NestingLimit_LoadsToLimitAndRefusesDeeper` and
`YamlLoader_Load_AliasExpansionBeyondLimit_Throws`.

**YamlLoaderErrors**: malformed YAML fails with a reason and a position. This scenario is tested by
`YamlLoader_Load_SyntaxError_ReportsReasonAndPosition`.
