---
name: icon-designer
description: Create, transform, or revise an app icon in Soft Chromatic Geometry. Coordinates icon-specific prompt preparation and generation with the user's chosen image model.
---

# Icon designer

Coordinate an app-icon request through descriptor and maker. Copy these three sibling skill folders together; resolve links from this file and outputs from the target project root.

## Resolve the request

1. Determine the task: new icon, transformation, revision, or advice. An informational question may receive advice without generation.
2. Inspect any source icon and prior result. Establish the app/function, identifying motifs, their arrangement, important proportions, palette, requested changes, and requested generator. ChatGPT is the initial preference; respect another selection.
3. For a new icon with an unclear subject, offer two or three brief concepts with colors and wait for a choice. Proceed directly when the metaphor and palette are clear. During transformations, preserve meaningful existing colors unless the user changes them. Ask only when a missing choice would substantially change the result.
4. Preserve source identity when restyling. A new concept requires an explicit redesign request. Monochrome and perspective require explicit requests; ordinary restyling uses the default language.

The resolved brief includes the task, subject, source/prior-result paths if present, identity requirements, requested changes, primary/accent colors, variation, selected generator, and parent attempt for a revision. Treat unstated technical details as unknown rather than inventing them.

## Follow the stages

5. Explicitly read and follow [icon-descriptor](../icon-descriptor/SKILL.md), passing the resolved brief. Obtain its saved prompt, attempt folder, and ordered image-input list. A prompt-only request ends at this stage.
6. Explicitly read and follow [icon-maker](../icon-maker/SKILL.md), passing that prepared attempt. Generate directly from a sufficiently clear generation request; an upload-package request ends with the manual package.
7. Show the result or link the prepared upload package, exact prompt, and record. Explain unmet requirements. Retain history and let the user request artwork changes or another generation.

The requested successful result is one transparent 1024 × 1024 PNG. [Maker's record format](../icon-maker/references/record-format.md) owns file allocation, input snapshots, status, and record fields. Follow it rather than creating another storage convention.

## Invocation and bounds

Descriptor and maker are explicit stages, not independently inferred entry points. They also support direct user invocation. This workflow does not require subagents or a particular provider for the text stages.

These file references provide portable coordination. Use a native Skill call only where the host permits it. Explicit-only metadata can block native parent-to-helper invocation; after a rejected call, explain the required explicit user handoff and respect the rejection.

Use the selected image generator when connected; otherwise maker prepares a manual upload package. Do not silently substitute models, generate again to fix a failure, or install artwork into the app. SVG reconstruction and platform launcher packaging require separate requests.
