# Icon creation and transformation workflow

Status: implemented and validated. The user confirmed shared understanding on 2026-10-07.
Date: 2026-10-07

## Problem statement

Matias needs reusable skills that create app icons and transform existing icons into the preferred GPT-derived design language. The skills travel with new projects, retain the original icon's identity, and prepare generation inputs for whichever image model the user selects.

## Solution

Three skills form one workflow. `icon-designer` is the automatic entry point. It explicitly follows `icon-descriptor` to prepare the prompt, then `icon-maker` to generate or prepare a portable upload package. The downstream skills also support direct user invocation.

The default language is Soft Chromatic Geometry as described in the supplied GPT material: bold rounded filled geometry, saturated color, broad internal gradients, crisp contours, and shallow layering. Monochrome and perspective are explicit requested variations. This is an independent interpretation of supplied Google-inspired references, not an official Google specification.

## User stories

1. As an app author, I want an existing icon restyled while preserving its identifying motifs, arrangement, and important proportions.
2. As an app author, I want a new icon generated directly when its metaphor and palette are clear.
3. As an app author, I want two or three brief concept choices when the subject of a new icon is unclear.
4. As an app author, I want meaningful existing colors preserved, and new colors proposed with new concepts.
5. As an app author, I want explicitly requested monochrome or perspective variations without changing the default style.
6. As a user, I want to run the descriptor or maker individually without those stages being selected automatically from an ordinary request.
7. As a user, I want to choose ChatGPT now and another image generator later without rewriting the style or prompt instructions.
8. As a user, I want a complete upload package when the chosen generator is unavailable through connected tools.
9. As a user, I want the exact prompt, actual reference inputs, generator information, and checks retained for every attempt.
10. As a user, I want revisions saved separately so previous prompts, inputs, and results remain available.
11. As a project author, I want the three copied skill folders to work after the original resource folder is removed.

## Workflow and stage contracts

### Designer

Activate for requests to create, transform, or revise an app icon. An informational question may receive advice without initiating image generation.

Resolve whether the request is a new icon, transformation, or revision. Inspect a supplied icon before describing it. Establish the subject, colors, preservation requirements, requested changes, optional variation, and requested generator. ChatGPT is the user's initial generator preference; respect a later selection.

For an unclear new subject, offer two or three brief concepts with proposed colors and wait for a selection. For a clear metaphor and palette, proceed directly. During transformations, preserve meaningful existing colors unless the request changes them. Ask only when a missing choice would substantially change the icon.

Hand the resolved brief and source-image references to the descriptor, then pass its exact prompt and ordered image inputs to the maker. These are explicit named stages in one coordinated workflow, not a requirement to create subagents or select separate text models.

### Descriptor

Read the canonical master prompt and the relevant style rules. Produce an icon-specific prompt that describes geometry, meaningful motifs, relative arrangement, colors, gradients, depth, composition, requested variation, and output requirements.

A transformation preserves identity while changing shape treatment, color, and finish. Replacing the concept requires an explicit redesign request. A revision names the prior result, requested changes, and details that must remain stable.

For perspective or monochrome, adapt the default prompt so it expresses the requested exception consistently. Load corresponding examples only for that branch.

Output the exact generator-ready prompt and an ordered image-input list. Label image roles explicitly: source identity, style reference, or prior result to revise. The model-facing prompt refers to attached images rather than assuming a generator can read project paths. Descriptor-only use prepares these artifacts without initiating image generation.

### Maker

Use the prepared prompt and references with the selected generator. Do not independently redesign the subject or silently choose another model.

If a suitable connection is available, submit the prepared inputs and record the actual generator and settings exposed by the tool. Match tool-level transparency controls to the request where available. Preserve the exact submitted prompt, including any required tool-specific additions.

If the selected generator is unavailable, prepare the prompt and image files for manual upload. Mark the record as awaiting generation. Do not create a placeholder icon or claim generation occurred. Incorporate the returned result into that attempt when the user supplies it.

For a returned result, inspect its dimensions, actual transparency, source-identity preservation, requested colors and variation, and visible style compliance. Check recognition at small sizes where practical. Report failures alongside the result. Allow lossless file conversion. Resizing, cropping, removing a background, changing artwork, and another generation are not lossless conversion; perform them only as a requested revision.

The successful initial deliverable is one transparent 1024 x 1024 PNG plus the prompt and reference record. If the generator returns a nonconforming result, retain its actual properties and report the unmet requirements rather than claiming success.

## Invocation and portability

Only designer has an automatic user-request trigger. Descriptor and maker use explicit-only metadata, matching this repository's `disable-model-invocation: true` frontmatter and `agents/openai.yaml` policy convention.

Designer coordinates the helper stages through explicit relative file references. Use native skill invocation only where the host permits it. A host may block invocation of an explicit-only skill by another skill; these flags do not guarantee native cross-skill chaining. Respect a rejected invocation and explain the required explicit user handoff instead of bypassing the rejection.

The core instructions and image-input contract remain independent of a specific tool, provider, or model ID. Keep invocation metadata separate from the portable workflow text. Resolve paths from the installed skill folders and target project root. Copy all three skill folders together.

## Resource ownership and layout

The following layout is intentional because the user explicitly requested file and folder conventions.

