---
title: Commands
summary: The commands of the tool, which run from the command line or as workflow steps.
aliases:
  - command
tags:
  - reference
order: 3
see-also:
  - command-line
  - workflow-files
  - spdx-documents
examples:
  - name: card
    kind: command
    language: shell
    description: Print the card of one command, here to-markdown.
    content: '{{tool}} help to-markdown'
    expect: 'to-markdown SPDX_FILE MARKDOWN_FILE [TITLE] [DEPTH]'
---
Each command does one job, such as checking an SPDX document or hashing a
file. It runs from the command line or as a step of a workflow file (more in
[[workflow-files]]). The card of a command shows its arguments and its
workflow inputs; both commands print the same card:

```shell
{{tool}} help to-markdown
{{tool}} help commands to-markdown
```

## Workflow-only commands

add-package, update-package, set-variable, and help run only as workflow
steps. On the command line they print
`Error: 'COMMAND' command is only valid in a workflow` and exit 1. As the
first argument, help is the built-in help instead (more in
[[commands/help]]). Every other command runs both ways.

## Documents and errors

Commands that change an SPDX document save it in place (more in
[[spdx-documents]]). A wrong number or form of arguments, or a missing input
file, prints `Error: ...` and the usage text. An error found while the
command runs prints only `Error: ...`. Both exit 1 (more in
[[troubleshooting]]).
