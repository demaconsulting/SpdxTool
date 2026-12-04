---
title: update-package command
summary: Change fields of an existing package of an SPDX document (workflow only).
tags:
  - reference
see-also:
  - commands/add-package
  - workflow-files
---
update-package changes fields of a package that the SPDX document already
has, found by its ID. It runs only as a workflow step (example: the sample
workflow in [[workflow-files]] sets a version and a supplier this way):

```yaml
- command: update-package
  inputs:
    spdx: SPDX_FILE               # SPDX file name
    package:                      # Package information
      id: ID                      # Package ID
      name: NAME                  # Optional new package name
      download: URL               # Optional new package download URL
      version: VERSION            # Optional new package version
      filename: FILENAME          # Optional new package filename
      supplier: SUPPLIER          # Optional new package supplier
      originator: ORIGINATOR      # Optional new package originator
      homepage: HOMEPAGE          # Optional new package homepage
      copyright: COPYRIGHT        # Optional new package copyright
      summary: SUMMARY            # Optional new package summary
      description: DESCRIPTION    # Optional new package description
      license: LICENSE            # Optional new package license
```

Only the given fields change. `license` sets both the concluded and the
declared license. A value such as `Organization: Example Corp` contains
`: `, so quote it in YAML.

On the command line the command exits 1 with
`'update-package' command is only valid in a workflow`.

## Errors

A package ID that the document does not have exits 1 with
`Package 'ID' not found in SPDX_FILE`, and any other key exits 1 with
`Invalid package update key 'KEY'`; neither changes the file.
