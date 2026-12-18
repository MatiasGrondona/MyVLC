# Canonical master prompt

The preferred GPT master prompt supplies the default language below. Descriptor specializes it with the actual brief, source identity, ordered image roles, and requested exceptions. It is a template, not a fixed prompt that contradicts a user's variation request.

Replace every bracketed slot before saving a generator-ready prompt. For transformations or revisions, replace "original app icon" with the appropriate task and add concrete preservation requirements. The normal output is one transparent 1024 × 1024 PNG. A requested background or another explicit output instruction overrides that default.

```text
Create one original app icon for [SUBJECT OR FUNCTION].

Use the attached icon references as guidance for shape language, visual weight, color treatment, and shallow layering. Apply their shared style to a new symbol appropriate to the subject.

Make a clear, compact, front-facing silhouette from bold filled geometry: rounded rectangles, circles, semicircles, broad arcs, capsules, or thick structural bands. Use generous rounding on exposed corners and endpoints, intentional negative space, and only the details needed for immediate recognition.

Color mode: [DOMINANT HUE / SEGMENTED MULTICOLOR / CONTINUOUS MULTICOLOR].
Main color: [PRIMARY COLOR FAMILY].
Accent: [ACCENT COLOR FAMILY].

Favor saturated blue, green, red, yellow, or amber, with sky-blue, lilac, or pink transitions where appropriate. Approximate anchors: blue #3186FF, green #0EBC5F, red #FC413D, bright yellow #FFDB0F, amber #FFBF01, sky blue #76BBFF, lilac #A9A8FF, pink #FF63A0.

Keep the silhouette and glyph edges crisp. Place broad, smooth gradients inside the filled shapes and preserve substantial areas of the main hue. For segmented multicolor, retain clear structural boundaries and blend selected areas only. For continuous multicolor, distribute the hues deliberately across the silhouette.

Add at most one or two subtle depth cues if appropriate: a small offset backing shape, a folded corner, or a shallow overlap. Keep the main shape frontal. If a glyph is needed, make it simple, white, robust, and rounded at its endpoints.

Use a clean, luminous, vector-like finish with predominantly planar surfaces. Keep the icon readable at small sizes. Center it optically on a square canvas with approximately 10–12% clear space along its longest dimension. Preserve natural proportions.

Output: [TRANSPARENT BACKGROUND / PLAIN WHITE BACKGROUND], one isolated icon, high resolution, no caption or watermark, and no added words or numerals unless explicitly required by the subject.

Exclude photorealistic materials, thick extrusion, isometric perspective, pronounced bevels, glossy specular reflections, glass refraction, grain, surface texture, dark body outlines, strong cast shadows, exterior glow halos, and excessive detail.
```

Set a generator's separate transparency control to match the prompt when available. A textual transparency request does not establish a real alpha channel. Color anchors are approximate image-generation guidance; exact editable colors belong to separately requested vector reconstruction.
