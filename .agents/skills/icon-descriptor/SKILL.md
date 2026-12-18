---
name: icon-descriptor
description: Prepare a generator-ready app-icon prompt from a resolved brief, the shared style, and any supplied source artwork.
disable-model-invocation: true
---

# Icon descriptor

Prepare a prompt and reproducible image inputs. Run as a named stage from designer or on an explicit user request. This stage finishes with prompt artifacts, without calling an image generator.

## Prepare the prompt

1. Read the resolved brief, or resolve missing essential information using [designer's request rules](../icon-designer/SKILL.md#resolve-the-request). Inspect source/prior-result images before describing their contents.
2. Read [the master prompt](references/master-prompt.md) and [the design language](references/design-language.md). Use GPT-derived Soft Chromatic Geometry by default.
3. For a transformation, describe the actual identifying motifs, arrangement, relative proportions, and negative space to preserve. Rebuild treatment rather than inventing a replacement subject. For a revision, name the prior result and separate requested changes from details to preserve.
4. Fill the subject, geometry, color mode, primary/accent colors, gradient placement, necessary depth cues, and composition. Use meaningful source colors unless changed. White is the normal glyph color, with deliberate palette exceptions where the brief requires them.
5. Apply explicitly requested exceptions consistently. For monochrome, remove chromatic palette suggestions. For perspective, replace frontal-view instructions with the requested angle while retaining simple geometry and restrained depth. Read [variation examples](references/examples.md) only for those branches. A rotated frontal view is not the same as perspective.
6. State one isolated transparent 1024 × 1024 PNG, crisp edges, optical centering, and small-size readability. Preserve subject-required text or numerals only when requested or essential to the supplied identity. Treat hex values as guidance to the image model, not a guarantee of pixel-exact color.

The model-facing prompt directly instructs creation or editing. Keep preparation-only limits and orchestration notes in the workflow/record, not in `prompt.txt`; an upload-ready prompt must not tell the generator to wait for a later request.

## Package the handoff

7. Read [the style-reference index](../icon-maker/assets/style-references/index.md) and select the fixed pack in its documented presentation. Keep the source/prior-result roles separate from style references. Load conditional references only when relevant; generated examples require the user's approval before becoming active style inputs.
8. Follow [the shared record format](../icon-maker/references/record-format.md). Allocate an attempt, snapshot the actual image inputs, save the prompt to `prompt.txt`, and populate `record.md` with status `prepared`.
9. Write image-role instructions into the prompt using the ordered attached-input list, for example "Image 1 is the original identity reference; image 2 is the style sheet." Explain that backgrounds, captions, and brand symbols in style references are presentation or examples, not the requested icon subject. Avoid local paths in the model-facing prompt.
10. Return the attempt path, exact prompt, ordered input filenames and roles, and any unresolved requirement. Designer passes this prepared attempt to maker; direct descriptor use stops here.

Save the brief in the shared record so maker can check identity without reinterpreting the user's request. If a referenced image is unavailable, report the missing input rather than pretending to have inspected it. Preserve existing attempt files; a requested revision gets a new version folder.
