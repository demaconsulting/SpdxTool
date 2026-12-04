---
title: add-package command
summary: Add a package to an SPDX document, or enhance the same package (workflow only).
tags:
  - reference
see-also:
  - commands/update-package
  - workflow-files
---
add-package adds a package to an SPDX document, and can relate it to
elements of the document. It runs only as a workflow step (example: the
sample workflow in [[workflow-files]] adds a build tool this way):

```yaml
- command: add-package
  inputs:
    spdx: SPDX_FILE               # SPDX file name
    package:                      # New package information
      id: ID                      # New package ID
      name: NAME                  # New package name
      download: URL               # New package download URL
      version: VERSION            # Optional package version
      filename: FILENAME          # Optional package filename
      supplier: SUPPLIER          # Optional package supplier
      originator: ORIGINATOR      # Optional package originator
      homepage: HOMEPAGE          # Optional package homepage
      copyright: COPYRIGHT        # Optional package copyright
      summary: SUMMARY            # Optional package summary
      description: DESCRIPTION    # Optional package description
      license: LICENSE            # Optional package license
      purl: PURL                  # Optional package purl
      cpe23: CPE                  # Optional package cpe23
    relationships:                # Optional relationships
      - type: TYPE                # Relationship type
        element: ELEMENT          # Related element
        comment: COMMENT          # Optional comment
```

On the command line the command exits 1 with
`'add-package' command is only valid in a workflow`.

## Package

`id`, `name`, and `download` are required. `license` sets both the concluded
and the declared license; it and `copyright` default to `NOASSERTION`.
`purl` and `cpe23` add external references.

## Same package

When the document already has a package with the same name and version,
that package is enhanced with the new values and its ID is renamed to `id`,
together with every reference to it.

## Relationships

Each `type` describes the new package's relationship to `element`, an ID in
the document. The types are those of the SPDX specification, such as
`DESCRIBES`, `CONTAINS`, `DEPENDENCY_OF`, or `BUILD_TOOL_OF`.
