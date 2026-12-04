---
title: get-version command
summary: Print the version of the one package of an SPDX document that matches search criteria.
tags:
  - reference
see-also:
  - commands/find-package
  - workflow-files
examples:
  - name: by-id
    kind: command
    language: shell
    description: Print the version of the package SPDXRef-Application.
    content: '{{tool}} get-version sbom.spdx.json id=SPDXRef-Application'
    expect: '1.0.0'
---
get-version finds a package like find-package and prints its version, or an
empty line when the package has none. This prints `1.0.0`:

```shell
{{tool}} get-version sbom.spdx.json id=SPDXRef-Application
```

## Usage

On the command line, give at least one criterion:

```text
{{tool}} get-version SPDX_FILE CRITERION...
```

The criteria are the KEY=VALUE words of find-package: id, name, version,
filename, and download, with the same wildcards, and exactly one package must
match (more in [[commands/find-package]]).

As a workflow step, the criteria are inputs and the version is saved in the
variable named by `output`:

```yaml
- command: get-version
  inputs:
    output: VARIABLE              # Output variable
    spdx: SPDX_FILE               # SPDX file name
    id: ID                        # Optional package ID
    name: NAME                    # Optional package name
    version: VERSION              # Optional package version
    filename: FILENAME            # Optional package filename
    download: URL                 # Optional package download URL
```
