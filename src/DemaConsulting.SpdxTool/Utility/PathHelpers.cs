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

namespace DemaConsulting.SpdxTool.Utility;

/// <summary>
///     Helper utilities for safe path operations.
/// </summary>
/// <remarks>
///     This class exists to provide a single, auditable point of path-safety enforcement for any command
///     that accepts user-supplied file paths. Centralizing the check prevents directory-traversal
///     vulnerabilities from being re-implemented (or forgotten) in each caller.
///     All members are stateless and thread-safe.
/// </remarks>
internal static class PathHelpers
{
    /// <summary>
    ///     Safely combines a base path with one or more caller-supplied relative path segments,
    ///     rejecting any input that could escape the base directory.
    /// </summary>
    /// <remarks>
    ///     Each segment in <paramref name="relativePaths"/> is validated and appended to the
    ///     running combined path in order. Two validation layers are applied per segment:
    ///     1. An upfront string check rejects segments that contain ".." components or are already
    ///        rooted — these are the most common forms of directory-traversal attack.
    ///     2. A defense-in-depth check resolves both paths with <see cref="Path.GetFullPath(string)"/>
    ///        and uses <see cref="Path.GetRelativePath"/> to confirm the combined result stays under
    ///        the base. This guards against edge cases (e.g. platform-specific path normalization)
    ///        that could bypass the string check.
    ///     This method is stateless and thread-safe.
    /// </remarks>
    /// <param name="basePath">
    ///     The base directory path. Must not be null. Any valid directory path is accepted; it need
    ///     not exist on disk because only string and normalized-path operations are performed.
    /// </param>
    /// <param name="relativePaths">
    ///     One or more caller-supplied relative path segments to append in order. Must not be null.
    ///     Each individual segment must not be null, must not contain ".." components, and must not
    ///     be an absolute (rooted) path.
    /// </param>
    /// <returns>
    ///     The result of combining <paramref name="basePath"/> with each segment in
    ///     <paramref name="relativePaths"/> in order. The returned path is always within
    ///     <paramref name="basePath"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="basePath"/>, <paramref name="relativePaths"/>, or any
    ///     individual segment within <paramref name="relativePaths"/> is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when any segment contains ".." components, is an absolute path, or resolves
    ///     outside the current combined path after normalization.
    /// </exception>
    internal static string SafePathCombine(string basePath, params string[] relativePaths)
    {
        // Validate that basePath and the segments array are not null
        ArgumentNullException.ThrowIfNull(basePath);
        ArgumentNullException.ThrowIfNull(relativePaths);

        // Apply validation and combination for each segment in order
        var current = basePath;
        foreach (var relativePath in relativePaths)
        {
            // Validate the individual segment is not null
            ArgumentNullException.ThrowIfNull(relativePath);

            // Ensure the segment does not contain path traversal sequences
            if (relativePath.Contains("..") || Path.IsPathRooted(relativePath))
            {
                throw new ArgumentException($"Invalid path component: {relativePath}", nameof(relativePaths));
            }

            // Path.Join is used (not Path.Combine) because we have validated that relativePath
            // is not an absolute path; Path.Join performs simple concatenation and will not
            // silently discard current even if relativePath were somehow absolute.
            var combinedPath = Path.Join(current, relativePath);

            // Defense-in-depth: ensure the combined path is still under the base path
            var fullBasePath = Path.GetFullPath(basePath);
            var fullCombinedPath = Path.GetFullPath(combinedPath);
            var relativeCheck = Path.GetRelativePath(fullBasePath, fullCombinedPath);
            if (relativeCheck.StartsWith("..") || Path.IsPathRooted(relativeCheck))
            {
                throw new ArgumentException($"Invalid path component: {relativePath}", nameof(relativePaths));
            }

            current = combinedPath;
        }

        return current;
    }

    /// <summary>
    ///     Creates the folder that will hold an output file, when that folder does not exist.
    /// </summary>
    /// <param name="filePath">
    ///     Path of the output file (absolute or relative to the current directory). Must not be null.
    ///     A bare file name refers to the current folder, which already exists.
    /// </param>
    /// <remarks>
    ///     Every output file the tool writes (log file, results file, diagram, and Markdown summary)
    ///     goes through this helper first, so writing into a folder that does not exist yet works the
    ///     way users expect instead of failing. Creates all missing folders on the path; an existing
    ///     folder is left as it is. Not thread-safe against a concurrent delete of the same folder.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="filePath"/> is empty, only white space, or not a valid path.
    /// </exception>
    /// <exception cref="NotSupportedException">Thrown when <paramref name="filePath"/> has an unsupported format.</exception>
    /// <exception cref="IOException">
    ///     Thrown when the folder cannot be created, for example because a file has the folder's name.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">Thrown when the caller may not create the folder.</exception>
    internal static void CreateParentDirectory(string filePath)
    {
        // Validate input: an empty or blank file name names no file, so it has no folder to create
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        // Find the folder of the file; only a root path has none
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        // Create every missing folder on the path (no effect when the folder exists)
        Directory.CreateDirectory(directory);
    }
}
