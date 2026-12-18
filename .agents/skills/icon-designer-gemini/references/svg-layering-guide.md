# SVG Layering Guide — Soft Chromatic Geometry

Practical SVG construction recipes for authoring clean, multi-layered Soft Chromatic Geometry icons directly on a `100 x 100` coordinate system (`width="1024" height="1024" viewBox="0 0 100 100"`).

## 1. Canvas & Safe Zone

Always start with an isolated transparent canvas:

```xml
<svg width="1024" height="1024" viewBox="0 0 100 100" fill="none" xmlns="http://www.w3.org/2000/svg">
  <defs>
    <!-- clipPaths and gradients with unique IDs -->
  </defs>
  <!-- 2 to 5 bold geometric layers -->
</svg>
```

- **Safe zone:** keep all visible silhouette geometry inside `x: 10..90`, `y: 10..90` (~10–12% clear margin along the longest axis).
- **Optical centering:** tall silhouettes (`width < height`) sit centered horizontally at `x = 50`; wide silhouettes (`width > height`) sit centered vertically at `y = 50`. Adjust 1–2 units when a fold, tail, or offset backing shifts visual weight.
- **No background tile:** omit any full-bleed `<rect>` or rounded-square app badge unless the user explicitly asks for one.

## 2. Color Anchors

| Role | Name | Hex | Typical Pairings |
|---|---|---|---|
| Primary | Saturated Blue | `#3186FF` | Lilac `#A9A8FF`, Sky `#76BBFF`, Pale Blue backing `#BBE2FF` |
| Primary | Saturated Green | `#0EBC5F` | Sky `#76BBFF` (or `#7FCCFD`), Deep Green backing `#01AF59` |
| Primary | Saturated Red / Coral | `#FC413D` | Deep Red `#D40D07`, Pink `#FF63A0` |
| Primary | Amber | `#FFBF01` | Bright Yellow `#FFDB0F` / `#FFF447`, Pink `#FF63A0` / `#FBABE6` |
| Accent | Sky Blue | `#76BBFF` | Corner folds, cool upper blooms |
| Accent | Lilac | `#A9A8FF` | Lower/corner blooms on blue |
| Accent | Pink | `#FF63A0` | Warm corner blooms on red or amber |
| Backing | Pale Blue | `#BBE2FF` | Offset backing card/pill under blue |
| Dark Variant | Forest Green | `#005143` | Paired with Mint `#DAF9D4` glyphs |
| Dark Variant | Navy | `#181F4F` | Dark contrast accents |
| Glyph | Clean White | `#FFFFFF` | Default interior symbol or stroke |
| Monochrome | Deep Black → Charcoal | `#080808` → `#454545` | Explicit monochrome variation only |

Preserve meaningful colors from a supplied source icon even when they fall outside these anchors.

## 3. Pre-Computed Rounded Geometry (`viewBox="0 0 100 100"`)

### Rounded Hexagons (exact tangent circular arcs)

Centered at `(50, 50)`, staying comfortably inside `10..90`:

- **Pointy-top hexagon (`R = 40`, corner `r = 12`):**
  ```xml
  <path d="M 44.00 13.46 A 12 12 0 0 1 56.00 13.46 L 78.64 26.54 A 12 12 0 0 1 84.64 36.93 L 84.64 63.07 A 12 12 0 0 1 78.64 73.46 L 56.00 86.54 A 12 12 0 0 1 44.00 86.54 L 21.36 73.46 A 12 12 0 0 1 15.36 63.07 L 15.36 36.93 A 12 12 0 0 1 21.36 26.54 Z" />
  ```
- **Flat-top hexagon (`R = 40`, corner `r = 12`):**
  ```xml
  <path d="M 86.54 44.00 A 12 12 0 0 1 86.54 56.00 L 73.46 78.64 A 12 12 0 0 1 63.07 84.64 L 36.93 84.64 A 12 12 0 0 1 26.54 78.64 L 13.46 56.00 A 12 12 0 0 1 13.46 44.00 L 26.54 21.36 A 12 12 0 0 1 36.93 15.36 L 63.07 15.36 A 12 12 0 0 1 73.46 21.36 Z" />
  ```
