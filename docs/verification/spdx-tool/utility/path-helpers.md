### PathHelpers

#### Verification Approach

`PathHelpers` is verified with focused unit tests in
`test/DemaConsulting.SpdxTool.Tests/Utility/PathHelpersTests.cs`. The tests verify the
containment checks that prevent directory traversal and absolute path injection.

#### Test Environment

Tests execute in the xUnit v3 environment as part of `DemaConsulting.SpdxTool.Tests`. No
external service is required; the `CreateParentDirectory` tests create and delete folders under the
system temporary folder.

#### Acceptance Criteria

Verification is acceptable when path traversal and rooted-path inputs are rejected with
`ArgumentException`, null arguments are rejected with `ArgumentNullException` before any
path operation, safe relative paths are preserved and combined correctly, and the missing folders of
an output file are created while a folder that cannot be created raises `IOException`.

#### Test Scenarios

**PathTraversalProtection**: path traversal inputs containing parent-directory segments are
rejected. This scenario is tested by
`PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException` and
`PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException`.

**AbsolutePathRejection**: absolute paths (Unix and Windows) are rejected. This scenario is
tested by `PathHelpers_SafePathCombine_AbsolutePath_ThrowsArgumentException` and
`PathHelpers_SafePathCombine_WindowsAbsolutePath_ThrowsArgumentException` (Windows-only,
platform-guarded).

**NullArgumentRejection**: null arguments are rejected with ArgumentNullException before any
path operation. This scenario is tested by
`PathHelpers_SafePathCombine_NullBasePath_ThrowsArgumentNullException` and
`PathHelpers_SafePathCombine_NullRelativePath_ThrowsArgumentNullException`.

**ValidRelativePaths**: safe relative paths combine under the intended base directory. This
scenario is tested by `PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly`,
`PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly`,
`PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly`, and
`PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath`.

**OutputFolder**: the missing folders of an output file path are created, an existing folder
keeps its contents, a folder blocked by a file raises `IOException`, and null, empty, or blank
paths are rejected. This scenario is tested by
`PathHelpers_CreateParentDirectory_MissingFolder_CreatesFolder`,
`PathHelpers_CreateParentDirectory_ExistingFolder_KeepsContents`,
`PathHelpers_CreateParentDirectory_FolderIsFile_ThrowsIOException`,
`PathHelpers_CreateParentDirectory_NullPath_ThrowsArgumentNullException`, and
`PathHelpers_CreateParentDirectory_EmptyPath_ThrowsArgumentException`.
