---
name: icon-designer-gemini
description: Gemini-specific all-in-one app icon designer in Soft Chromatic Geometry. Authors pure, self-contained, multi-layered vector SVG code directly (no raster AI image generation or external scripts), with optional external prompt/upload packaging when explicitly requested.
---

# Icon Designer

Design, restyle, and revise app icons in Soft Chromatic Geometry (a clean, planar vector icon language built from 2 to 5 bold rounded geometric shapes, smooth clipped internal gradients, and shallow layered depth). By default, author **pure, self-contained, multi-layered vector SVG code** directly without using raster AI image generation or external scripts, so the skill works cleanly in every Gemini environment.

## When to Use

- Creating a new app icon in Soft Chromatic Geometry from a concept, description, or inspiration image.
- Transforming or restyling an existing source icon while preserving its identifying motifs, arrangement, and proportions.
- Revising an icon's colors, vertex gradients, shapes, rounding, or framing.
- Producing explicit variations such as monochrome grayscale, tilted frontal views, or perspective angles.
- Preparing a generator-ready prompt or portable manual upload package for an external image generator (such as ChatGPT).

## Steps

### 1. Resolve the Brief

1. Identify the task type: new icon, transformation, revision, prompt-only request, upload package, or style advice. Answer informational questions directly without generating artwork.
2. Inspect any supplied source icon or inspiration image before designing. Capture the app or function, identifying motifs, arrangement, proportions, palette, and requested changes.
3. For a new icon with an unclear visual metaphor, propose 2 to 3 brief geometric concepts with color palettes and wait for the user's choice. Proceed directly when the subject and palette are clear.
4. Distinguish loose inspiration from strict restyling:

   - **Loose inspiration** ("use as inspiration", "doesn't need to be 1-to-1"): distill the core metaphor into 2 to 5 bold solid rounded shapes and discard dark launcher tiles, thin wireframe strokes, neon glow, and tiny sub-elements.
   - **Strict restyling** ("restyle this icon", "keep the exact layout"): preserve identifying motifs, arrangement, proportions, and meaningful colors while rebuilding the finish in Soft Chromatic Geometry.

5. **Default output mode:** Author a clean, self-contained, multi-layered **SVG** directly. **Never call raster AI image generation** unless the user explicitly asks for an AI-generated raster image. If the user explicitly requests a prompt or upload package for ChatGPT or another external generator, follow Step 4 instead.

### 2. Design the Multi-Layered SVG

1. Read `references/design-language.md` and `references/svg-layering-guide.md`.
2. When helpful for structural patterns (folded corners, overlapping segments, or color blooms), reference the bundled SVGs in `assets/style-references/originals/` (such as `google-docs.svg`, `google chat.svg`, `google slides.svg`, `google drive.svg`, or `google tasks.svg`).
3. Build the SVG cleanly using these rules:

   - **Canvas:** `width="1024" height="1024" viewBox="0 0 100 100" fill="none" xmlns="http://www.w3.org/2000/svg"` with a completely transparent background (no background `<rect>`, no dark box, and no rounded-square app tile unless explicitly requested).
   - **Margins and centering:** Keep the full silhouette optically centered within `x: 10..90, y: 10..90` (10-12% clear space along the longest dimension).
   - **Bold simple geometry:** Use 2 to 5 solid, generously rounded shapes (`<rect>`, `<circle>`, or smooth `<path>` shapes such as the pre-computed rounded hexagons in `references/svg-layering-guide.md`) so the silhouette stays crisp at 24, 32, and 48 px.
   - **Layered clipped gradients:** For each main shape, stack a rich base fill (`#PRIMARY` or `<linearGradient>`) with one or more `<radialGradient>` or `<linearGradient>` blooms clipped strictly inside that shape's `<clipPath>` (placed at specific corners or vertices as requested).
   - **Shallow depth and glyphs:** Use only subtle shape overlaps, offset backing shapes, or folded corners for depth. Keep interior glyphs simple, solid white (`#FFFFFF`), rounded (`stroke-linecap="round" stroke-linejoin="round"`), and bold (`stroke-width` 6 to 8 on a `100 x 100` viewBox). Never add `<feGaussianBlur>` outer glows, drop shadows, thin wireframe strokes, or decorative noise.

### 3. Verify and Deliver the SVG

1. Before returning the SVG, mentally verify every checklist item from `references/design-language.md`:

   - Every `<clipPath>`, `<linearGradient>`, and `<radialGradient>` `id` is unique and referenced accurately.
   - All shapes stay within `10..90` on the `100 x 100` canvas with balanced optical centering.
   - Every vertex or corner bloom is clipped inside its shape so outer edges stay razor-sharp.
   - Zero background rectangles, app tiles, outer glows, watermarks, or unrequested text.
   - Silhouette and any negative space remain readable when scaled down to 24px.

2. Deliver the complete, ready-to-use SVG:

   - If you are in a standard chat environment, output the full SVG directly in a clean `svg` code block (or interactive Canvas preview if available) along with a brief summary of the layers, palette, and how to tweak colors or angles.
   - If file-saving tools are available in your environment, save the `.svg` file and present it directly to the user.
   - **Optional local PNG export via VectorCraft CLI (when available):** If running locally with shell access and VectorCraft installed (`vectorcraft-cli` on `PATH`, or `'C:\Program Files\ArtCraft\VectorCraft\vectorcraft-cli.exe'` on Windows), convert the saved `1024 x 1024` SVG directly to a transparent `1024 x 1024` PNG and inspect the returned JSON for empty `warnings`:

     ```powershell
     & 'C:\Program Files\ArtCraft\VectorCraft\vectorcraft-cli.exe' convert '<icon.svg>' '<icon.png>'
     ```

     Use `convert` directly rather than loading `vectorcraft-cli commands` (keep authoring in direct SVG for minimal token usage, and skip this step in chat-only environments without shell access).

### 4. External Prompt or Upload Package (Only When Explicitly Requested)

If the user explicitly asks for a prompt-only result or a manual upload package for ChatGPT or another external generator:

1. Read `references/master-prompt.md`, `assets/style-references/index.md`, and `references/record-format.md` (plus `references/examples.md` for monochrome or perspective variations).
2. Prepare the exact model-facing prompt and ordered reference-image roles (using `default-sheet.png` or selected PNGs from `assets/style-references/raster/`) with brief upload instructions.

## Gotchas

- **No executable scripts in this skill:** Author pure SVG directly without relying on Python or shell scripts so the skill runs cleanly in Gemini Chat and all other Gemini surfaces.
- **Never fall back to raster AI image generation:** Raster image generation adds dark launcher tiles, neon outer glow, and wireframe clutter. Always output multi-layered vector SVG unless the user explicitly asks for a raster image.
- **Always clip vertex and corner blooms:** Place every `<radialGradient>` vertex highlight inside a `<clipPath>` matching its shape so there is zero outer halo or color bleed.
- **Avoid "luminous" outer blur effects:** Never use `<feGaussianBlur>` filters; achieve Soft Chromatic Geometry's bright interior glow strictly with smooth internal gradients clipped inside crisp vector edges.
- **Tilted vs. perspective:** A tilted frontal view rotates the 2D composition via `transform="rotate(deg, 50, 50)"` without adding 3D top or side faces unless perspective was explicitly requested.