- **Compact pointy-top hexagon (`R = 36`, corner `r = 10`):**
  ```xml
  <path d="M 45.00 16.89 A 10 10 0 0 1 55.00 16.89 L 76.18 29.11 A 10 10 0 0 1 81.18 37.77 L 81.18 62.23 A 10 10 0 0 1 76.18 70.89 L 55.00 83.11 A 10 10 0 0 1 45.00 83.11 L 23.82 70.89 A 10 10 0 0 1 18.82 62.23 L 18.82 37.77 A 10 10 0 0 1 23.82 29.11 Z" />
  ```
- **Compact flat-top hexagon (`R = 36`, corner `r = 10`):**
  ```xml
  <path d="M 83.11 45.00 A 10 10 0 0 1 83.11 55.00 L 70.89 76.18 A 10 10 0 0 1 62.23 81.18 L 37.77 81.18 A 10 10 0 0 1 29.11 76.18 L 16.89 55.00 A 10 10 0 0 1 16.89 45.00 L 29.11 23.82 A 10 10 0 0 1 37.77 18.82 L 62.23 18.82 A 10 10 0 0 1 70.89 23.82 Z" />
  ```

### Standard Rounded Cards & Capsules

- **Tall document card:** `x="20" y="12" width="60" height="76" rx="11"`
- **Square rounded body:** `x="14" y="14" width="72" height="72" rx="18"`
- **Wide card (slides/media):** `x="12" y="21" width="76" height="58" rx="12"`
- **Horizontal capsule/pill:** `x="12" y="24" width="76" height="52" rx="26"`
- **Primary circle:** `cx="50" cy="50" r="38"`

## 4. Clipped Multi-Layer Gradient Recipes

### Recipe A — Base Fill + Clipped Radial Vertex/Corner Blooms (Default Pattern)

Use a `<clipPath>` matching the exact shape silhouette, paint a solid or broad linear base fill, then layer 1 or 2 `<radialGradient>` blooms positioned on specific corners or vertices. Use `gradientUnits="userSpaceOnUse"` for predictable placement regardless of bounding box aspect ratio.

```xml
<defs>
  <clipPath id="body-clip">
    <path d="M 44.00 13.46 ... Z" />
  </clipPath>
  <linearGradient id="body-base" x1="15" y1="15" x2="85" y2="85" gradientUnits="userSpaceOnUse">
    <stop offset="0%" stop-color="#3186FF" />
    <stop offset="100%" stop-color="#256CE8" />
  </linearGradient>
  <radialGradient id="bloom-upper-right" cx="76" cy="24" r="46" gradientUnits="userSpaceOnUse">
    <stop offset="0%" stop-color="#76BBFF" stop-opacity="0.95" />
    <stop offset="55%" stop-color="#76BBFF" stop-opacity="0.35" />
    <stop offset="100%" stop-color="#76BBFF" stop-opacity="0" />
  </radialGradient>
  <radialGradient id="bloom-lower-left" cx="24" cy="78" r="48" gradientUnits="userSpaceOnUse">
    <stop offset="0%" stop-color="#A9A8FF" stop-opacity="0.9" />
    <stop offset="55%" stop-color="#A9A8FF" stop-opacity="0.3" />
    <stop offset="100%" stop-color="#A9A8FF" stop-opacity="0" />
  </radialGradient>
</defs>

<g clip-path="url(#body-clip)">
  <rect x="0" y="0" width="100" height="100" fill="url(#body-base)" />
  <rect x="0" y="0" width="100" height="100" fill="url(#bloom-upper-right)" />
  <rect x="0" y="0" width="100" height="100" fill="url(#bloom-lower-left)" />
</g>
```

