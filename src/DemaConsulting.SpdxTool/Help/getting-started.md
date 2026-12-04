---
title: Getting started
summary: Install the tool, check that it works, and check and summarize a first SBOM.
aliases:
  - start
  - quickstart
  - examples
  - install
tags:
  - tutorial
order: 1
see-also:
  - commands
  - spdx-documents
  - workflow-files
examples:
  - name: install-local
    kind: snippet
    language: shell
    save-as: install-local.sh
    description: Add the tool to the tool manifest of a repository.
    content: |
      dotnet new tool-manifest
      dotnet tool install --local DemaConsulting.SpdxTool
  - name: ci-steps
    kind: snippet
    language: yaml
    save-as: ci-steps.yaml
    description: GitHub Actions steps that set up .NET and run a workflow file with the tool.
    content: |
      - name: Check out the repository
        uses: actions/checkout@v4
      - name: Set up .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.x
      - name: Restore the local .NET tools
        run: dotnet tool restore
      - name: Decorate and check the SBOM
        run: dotnet {{tool}} run-workflow workflow.yaml
  - name: version
    kind: command
    language: shell
    description: Print the version and exit.
    content: '{{tool}} --version'
  - name: validate
    kind: command
    language: shell
    description: Check an SPDX document against the SPDX rules. Exits 0 when it has no issues.
    content: '{{tool}} validate sbom.spdx.json'
  - name: summary
    kind: command
    language: shell
    description: Write a Markdown summary of the document to sbom.md.
    content: '{{tool}} to-markdown sbom.spdx.json sbom.md'
  - name: topic
    kind: command
    language: shell
    description: Print the help card of a command, here validate.
    content: '{{tool}} help validate'
    expect: 'validate SPDX_FILE [ntia]'
---
{{tool}} checks and edits SPDX documents, the software bills of materials
(SBOMs) that build tools write, and runs workflow files that chain its
commands. These steps install it as a local tool of a repository, so every
command below starts with `dotnet {{tool}}`. Elsewhere this help, including
the links to other topics, shows the global form, `{{tool}} ...`; with a
local tool, put `dotnet` in front.

1. Install it in the root of the repository. It needs the .NET 10 SDK or
   later:

   ```shell
   dotnet new tool-manifest
   dotnet tool install --local DemaConsulting.SpdxTool
   ```

   Skip `dotnet new tool-manifest` when .config/dotnet-tools.json already
   exists, and commit that file.

2. Check that it works. This prints the version; `dotnet {{tool}} --validate`
   also runs the built-in self-tests (more in [[self-validation]]):

   ```shell
   dotnet {{tool}} --version
   ```

3. Check an SBOM. Each issue prints one line, and the command exits 1 when
   it finds any and 0 when it finds none. The examples read sbom.spdx.json,
   a small SBOM of an example application (more in [[spdx-documents]]):

   ```shell
   dotnet {{tool}} validate sbom.spdx.json
   ```

4. Write a Markdown summary of it to sbom.md (more in
   [[commands/to-markdown]]):

   ```shell
   dotnet {{tool}} to-markdown sbom.spdx.json sbom.md
   ```

5. Automate it. A workflow file runs several commands in order (more in
   [[workflow-files]]); the SpdxTool targets run one on the SBOM of a NuGet
   package during `dotnet pack` (more in [[msbuild]]):

   ```shell
   dotnet {{tool}} run-workflow workflow.yaml
   ```

## In CI

Restore the local tools, then run the tool with the `dotnet` prefix. In
GitHub Actions, set up .NET 10 first with actions/setup-dotnet when the
runner has an older one (full steps: [[#ci-steps]]):

```shell
dotnet tool restore
dotnet {{tool}} run-workflow workflow.yaml
```

## Global install

For one machine, install the tool globally and run it as `{{tool}}`, without
the `dotnet` prefix:

```shell
dotnet tool install -g DemaConsulting.SpdxTool
```

## More help

`dotnet {{tool}} help TOPIC` prints a topic, and `dotnet {{tool}} help COMMAND`
the card of a command, such as `dotnet {{tool}} help validate`. Add
--search WORDS to find a topic, and --json to get any help answer as JSON.
This help describes {{tool}} {{version}}.
