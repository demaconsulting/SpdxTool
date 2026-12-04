---
title: Errors and exit codes
summary: What the exit codes mean, and how to fix the common error messages.
aliases:
  - errors
  - problems
  - exit-codes
tags:
  - troubleshooting
order: 8
see-also:
  - command-line
  - commands
examples:
  - name: missing-file
    kind: command
    language: shell
    description: An SPDX document that does not exist. Exits 1.
    content: '{{tool}} validate missing.spdx.json'
    exit: 1
    expect: 'Error: File not found: missing.spdx.json'
  - name: unknown-command
    kind: command
    language: shell
    description: A command that does not exist. Exits 1.
    content: '{{tool}} verify sbom.spdx.json'
    exit: 1
    expect: "Error: Unknown command 'verify'"
  - name: workflow-only
    kind: command
    language: shell
    description: A workflow-only command on the command line. Exits 1.
    content: '{{tool}} add-package'
    exit: 1
    expect: "Error: 'add-package' command is only valid in a workflow"
  - name: bad-depth
    kind: command
    language: shell
    description: A --depth that is not a number. Exits 1.
    content: '{{tool}} --depth abc --validate'
    exit: 1
    expect: "Error: Invalid depth value 'abc': must be an integer"
  - name: unknown-topic
    kind: command
    language: shell
    description: A help topic that does not exist. Exits 2.
    content: '{{tool}} help no-such-topic'
    exit: 2
    expect: "Unknown help card 'no-such-topic'"
---
Find the message you see, then apply the fix after it. Errors print as
`Error: ...` and set the exit code (more under Exit codes below).

- `Unknown command`: Check the spelling against the list of commands (more in [[commands]]). Options go before the
  command, and an unknown option is read as the command (example: [[#unknown-command]]).
- `File not found`: The SPDX document does not exist. A relative path is relative to the current folder, or to the
  package root in `dotnet pack` (example: [[#missing-file]]).
- `command is only valid in a workflow`: Run the command as a step of a workflow file (more in [[workflow-files]]).
- `command missing arguments` and similar: The usage text follows; the card of the command shows its arguments.
- `Missing depth argument`, `Invalid depth value`: An option needs a value (more in [[command-line]]).
- `Found N Issues`: validate found problems in the document, listed above the message (more in [[spdx-documents]]).
- `Package not found` or `Multiple packages found`: The criteria of find-package or get-version must match exactly one
  package.
- `parameter NAME not defined`: Declare the parameter in the `parameters` of the workflow before setting it on the
  command line.
- `Unknown help card`: The topic does not exist. The message lists the topics.

## Exit codes

- 0: Success.
- 1: An error, issues found by validate, or a failed self-test.
- 2: A wrong help argument or an unknown help topic.

## Silent runs and logs

Errors found during a run are hidden by --silent and kept in the --log file.
Errors in the options, such as a missing value or a log file that cannot be
created, are found before the run starts: they are always printed and never
reach the log file.

## Unexpected errors

Failures in files and data, such as a file that is not valid JSON or a
folder that cannot be created, print `Error: ...`. Any other failure prints
the full exception text instead. It also exits 1.