Why this works:
- Substantial areas of the primary hue remain saturated and unmistakable.
- Blooms stay strictly inside the silhouette with zero outer halo or `<feGaussianBlur>`.
- Moving a bloom's `(cx, cy, r)` or swapping its `stop-color` takes one edit.

### Recipe B — Edge-Framing Overlay (from `google-docs.svg` & `google chat.svg`)

When a vertical or diagonal bloom risks washing out the left/right edges, add a subtle horizontal framing gradient over the same clipped shape (matching the primary hue at `0%` and `100%`, fading to `stop-opacity="0"` across `18%..82%`):

```xml
<linearGradient id="edge-frame" x1="15" y1="50" x2="85" y2="50" gradientUnits="userSpaceOnUse">
  <stop offset="0%" stop-color="#3186FF" stop-opacity="0.9" />
  <stop offset="20%" stop-color="#3186FF" stop-opacity="0" />
  <stop offset="80%" stop-color="#3186FF" stop-opacity="0" />
  <stop offset="100%" stop-color="#3186FF" stop-opacity="0.9" />
</linearGradient>
```

### Recipe C — Shallow Depth Cues (Pick At Most 1 or 2)

1. **Offset backing layer** (see `google tasks.svg` and `google chat.svg`):
   Place a slightly shifted (`dy = +6..+9` or slight rotation `±8°..12°`) lighter/cooler or darker backing shape *behind* the main face (e.g., `#BBE2FF` under blue, `#01AF59` behind green, or `#FFDC12` / `#FBABE6` behind amber).
2. **Folded corner** (see `google-docs.svg`):
   Clip the top-right corner of the main card on a 45° diagonal, then place a rounded right-triangle flap in a lighter companion hue (`#76BBFF` on `#3186FF`) with a rounded inner corner (`Q` or `A` arc, radius ~4–5).
3. **Segmented overlap** (see `google drive.svg`):
   Use 3 distinct closed `<path>` regions with crisp hard boundaries and one subtle linear gradient per segment.

## 5. Bold Interior Glyphs

- Default fill/stroke: solid white `#FFFFFF` (or `#DAF9D4` on dark forest green `#005143`).
- Stroke weight on `100 x 100` viewBox: **`stroke-width="6"` to `"8"`** (never thin 1–3px wireframe strokes).
- Caps and joins: **`stroke-linecap="round" stroke-linejoin="round"`**.
- Keep generous separation (at least `7–9` units gap) between strokes and outer edges so negative space stays crisp at `24px`.

## 6. Explicit Variations

- **Monochrome:** Replace chromatic base + blooms with `#080808` dominant fill and a broad clipped `#454545` radial/linear bloom (e.g., lower-right corner), keeping glyphs crisp `#FFFFFF`.
- **Tilted frontal view:** Wrap the centered `<g>` in `transform="rotate(20, 50, 50)"` (or requested angle). Adjust scale slightly if corners approach `10..90`. Do **not** add 3D top or side faces.
- **Perspective:** Only when explicitly requested—introduce simplified elliptical/foreshortened faces using clean solid/gradient fills without specular gloss, bevels, or cast shadows.

## 7. Pre-Delivery Verification Checklist

- [ ] Root `<svg>` has `width="1024" height="1024" viewBox="0 0 100 100" fill="none" xmlns="http://www.w3.org/2000/svg"`.
- [ ] Transparent canvas — no background `<rect>` or unrequested app tile.
- [ ] All `<clipPath>`, `<linearGradient>`, and `<radialGradient>` IDs are unique and referenced cleanly.
- [ ] Zero `<filter>`, `<feGaussianBlur>`, or drop-shadow markup.
- [ ] Full silhouette fits inside `10..90` with balanced optical centering.
- [ ] 2 to 5 bold geometric shapes; glyphs are bold (`6..8` stroke width) and remain unmistakable at `24px`, `32px`, and `48px`.
