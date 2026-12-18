# Soft Chromatic Geometry

Canonical style rules distilled from the preferred GPT interpretation and the supplied design-language document. This is an independent Google-inspired language, not an official Google guideline. Palette values and measurements are working approximations, not verified brand specifications.

## Form and identity

- Use bold filled circles, semicircles, capsules, rounded cards, broad arcs, and thick structural bands. Round exposed corners and endpoints; retain internal angles needed by the subject.
- Start with a recognizable silhouette and intentional negative space. Use only details that help recognition at small sizes. One dominant metaphor can include multiple identifying motifs from a supplied source.
- Preserve a source icon's important shapes, arrangement, proportions, holes, and overlaps. Color/fill treatment can replace heavy outlines while retaining identity.
- Keep robust contrasting glyphs. White is common, not universal: mint-on-dark and navy elements are deliberate reference variants. Subject-essential numerals or symbols need not be removed.
- Balance optical size across tall, circular, and open silhouettes without forcing identical bounds or arbitrary surrounding badges.

## Color and gradients

Three modes are supported:

1. Dominant hue with a restrained accent transition.
2. Segmented multicolor with distinct structural regions and selected blending.
3. Continuous multicolor distributed deliberately inside one silhouette.

The fixed reference pack directly demonstrates the first two. A dedicated continuous-multicolor exemplar is not supplied in this library; describe that mode from these rules and avoid claiming an unavailable Maps/Gemini/G reference is attached.

Core color anchors live in [the canonical master prompt](master-prompt.md). These additional reference colors support backing layers and deliberate glyph/palette variants:

| Additional working color | Approximate sRGB | Typical role |
|---|---|---|
| Pale blue | `#BBE2FF` | Backing layer |
| White | `#FFFFFF` | Default glyph |
| Forest green | `#005143` | Dark palette variant |
| Navy | `#181F4F` | Dark element variant |
| Mint | `#DAF9D4` | Glyph on dark green |

Preserve meaningful supplied colors even when they differ from these anchors. Prefer broad smooth blue-to-sky/lilac, green-to-sky, amber-to-yellow/pink, or red-to-pink transitions. Keep substantial areas of the main hue. Clip color variation to crisp silhouettes; maintain deliberate hard boundaries in segmented marks.

## Depth and finish

Default to frontal, predominantly planar geometry. Necessary folds, offsets, backing layers, or overlaps provide shallow depth. Gradient direction can suit the object; the language does not impose a shared physical light source.

Keep gradients smooth and texture-free. "Luminous" means soft interior color, with crisp exterior contours. The default omits strong cast shadows, external glow, pronounced bevels, thick extrusion, photorealistic materials, glass refraction, and glossy reflections.

Reference-sheet backgrounds and labels are presentation. Deliver isolated artwork with true transparency by default, without an added app tile, watermark, caption, or unrelated brand mark.

## Working proportions

Use optical adjustments rather than treating these as recovered vector measurements:

- About 10–12% clear space per side along the silhouette's longest canvas dimension.
- Broad glyph marks and openings that remain separated when downscaled.
- One principal gradient treatment per major face, with at most one smaller accent where useful.
- Modest secondary-layer offsets and rotation. Keep the main face frontal by default.

## Requested variations

Monochrome retains the geometry, internal gradients, and contrast while replacing the chromatic anchors with the requested grayscale values. Perspective uses the specified angle and visible surfaces while keeping the language's crisp geometry and restrained finish. Update the default prompt's palette/view clauses consistently. See [selected examples](examples.md) for these branches.

## Quality check

1. Does the silhouette communicate the intended subject and preserve supplied identity?
2. Are geometry, glyphs, negative spaces, and important overlaps clear at 24, 32, and 48 px?
3. Are rounding and visual weight consistent with the supplied reference pack?
4. Are gradients broad, clipped, and subordinate to recognizable color regions?
5. Is depth shallow and intentional, with any monochrome/perspective exception matching the request?
6. Does the result have the actual requested dimensions and transparent background, without presentation elements or visible rendering artifacts?
