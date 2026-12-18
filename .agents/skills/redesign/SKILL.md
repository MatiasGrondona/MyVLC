---
name: redesign
description: Redesign an existing app, screen, or UI flow grounded in the current codebase. Collects missing design style/language and target device type(s), inspects the existing UI (using android-cli and Compose Previews on Android and Compose Multiplatform), creates a self-contained HTML review candidate, iterates on user feedback, and implements only after explicit approval. Trigger on "redesign", "overhaul UI", "restyle screen", "reimagine layout", or requests to visually rework an existing interface.
---

# Redesign

Redesign an existing interface through an explicit brief → codebase anchor → HTML review → feedback → implementation loop. Never edit production UI code before the user approves the HTML candidate.

## Design criteria (always apply)

Every redesign candidate and implementation must uphold these six criteria:

- **Accessibility** — strong contrast, comfortable touch/pointer targets, clear reading/focus order, and meaningful labels.
- **UX** — low-friction flows, obvious primary actions, and clear state feedback (populated, empty, loading, error).
- **A bit of Boldness** — intentional visual character and distinction instead of generic defaults, without hurting usability.
- **Speed** — fast to scan and fast to act on: concise paths, minimal clutter, and lightweight transitions.
- **Consistency** — unified spacing, typography, color roles, component patterns, and behavior across screens and form factors.
- **Clear Hierarchy** — unmistakable focal points, grouping, and visual priority so what matters most reads first.

## 1. Collect missing design inputs

Before inspecting deeply or generating a candidate, check whether the user already specified:

1. **Design style / language** (e.g., Material 3 Expressive, minimal/editorial, Apple HIG, Fluent, custom direction).
2. **Device type(s)**: `phone`, `tablet`, `foldable`, `desktop` (one or multiple).

If either is missing, ask concisely for the missing input(s) first and wait for the reply. Only ask extra scoping questions (target screens, light/dark mode, elements to preserve) when a missing choice would materially change the layout.

## 2. Anchor in the actual app state

Ground the redesign in what the app currently does — real screens, navigation, components, copy, states (populated, empty, loading, error), and user actions. Do not invent disconnected features or use placeholder Lorem Ipsum.

Read the relevant UI source, theme tokens, state models, and navigation structure.

### Android and Compose Multiplatform

Anchor the redesign in the live Compose structure before proposing changes:

- Use `android-cli` (check installed CLI help for exact syntax) and **Compose Preview** rendering to render existing `@Preview`s and extract the current components, view hierarchy, and visual design of the affected screens.
- Inspect the rendered preview PNGs and extracted component/view structure alongside the `@Composable` sources (`commonMain`, `androidMain`, and feature/design-system modules) to map real component boundaries, layout patterns, and state inputs.
- If a screen has no `@Preview`, headless preview rendering fails, or a Compose Multiplatform target cannot be rendered via `android-cli`, inspect the `@Composable` tree directly, ask for screenshots or an IDE preview when helpful, and state what was not rendered.

## 3. Build the HTML review candidate

Create a self-contained HTML candidate under `.res/agent-gen/redesign-<scope>/` (e.g., `candidate.html`) that opens directly without a build step or local server.

Make the candidate easy to review accurately:

- **Device framing**: Match the requested device type(s) (`phone`, `tablet`, `foldable` folded + unfolded, `desktop`). Include a simple top control bar to switch between device form factors, key screens, states, or light/dark themes when multiple apply.
- **Design language fidelity**: Express the requested style's color tokens, typography scale, spacing, shapes, elevation, and component anatomy cleanly in CSS.
- **Anchored content**: Use the app's real screens, labels, actions, and representative domain data from Step 2.
- **Proposal labeling**: Clearly mark the artifact as a **redesign candidate** (not a live capture) and briefly summarize the structural/visual changes relative to the current UI.

### Present the candidate

- When inline HTML tools (`html_preview`, `html_render`) are available, follow `docs/runbook/t3-results.md`: verify with `html_preview` (inspect layout and console output), fix any display errors, then render inline via `html_render` and link the saved file.
- Otherwise, link the saved HTML file directly for browser review.

## 4. Wait for feedback and iterate

**Approval gate:** Stop after presenting the HTML candidate and wait for the user's feedback. Do not modify app source files yet.

When the user requests changes:
- Update the HTML candidate accordingly, re-verify and re-present it, and summarize what changed in the revision.
- Repeat until the user explicitly accepts the design.

## 5. Implement after acceptance

Proceed to implementation only after the user approves the candidate:

- Translate the accepted layout, hierarchy, and visual system into the project's native UI framework and conventions — do not translate HTML/CSS literally.
- Follow project UI and architecture skills (`AGENTS.md`, `material3-expressive`, and any installed local platform/adaptive skills, keeping shared UI in `commonMain` where appropriate and preserving state/ViewModel boundaries).
- Verify the implemented UI: build affected targets and inspect updated Compose Previews via `android-cli` (plus device checks when applicable) against the accepted candidate, reporting verified results and any gaps.
