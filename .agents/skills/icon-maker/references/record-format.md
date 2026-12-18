# Per-attempt record

Shared storage and handoff contract for designer, descriptor, and maker. Resolve the default path from the target project's root, not the skill's installation path. A user-specified output location takes precedence.

## Allocate and snapshot

Use `.res/agent-gen/icons/<icon-name>/vNNN/`, choosing the next unused version. Keep a stable lowercase hyphenated icon name when practical; a safe fallback is `app-icon`. Create a new folder for a requested revision and retain earlier attempts.

- `prompt.txt`: exact submitted prompt when known, or the prepared prompt when submission has not occurred or a manual submission's text is unconfirmed. State which it is in the record.
- `record.md`: the fields below.
- `inputs/`: copies of every image actually attached, including the supplied source, a prior result, and selected style-sheet/individual reference inputs.
- `icon.png`: actual generated PNG or permitted lossless conversion. It does not exist before generation returns a result.

Use ordered unique input names such as `01-source.svg`, `02-style-sheet.png`, and `03-prior-result.png`. Preserve copied bytes. If a generator requires a raster derivative of a supplied SVG, retain the SVG and the attached PNG and distinguish the archival source from the actual ordered attachments. Keep local input paths inside the attempt and reference attached files by role/order in the prompt.

Adapt presentation to the chosen generator's supported formats and image count. Snapshot the actual sheet or individual images submitted, update attachment order in both prompt and record, and preserve a prepared prompt separately when the actual submission differs. Store only known provenance; a transient upload's original path may be unavailable.

## Record template

Fill every applicable field. Use `none`, `unknown`, or `not checked` instead of invented facts. The input table lists the exact selected image files, with archival originals listed separately. For `prepared` or `awaiting-generation`, these are ready-to-attach package files, not a claim that submission occurred. For a connected submission, the table must match the files actually sent. After a manual return, retain the prepared input history and record any user-confirmed changes; mark unconfirmed submission text, attachment order, and settings as unknown rather than assuming the package was uploaded unchanged.

```markdown
# <Icon name> / <version>

## Request

- Task: new icon | transformation | revision
- Status: prepared | awaiting-generation | generated | requirements-unmet | generation-failed | user-approved
- Subject/function:
- User request:
- Identity to preserve:
- Requested changes:
- Primary/accent colors and color mode:
- Explicit variation: none | monochrome | perspective | other requested variation
- Parent attempt/prior result:
- Requested output: one transparent 1024 x 1024 PNG

## Generation

- Requested generator:
- Actual tool/provider/model:
- Exposed settings:
- Submission/result time if known:
- Prompt file and whether actual submission is confirmed: prompt.txt
- Prepared prompt if submission changed:
- Manual upload instructions or failure details:

## Attached inputs

| Order | Local filename | Role | Original provenance |
|---|---|---|---|
| 1 | inputs/... | source identity / style / prior result | known origin or unknown |

Archival originals or derivatives not attached:

## Result and checks

- Actual result file:
- Format and dimensions:
- Background alpha findings:
- Light/dark-background visual inspection:
- Identity, arrangement, and proportions:
- Requested changes, colors, and variation:
- Style and small-size readability:
- Unperformed checks:
- Unmet requirements:
- User approval: none unless explicitly received
```

## Status and completion

Descriptor finishes at `prepared`. Maker uses `awaiting-generation` for a complete manual upload package, `generation-failed` for a failed tool request, and `generated` or `requirements-unmet` for a returned result after checks. `user-approved` requires explicit approval of the output, not approval of the skill design.

An awaiting package contains a usable prompt, ordered image inputs, and upload instructions with no invented icon. A manually returned image completes its existing attempt. A new generation or artwork change creates a new attempt linked to its parent.

Preserve non-PNG results in their actual format. A lossless conversion can add `icon.png`; preserve the returned source and record the conversion. Resampling, cropping, and removing an opaque background change the image and require a requested revision. Never report a result as 1024 × 1024 or transparent based only on the prompt or a filename.