```text
.agents/skills/
  icon-designer/
    SKILL.md
    agents/openai.yaml
  icon-descriptor/
    SKILL.md
    agents/openai.yaml
    references/
      master-prompt.md
      design-language.md
      examples.md
  icon-maker/
    .gitattributes                 preserve original SVG bytes in Git
    SKILL.md
    agents/openai.yaml
    references/
      record-format.md
    assets/
      style-references/
        index.md
        originals/                 all 21 supplied inspiration files
        raster/                    PNG derivatives needed for generation
        default-sheet.png
      examples/
        index.md
        original-gpt/              the four GPT Gradient example icons
        variations/                selected monochrome/perspective examples
```

The master prompt has one authoritative home. The design-language document owns the style rules and approximate palette. Descriptor examples own selected prompt examples and link their corresponding images. Maker's reference index owns the fixed pack, conditional choices, provenance, and source-to-raster mappings. Maker's record-format document owns the shared per-attempt record fields.

Copy all 21 inspiration files without altering their source bytes. The two Forms files are different designs and both remain in the library. Preserve SVG originals and create transparent PNG derivatives for image generators that require raster files. Rasterize the vector geometry at the intended resolution rather than enlarging a 24 px screenshot.

The fixed default pack is Docs, Chat, Slides, Drive, and Tasks. It covers cool and warm gradients, folded sheets, rounded silhouettes, backing layers, segmented multicolor, and deliberate negative space. Provide a reference sheet for convenient uploading and retain individual files for generators that support separate image inputs. Optional subject-specific references come from the copied library.

Keep the four supplied `GPT - Gradient...` images as examples, plus selected monochrome and perspective examples with their corresponding prompts. Generated examples are conditional references, not automatic additions to the fixed pack. Additional generated images enter the active style pack only after the user approves that use.

Exclude unused AI comparison prompts and unselected experiments from the finished skill bundle. The original resources are migration inputs only. Finished skill instructions, examples, and assets have no dependency on `.res/icons res`. Do not delete that original folder as part of this task.

## Per-attempt files

```text
.res/agent-gen/icons/<icon-name>/
  v001/
    prompt.txt
    record.md
    inputs/
      ...                          source/prior result and attached references
    icon.png                       only after generation returns a PNG result
  v002/
    ...
```

Choose a stable readable icon name and the next unused version folder. Retain every attempt without overwriting an earlier folder.

`prompt.txt` contains the exact submitted prompt when known, or the prepared prompt when awaiting generation or a manual submission's text is unconfirmed. State its provenance in the record. If a tool forces a change to the submitted prompt, retain the prepared text separately and update `prompt.txt` to the actual submission. A manually returned image does not prove that the prepared prompt and attachment order were submitted unchanged; retain known input history and record confirmed changes or unknown details honestly.

`record.md` contains:

- Request and stage: new icon, transformation, or revision.
- Status distinguishing prepared/awaiting generation, generated, requirements unmet, and user-approved.
- Subject, source identity requirements, requested changes, palette, and explicit variation.
- Parent attempt and prior result for a revision.
- Ordered attached inputs with filenames, roles, and original provenance where known.
- Requested generator and actual generator/settings when exposed. Mark unknown details as unknown.
- Actual result filename, dimensions, format, and transparency findings.
- Visible compliance findings and any unmet requirements.

`inputs/` snapshots the supplied source, any prior result used as an input, and every reference actually attached, including a reference sheet or PNG derivative. The attached-file record points to these local snapshots, so replay does not depend on an unchanged shared library or a temporary user attachment.

An awaiting-generation attempt contains the complete upload package and no invented result. Preserve a returned file in its actual format until a permitted lossless conversion produces `icon.png`.

Authored project knowledge belongs in `docs/specs/` and glossary terms in `GLOSSARY.md`. Point-in-time interview records and icon attempts belong in `.res/agent-gen/`. ADRs are reserved for decisions meeting the existing repository criteria.

## Validation decisions

Validate the three skill entrypoints, explicit-only metadata, and every relative reference. Check copied inspiration files against their originals, inspect raster derivatives and the default sheet, and confirm the installed bundle has no operational reference to the original resource folder.

Exercise the workflow through dry-run requests for a new icon, an identity-preserving transformation, an unclear concept, monochrome and perspective variations, a revision, unavailable selected generation, and a nonconforming returned image. Confirm the observable handoffs and saved artifacts. Do not initiate paid image generation merely to validate skill authoring.

Review against this spec and for unnecessary machinery. Add a helper script only when a demonstrated repeated operation warrants it. A successful dry run proves preparation and packaging, not actual generation quality or native skill chaining on every host.

## Out of scope

- Editable SVG reconstruction and platform launcher packaging unless separately requested.
- Automatically installing a result into an app.
- Automatic artwork correction or repeated generation.
- Silent provider/model substitution.
- Deleting the original `.res/icons res` folder.
- Changes to unrelated skills or project configuration.

## Completion criteria

The three skill folders, canonical documents, copied reference library, raster inputs, reference sheet, and selected examples are present and self-contained. Invocation settings express the intended discovery boundaries with host limitations stated. Dry-run handoffs preserve identity and requested variations, prepare portable generation inputs, and retain per-attempt records without false generation claims. Reference, provenance, and structure checks pass.
