---
theme: default
title: SKS Pilot — Legacy Data Modernization with EntitySpaces
info: |
  Extracting one business rule from a legacy WinForms/.NET Framework application
  and moving it to .NET 10 with EntitySpaces.
class: text-center
highlighter: shiki
drawings:
  persist: false
transition: fade
mdc: true
---

# SKS Pilot

## Legacy Data Modernization with EntitySpaces

<p class="opacity-70">One business rule, moved from .NET Framework to .NET 10 — with evidence.</p>

<div class="pt-10 flex gap-3 justify-center text-sm">
  <span class="px-3 py-1 rounded bg-gray-500/10">21 tests</span>
  <span class="px-3 py-1 rounded bg-gray-500/10">55/55 custom files intact</span>
  <span class="px-3 py-1 rounded bg-gray-500/10">0 database changes</span>
</div>

<!--
Narración (EN):
This is a legacy POS application translated from VB6 to .NET Framework by a commercial tool.
It compiles and runs. But one write silently stopped working.
-->

---
layout: default
---

# From compiled code to a testable rule

```mermaid
flowchart LR
  subgraph Legacy["Legacy application"]
    A[VB6 source] --> B[Commercial translation]
    B --> C[WinForms / .NET Framework]
    C --> D["Business rule inside the form<br/>(SQL + UI)"]
  end

  subgraph Pilot["This pilot"]
    E["Generate data layer<br/>EntitySpaces"] --> F["Map rules<br/>AI agent + skill"]
    F --> G["Extract to .NET 10<br/>entity + use case"]
    G --> H["Prove it<br/>tests + regeneration"]
  end

  D -.->|"the gap"| E
```

<div class="pt-4 text-sm opacity-70">
G1 rule map · G2 layer contract · G3 extracted class · G4 parity evidence
</div>

<!--
Narración (EN):
The goal is narrow: move one business rule to .NET 10, behind tests, without rewriting
the application and without touching the database. Four steps: generate, map, extract,
prove. At four checkpoints, a person decides.
-->

---
layout: center
class: text-center
---

# What it proves

<div class="grid grid-cols-3 gap-6 pt-6">
  <div>
    <div class="text-5xl font-bold">21</div>
    <div class="opacity-70">tests</div>
  </div>
  <div>
    <div class="text-5xl font-bold">55/55</div>
    <div class="opacity-70">custom files intact</div>
  </div>
  <div>
    <div class="text-5xl font-bold">0</div>
    <div class="opacity-70">database changes</div>
  </div>
</div>

<div class="pt-10 text-sm">
  <div>github.com/paulcordova/sks-legacy-data-modernization</div>
  <div class="opacity-70">github.com/paulcordova/EntitySpaces</div>
</div>

<!--
Narración (EN):
For a legacy team this means controlled, incremental progress: one rule at a time, with
tests and without touching the database. The code, the tests and the regeneration check
are in the repository.
-->