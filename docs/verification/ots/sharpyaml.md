## SharpYaml

### Verification Approach

SharpYaml is verified by two kinds of evidence. The integration tests exercise the RunWorkflow command with YAML
workflow files through the `YamlLoader` unit, and confirm that the library correctly parses workflows and that
errors carry location information. The tests in `test/DemaConsulting.SpdxTool.Tests/Ots/SharpYamlTests.cs`
drive the public event API of the package directly and record the behaviors that the loader builds on and that its
own tests cannot show on their own (the event stream, the alias event that is not a node event, the nesting limit,
the character set, and the reason and mark of a failure), so that a SharpYaml upgrade that changes one of them
fails there first. These tests use only the public event API and never the unbounded model loader of the
package.

The SelfTest subsystem provides additional end-to-end coverage: the `--validate` flag exercises all registered
commands, many of which read YAML workflow steps, confirming that SharpYaml functions correctly in the deployed
tool environment. The self-validation test `SpdxTool_SelfTest_ValidateFlag_Succeeds` covers this scenario.

No vendor test results or third-party compliance reports are required; sufficient coverage is provided by the
integration tests, the SharpYaml behavior tests, and the self-validation suite described above.

### Test Scenarios

**Workflow Execution**: Verifies that SharpYaml correctly parses well-formed workflow files and that the steps
run with their parameters. This scenario is tested by `RunWorkflow_Run_ValidWorkflowFile_ExecutesWorkflow`,
`RunWorkflow_Run_WithDefaultParameters_UsesDefaults`, `RunWorkflow_Run_WithSpecifiedParameters_UsesSpecified`, and
`SpdxTool_SelfTest_ValidateFlag_Succeeds`.

**Invalid Workflow Reporting**: Verifies that an invalid workflow is reported as an error, and that a syntax error
is reported with the line and column of the problem. This scenario is tested by
`RunWorkflow_Run_InvalidWorkflowFile_ReportsError` and `RunWorkflow_Run_SyntaxError_ReportsLineAndColumn`.

**Scalar Events**: Verifies that each scalar is reported with its raw text (a null spelling keeps its spelling), its
style, its tag, its anchor, and a zero-based start mark. This scenario is tested by
`SharpYaml_Parser_Scalars_ExposeRawTextTagAnchorAndZeroBasedMarks`.

**Alias Event**: Verifies that an alias, including one used as a mapping key, is an event of its own type that is
not a node event. This scenario is tested by `SharpYaml_Parser_Alias_IsAnEventThatIsNotANodeEvent`.

**Every Document**: Verifies that the parser reports one document start for each document of a stream. This
scenario is tested by `SharpYaml_Parser_Stream_ReportsEveryDocument`.

**Nesting Limit**: Verifies that a document nested to the limit is read and that a document one level deeper fails
with a reason and a mark. This scenario is tested by `SharpYaml_Parser_NestingLimit_RefusesDeeperDocumentWithMark`.

**Syntax Error Reason and Mark**: Verifies that a syntax error carries a reason and a zero-based mark. This
scenario is tested by `SharpYaml_Parser_SyntaxError_ReportsReasonAndZeroBasedMark`.

**Character Set**: Verifies that a control character outside the YAML character set is refused with the mark of
the character. This scenario is tested by `SharpYaml_Parser_ControlCharacter_IsRefusedWithMark`.

**Failure Creation**: Verifies that a failure created with a mark and a reason, as the commands do for a missing
step input and the YAML loader does for the defects it finds itself (a repeated key, an alias without an anchor),
keeps both. This scenario is tested by `SharpYaml_YamlException_CreatedWithMarkAndReason_KeepsBoth`.

**Expected Package**: Verifies that the assembly is the SharpYaml package, whichever version the build resolves. This
test ties nothing to one version and is not evidence for a behavior of the library; it is
`SharpYaml_Assembly_IsTheExpectedPackage`.

### Requirements Coverage

Each entry gives the requirement, its scenario in parentheses, and the test methods that verify it.

- SpdxTool-OTS-SharpYaml (Workflow Execution): `RunWorkflow_Run_ValidWorkflowFile_ExecutesWorkflow`,
  `RunWorkflow_Run_WithDefaultParameters_UsesDefaults`, `RunWorkflow_Run_WithSpecifiedParameters_UsesSpecified`,
  `SpdxTool_SelfTest_ValidateFlag_Succeeds`
- SpdxTool-OTS-SharpYaml (Invalid Workflow Reporting): `RunWorkflow_Run_InvalidWorkflowFile_ReportsError`,
  `RunWorkflow_Run_SyntaxError_ReportsLineAndColumn`
- SpdxTool-OTS-SharpYaml (Scalar Events): `SharpYaml_Parser_Scalars_ExposeRawTextTagAnchorAndZeroBasedMarks`
- SpdxTool-OTS-SharpYaml (Alias Event): `SharpYaml_Parser_Alias_IsAnEventThatIsNotANodeEvent`
- SpdxTool-OTS-SharpYaml (Every Document): `SharpYaml_Parser_Stream_ReportsEveryDocument`
- SpdxTool-OTS-SharpYaml (Nesting Limit): `SharpYaml_Parser_NestingLimit_RefusesDeeperDocumentWithMark`
- SpdxTool-OTS-SharpYaml (Syntax Error Reason and Mark): `SharpYaml_Parser_SyntaxError_ReportsReasonAndZeroBasedMark`
- SpdxTool-OTS-SharpYaml (Character Set): `SharpYaml_Parser_ControlCharacter_IsRefusedWithMark`
- SpdxTool-OTS-SharpYaml (Failure Creation): `SharpYaml_YamlException_CreatedWithMarkAndReason_KeepsBoth`
