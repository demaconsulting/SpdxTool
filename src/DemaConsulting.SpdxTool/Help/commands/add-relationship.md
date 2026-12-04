---
title: add-relationship command
summary: Add relationships between elements of an SPDX document.
tags:
  - reference
see-also:
  - spdx-documents
examples:
  - name: add
    kind: command
    language: shell
    description: Record that the library is statically linked into the application, with a comment.
    content: '{{tool}} add-relationship sbom.spdx.json SPDXRef-Library STATIC_LINK SPDXRef-Application "linked statically"'
---
add-relationship adds relationships from one element of an SPDX document to
others. This records that the library is statically linked into the
application, with a comment:

```shell
{{tool}} add-relationship sbom.spdx.json SPDXRef-Library STATIC_LINK SPDXRef-Application "linked statically"
```

## Usage

On the command line it adds one relationship:

```text
{{tool}} add-relationship SPDX_FILE ID TYPE ELEMENT [COMMENT]
```

As a workflow step it adds a list:

```yaml
- command: add-relationship
  inputs:
    spdx: SPDX_FILE               # SPDX file name
    id: ID                        # Element ID
    replace: true                 # Replace existing relationships (default: true)
    relationships:
      - type: TYPE                # Relationship type
        element: ELEMENT          # Related element
        comment: COMMENT          # Optional comment
```

TYPE describes the relationship of ID to ELEMENT; both are element IDs, such
as `SPDXRef-Library`. The types are those of the SPDX specification, such as
`DESCRIBES`, `CONTAINS`, `DEPENDS_ON`, `DEPENDENCY_OF`, `STATIC_LINK`, or
`BUILD_TOOL_OF`.

## Replace

In a workflow, `replace` defaults to `true`: an existing relationship between
the same two elements is removed first, whatever its type, so the step can
change the type. The command line never replaces; it adds the relationship
next to any existing one.
