---
title: hash command
summary: Write the SHA-256 hash of a file to a sidecar file, or verify a file against it.
tags:
  - reference
see-also:
  - commands
examples:
  - name: generate
    kind: command
    language: shell
    description: Write the SHA-256 hash of sbom.spdx.json to sbom.spdx.json.sha256.
    content: '{{tool}} hash generate sha256 sbom.spdx.json'
  - name: verify
    kind: command
    language: shell
    description: Check sbom.spdx.json against the hash that generate wrote.
    content: '{{tool}} hash verify sha256 sbom.spdx.json'
    expect: "Sha256 Digest OK for 'sbom.spdx.json'"
---
hash generates or verifies the SHA-256 hash of any file. The first command
writes the hash to sbom.spdx.json.sha256; the second checks the file against
it:

```shell
{{tool}} hash generate sha256 sbom.spdx.json
{{tool}} hash verify sha256 sbom.spdx.json
```

## Usage

On the command line it takes exactly three arguments:

```text
{{tool}} hash generate sha256 FILE
{{tool}} hash verify sha256 FILE
```

As a workflow step:

```yaml
- command: hash
  inputs:
    operation: generate           # generate or verify
    algorithm: sha256
    file: FILE
```

`sha256` is the only algorithm. generate writes the hash as lowercase
hexadecimal text to FILE.sha256. verify reads that file, whose hexadecimal
text may be in either case, hashes the file again, and prints
`Sha256 Digest OK for 'FILE'`.

## Errors

A missing file or sidecar file, or a hash that does not match
(`Sha256 hash mismatch for 'FILE'`), exits 1. Another algorithm or operation
is a usage error.
