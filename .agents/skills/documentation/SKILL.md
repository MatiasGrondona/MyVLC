---
name: documentation
description: Scan the repository and generate a self-contained interactive HTML documentation explorer.
disable-model-invocation: true
---

Produce a **ground-truth**, **self-contained** interactive HTML explorer of the repository. Derive every item directly from files read on disk.

## 1. Survey the stack and scope

Inspect manifests, lockfiles, build configs, entry points, `.env` templates, and the directory layout (skipping `Documentation/`, generated artifacts, vendor directories, and VCS internals).

- Classify the primary codebase paradigm: `oop` (organized around classes, interfaces, and inheritance) or `non-oop`.
- Detect active optional branches:
  - **API surface** (HTTP routes, GraphQL schemas, or CLI commands) → read [`API-SPEC.md`](API-SPEC.md).
  - **External/async surface** (third-party API clients, webhooks, queues, cron jobs, or pub/sub channels) → read [`ASYNC-SPEC.md`](ASYNC-SPEC.md).
- Check for an existing `Documentation/architecture.html` containing `meta.commitHash`. When present and the user has requested an update (or left scope unspecified), run `git diff --name-status <commitHash>..HEAD -- ':!Documentation'` to run an **incremental** scan over added, modified, and deleted files; otherwise run a **full** scan.

**Done when:** Every manifest, entry point, top-level directory, paradigm, active branch, current `HEAD` commit hash, and the exact in-scope file list (full or incremental) are recorded.

## 2. Inventory codebase, flows, and diagnostics

Extract from the in-scope source files (updating existing `REPO_DATA` entries on incremental runs and removing deleted ones):

- **Modules:** file path, architectural layer, and one-line responsibility.
- **Symbols:** exported functions, classes, types, components, and routes with signatures and one-line summaries.
- **Internal edges:** module-to-module imports.
- **External dependencies:** package name, version, category (`framework`, `library`, `tooling`), and consuming modules.
- **Data flows:** external actors/inputs, processing stages, data stores, and directed data movements.
- **Domain model:**
  - `oop`: classes and interfaces with visibility-annotated properties, methods, and relationships (`extends`, `implements`, `composition`, `association`).
  - `non-oop`: data entities (schemas, migrations, ORM models, or core domain types) with attributes, `PK`/`FK` keys, and cardinalities (`1:1`, `1:N`, `N:M`).
- **Configuration & env vars:** every environment variable, config key, and feature flag found in code or `.env` templates, with default values (when present) and reading modules.
- **Test-to-module mapping:** map test files to target source modules and flag untested modules in core/critical layers.
- **Active branches:** extract all fields defined in `API-SPEC.md` and/or `ASYNC-SPEC.md` when those branches fired in Step 1.

Compute **health & coupling diagnostics** across the full module graph:
- Circular dependency cycles (Tarjan's or DFS cycle detection).
- Orphan/unused modules (zero incoming edges, excluding entry points and tests).
- High-coupling modules (top fan-in and fan-out counts).

For repositories over 150 source files, run a local script (AST or regex parser) to extract exports, imports, env vars, and schemas systematically instead of reading every leaf file manually.

**Done when:** Every in-scope source file is mapped to a module, every exported symbol and env var is traceable to its source path, every manifest dependency and test file is linked, diagnostics are computed across the full graph, and all active branch inventories are complete.

## 3. Generate the interactive HTML

Read [`HTML-SPEC.md`](HTML-SPEC.md) once Step 2 is complete.

Create the `Documentation/` directory at the repository root if it does not exist. Write all generated documentation files into `Documentation/`, embedding the complete `REPO_DATA` JSON payload (including `meta.commitHash` and `meta.branches`) inside `Documentation/architecture.html` and wiring it to every core and active-branch view.

**Done when:** Every inventoried record appears in the embedded dataset inside `Documentation/architecture.html` and renders across all core and active-branch views.

## 4. Verify and commit the artifact

Validate HTML structure and inline JavaScript syntax (e.g., extracting the script block and running `node --check`, or opening in a headless browser if available). Verify every edge, data flow, domain relationship, test link, and branch reference resolves to an existing ID in `REPO_DATA`.

Once validation passes, stage and commit only `Documentation/` (`git add Documentation/ && git commit -m "docs: update repository documentation"`).

**Done when:** Validation passes with zero syntax or broken-reference errors, every view renders live scan data, and `Documentation/` is committed cleanly in git.
