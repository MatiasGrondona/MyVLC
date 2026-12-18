# T3 inline results

1. Discover `html_preview` and `html_render`; follow their current schemas for layout, theme, and sizing.
2. Save self-contained HTML under `.res/agent-gen/<task>/`. Preview its content with `html_preview`, inspect the image and console output, and fix display errors.
3. Pass the checked HTML to `html_render`. Link the saved file in the final reply. A saved file or preview alone does not display the result inline.

Use these HTML tools without starting a server. Keep the separate `preview_*` browser tools for user-requested browser work. For an image requested for external use, deliver an image file.

If rendering fails or tools are unavailable, state that gap, link the artifact, and summarize in text. A rendered report presents evidence; it does not establish that the reported checks ran.
