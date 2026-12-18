Reference for rendering `Documentation/architecture.html`.

## Packaging

- Emit a single **self-contained** `.html` file with inline `<style>` and `<script>` blocks so it opens offline via `file://`.
- Render all charts, trees, and diagrams using inline SVG or HTML5 Canvas.
- Store all scanned data in one `const REPO_DATA = { ... };` object and drive every view from it.

## Core data schema

```json
{
  "meta": {
    "name": "",
    "generatedAt": "",
    "commitHash": "",
    "paradigm": "oop|non-oop",
    "branches": ["api", "async"],
    "languages": [],
    "frameworks": [],
    "entryPoints": []
  },
  "tree": { "name": "", "path": "", "type": "dir|file", "layer": "", "children": [] },
  "modules": [
    { "id": "", "path": "", "layer": "", "summary": "", "imports": [], "externalDeps": [], "symbols": [], "testFiles": [] }
  ],
  "symbols": [
    { "id": "", "name": "", "kind": "function|class|component|route|type", "moduleId": "", "signature": "", "summary": "" }
  ],
  "dependencies": [
    { "name": "", "version": "", "category": "framework|library|tooling", "usedBy": [] }
  ],
  "dataFlows": [
    {
      "name": "",
      "nodes": [{ "id": "", "label": "", "kind": "actor|process|store", "moduleId": "" }],
      "edges": [{ "from": "", "to": "", "label": "" }]
    }
  ],
  "classDiagram": {
    "nodes": [{ "id": "", "name": "", "kind": "class|interface|abstract", "moduleId": "", "properties": [], "methods": [] }],
    "edges": [{ "from": "", "to": "", "relation": "extends|implements|composition|association", "label": "" }]
  },
  "erDiagram": {
    "entities": [{ "id": "", "name": "", "moduleId": "", "attributes": [{ "name": "", "type": "", "key": "PK|FK|none" }] }],
    "edges": [{ "from": "", "to": "", "cardinality": "1:1|1:N|N:M", "label": "" }]
  },
  "configVars": [
    { "name": "", "source": "env|config|flag", "defaultValue": "", "required": true, "usedBy": [] }
  ],
  "diagnostics": {
    "cycles": [["modA", "modB"]],
    "orphans": ["modC"],
    "highCoupling": [{ "moduleId": "", "fanIn": 0, "fanOut": 0 }],
    "untestedCritical": ["modD"]
  }
}
```

Populate `classDiagram` when `meta.paradigm === "oop"` and `erDiagram` when `meta.paradigm === "non-oop"`. Include `api` and `async` top-level keys only when listed in `meta.branches`.

## Required views

Provide a top navigation bar switching between all core views (plus any active branch tabs from `API-SPEC.md` and `ASYNC-SPEC.md`), a global search input filtering the active view, and a slide-over detail drawer shared across all views.

1. **Overview**
   - Metric cards: file count, module count, symbol count, dependency count, cycle count, and test coverage ratio (tested vs. total modules).
   - Stack badges: detected paradigm, frameworks, runtimes, build tools, and scanned commit hash.
   - Inline SVG charts: files per language and modules per architectural layer.
2. **App Structure (Tree)**
   - Collapsible directory tree with expand-all/collapse-all controls, layer color tags, and test-status indicators.
3. **Architecture & Dependency Graph**
   - Interactive pan-and-zoom SVG/Canvas graph of internal modules grouped by layer, with directed import edges.
   - Layer filter toggles, isolate-node highlight mode, and diagnostic overlay toggles to highlight circular dependency chains, orphan modules, and high-coupling hubs directly on the graph.
4. **Data Flow Diagram (DFD)**
   - Flow selector for recorded `dataFlows`.
   - Interactive pan-and-zoom diagram distinguishing `actor` (rectangle), `process` (rounded box/circle), and `store` (open cylinder/parallel bars) with labeled directed arrows.
5. **Domain Model** (tab labeled **Class Diagram** for `oop` or **ER Diagram** for `non-oop`)
   - `oop`: UML multi-compartment boxes (name/stereotype, properties, methods) with distinct edge styles for `extends`, `implements`, `composition`, and `association`.
   - `non-oop`: Entity boxes with `PK`/`FK` badges and cardinality-labeled edges (`1:1`, `1:N`, `N:M`).
6. **Health & Tests**
   - Diagnostic panels for circular dependency chains, orphan modules, top fan-in/fan-out modules, and untested critical modules.
   - Searchable test-to-module matrix linking source modules to their test files.
7. **Config & Env Vars**
   - Filterable table of environment variables, config keys, and feature flags showing source type, default/required status, and clickable links to consuming modules.
8. **Dependencies & Frameworks**
   - Sortable, filterable table of external packages grouped by `framework`, `library`, and `tooling`, showing version, consumer count, and clickable links to consuming modules.
9. **Symbol Explorer**
   - Searchable index filterable by `kind` (`function`, `class`, `component`, `route`, `type`), displaying signature, summary, and source path.

## Interaction rules

- Clicking any module path, graph node, DFD process, class/entity box, diagnostic entry, config consumer, or test link opens the same detail drawer showing that module's summary, imports, imported-by list, external dependencies, symbols, config vars, and test files.
- Escape key closes the detail drawer; search updates results live without page reloads.
