---
name: icon-maker
description: Generate an app icon from a prepared prompt and image inputs, or prepare a portable upload package for the selected generator.
disable-model-invocation: true
---

# Icon maker

Run from a prepared descriptor attempt or an explicit user request. Use the selected image generator; keep the prompt's subject and style decisions intact.

## Prepare the attempt

1. Read [the record format](references/record-format.md) and the supplied attempt's `record.md`, `prompt.txt`, and image-input list. If called directly with a ready prompt, allocate and populate the same structure. When prompt preparation is needed, request or explicitly follow [descriptor](../icon-descriptor/SKILL.md) where the host permits it.
2. Inspect source/prior-result images and style inputs. Verify that every listed attachment exists in `inputs/`, has its correct role and order, and is supported by the chosen generator. [The reference index](assets/style-references/index.md) supplies raster derivatives and sheet/individual alternatives.
3. Record the requested generator. ChatGPT is the initial preference, but another user selection takes precedence. A connected tool must match that selection; if the provider cannot be established, prepare the manual package rather than silently substituting.

## Generate or hand off

4. When the chosen generator is connected and generation was requested, submit the exact prepared prompt with the listed inputs. Set tool-level background/transparency and dimensions to match the request where supported. Preserve any tool-mandated prompt addition in the actual `prompt.txt`; retain the prepared prompt separately if changed. Record only the actual generator/model/settings the tool exposes, marking unknown values as unknown.
5. Otherwise, mark `record.md` as `awaiting-generation` and return the exact prompt and ordered `inputs/` files with brief upload instructions. An awaiting package has no placeholder result and makes no generation claim. Generator input limits can require the documented style sheet instead of separate style images; snapshot the actual submitted representation and update the prompt's image numbering.
6. Save a returned image into the same attempt, retaining its actual format and dimensions. Use `icon.png` for a PNG result or a permitted lossless conversion. When the user returns a manually generated image, complete its awaiting attempt rather than allocating another attempt solely for delivery.

For manual returns, distinguish the known prepared package from confirmed submission details. Retain its prompt and input history, record confirmed changes, and mark unknown actual submission text, attachment order, and model/settings as unconfirmed.

## Check and report

7. Inspect actual dimensions and transparency with available deterministic image tools. An RGBA mode alone does not prove the background is transparent; check alpha values in the background. Inspect on light and dark backgrounds for a baked checkerboard, white tile, exterior glow/speckles, and unintended translucent interior areas. Mark unavailable checks as not checked.
8. Compare identifying motifs, arrangement, proportions, requested changes, palette, variation, and style against the brief and inputs. Check recognition at 24, 32, and 48 px where practical. Use [the canonical style checklist](../icon-descriptor/references/design-language.md#quality-check) for visible compliance.
9. Record the actual properties and findings. Use `generated` when checked requirements pass, or `requirements-unmet` when they fail. `user-approved` requires the user's approval of that result. A generator/tool failure is `generation-failed`, with any returned artifacts retained.
10. Show the result with links to its prompt and record, or show the awaiting upload package. Explain failed and unperformed checks. The successful initial deliverable is one transparent 1024 × 1024 PNG, its exact prompt, and reference record.

Lossless file conversion is allowed. Resizing, cropping, background removal, artwork correction, or another generation requires a requested revision and a new version folder. Do not retry generation automatically, change the selected model, infer exact unavailable model IDs, or install the result into an app.

## Portability

Use whichever available tools implement these steps; there is no fixed API, model ID, or mandatory image service dependency. Resolve sibling references from this skill's folder and output paths from the target project root. Native invocation restrictions remain in force; a rejected helper call requires an explicit user handoff.
