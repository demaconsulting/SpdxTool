---
title: diagram command
summary: Write a Mermaid entity-relationship diagram of the packages of an SPDX document.
tags:
  - reference
see-also:
  - commands/to-markdown
  - spdx-documents
examples:
  - name: diagram
    kind: command
    language: shell
    description: Write the package diagram of sbom.spdx.json to sbom.mmd.
    content: '{{tool}} diagram sbom.spdx.json sbom.mmd'
  - name: tools
    kind: command
    language: shell
    description: Include the build, development, and test tools in the diagram.
    content: '{{tool}} diagram sbom.spdx.json sbom.mmd tools'
---
diagram writes a Mermaid `erDiagram` of the relationships between the
packages of an SPDX document to a file. The first command leaves out the
tools; the second keeps them:

```shell
{{tool}} diagram sbom.spdx.json sbom.mmd
{{tool}} diagram sbom.spdx.json sbom.mmd tools
```

## Usage

On the command line:

```text
{{tool}} diagram SPDX_FILE MERMAID_FILE [tools]
```

As a workflow step:

```yaml
- command: diagram
  inputs:
    spdx: SPDX_FILE               # SPDX file name
    mermaid: MERMAID_FILE         # Mermaid file name
    tools: true                   # Optionally include tools
```

## Diagram

Each line of the diagram joins two packages, shown as `name / version`, and
is labeled with the relationship type, with the containing or depending
package first. Relationships to elements that are not packages, such as the
document itself, are left out.

Without `tools`, `BUILD_TOOL_OF`, `DEV_TOOL_OF`, and `TEST_TOOL_OF`
relationships are left out. The diagram goes only to the file, whose missing
folder is created; nothing of it is printed.
