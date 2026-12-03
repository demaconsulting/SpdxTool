### PathHelpers

![PathHelpers Structure](UtilityView.svg)

#### Purpose

PathHelpers provides a single safe path-combination utility for commands that accept
user-supplied file paths. It enforces that the combined path never escapes the base
directory, protecting against directory traversal attacks. It also creates the missing folder of
every output file before the file is written.

#### Data Model

N/A — PathHelpers is a static class with no instance state.

#### Key Methods

**SafePathCombine(string, params string[])**: Combines a base path with one or more
caller-supplied relative path segments, validating each segment before appending.

- *Parameters*: `string basePath` — the base directory path; `params string[] relativePaths` —
  one or more caller-supplied relative path segments to append in order. Neither the array nor
  any individual segment may be null.
- *Returns*: `string` — the combined path.
- *Preconditions*: `basePath` and `relativePaths` must not be null; each element of
  `relativePaths` must not be null.
- *Post-conditions*: Returns the result of combining `basePath` with each segment in order;
  the returned path is always within `basePath`.

*Algorithm*:

1. **Null guard** — `ArgumentNullException.ThrowIfNull` is called on `basePath` and
   `relativePaths`; a null argument is rejected immediately.
2. **Per-segment loop** — for each segment: (a) null-check the segment; (b) upfront string
   check — `Contains("..")` rejects traversal sequences; `Path.IsPathRooted` rejects absolute
   paths; (c) `Path.Join` combines the running path with the validated segment (using `Path.Join`
   rather than `Path.Combine` so the base is never silently discarded); (d) defense-in-depth
   check — `Path.GetFullPath` resolves both paths and `Path.GetRelativePath` confirms the
   combined result stays under `basePath`; (e) the running combined path is updated.

**CreateParentDirectory(string)**: Creates the folder that will hold an output file when that
folder does not exist.

- *Parameters*: `string filePath` — path of the output file, absolute or relative to the current
  directory. Must not be null, empty, or blank.
- *Returns*: `void`
- *Preconditions*: None.
- *Post-conditions*: Every folder on the path of the file exists; an existing folder and its contents
  are left unchanged. A bare file name or a root path needs no folder and creates nothing.

#### Error Handling

**ArgumentNullException** — thrown when `basePath`, `relativePaths`, or any individual
segment within `relativePaths` is null.

**ArgumentException** — thrown when any segment contains ".." components or is an absolute
path; also thrown when the fully resolved combined path escapes `basePath` (defense-in-depth
check). Also thrown by CreateParentDirectory when `filePath` is empty, blank, or not a valid path.

**IOException**, **UnauthorizedAccessException**, **NotSupportedException** — thrown by
CreateParentDirectory when the folder cannot be created (for example because a file has the folder's
name). Callers report these as expected errors.

#### Dependencies

- System.IO.Path (Combine, IsPathRooted, GetFullPath, GetRelativePath, GetDirectoryName)
- System.IO.Directory (CreateDirectory)

#### Callers

- RunWorkflow — calls SafePathCombine to validate NuGet-embedded workflow file paths before
  resolving them against the package cache root
- Context, SelfTest Validate, Diagram, and ToMarkdown — call CreateParentDirectory before writing the
  log, results, diagram, and Markdown files
- TemporaryDirectory — calls SafePathCombine to create its directory under the base folder and to
  resolve file paths inside it
