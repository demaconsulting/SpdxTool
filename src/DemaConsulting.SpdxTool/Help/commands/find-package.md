---
title: find-package command
summary: Find the ID of the one package of an SPDX document that matches search criteria.
tags:
  - reference
see-also:
  - commands/get-version
  - workflow-files
examples:
  - name: by-name
    kind: command
    language: shell
    description: Print the ID of the package named Example Library.
    content: '{{tool}} find-package sbom.spdx.json "name=Example Library"'
    expect: 'SPDXRef-Library'
  - name: wildcard
    kind: command
    language: shell
    description: Match with a wildcard; the pattern must still match exactly one package.
    content: '{{tool}} find-package sbom.spdx.json "name=Example Lib*"'
    expect: 'SPDXRef-Library'
---
find-package finds the one package that matches every given criterion and
prints its ID. Both commands print `SPDXRef-Library`:

```shell
{{tool}} find-package sbom.spdx.json "name=Example Library"
{{tool}} find-package sbom.spdx.json "name=Example Lib*"
```

## Usage

On the command line, give at least one criterion:

```text
{{tool}} find-package SPDX_FILE CRITERION...
```

A criterion is a KEY=VALUE word with one of these keys:

- id: The package ID.
- name: The package name.
- version: The package version.
- filename: The package file name.
- download: The package download location.

As a workflow step, the criteria are inputs and the ID is saved in the
variable named by `output`:

```yaml
- command: find-package
  inputs:
    output: VARIABLE              # Output variable for package ID
    spdx: SPDX_FILE               # SPDX file name
    id: ID                        # Optional package ID
    name: NAME                    # Optional package name
    version: VERSION              # Optional package version
    filename: FILENAME            # Optional package filename
    download: URL                 # Optional package download URL
```

## Matching

A value may use the wildcards `*` (any text) and `?` (one character), and is
compared without regard to case. Exactly one package must match: no match,
or more than one, is an error that lists the criteria and exits 1. Quote a
criterion that contains a space.
