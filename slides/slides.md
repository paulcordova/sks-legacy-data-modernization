---
marp: true
theme: gaia
paginate: false
header: 'SKS Pilot — Legacy Data Modernization with EntitySpaces'
footer: 'github.com/paulcordova/sks-legacy-data-modernization'
style: |
  section { font-size: 26px; }
  h1, h2 { color: #2c5282; }
  .stats { display: flex; gap: 2.5rem; justify-content: center; margin-top: 1.8rem; }
  .stat { text-align: center; }
  .stat b { display: block; font-size: 46px; color: #2c5282; }
  .links { text-align: center; margin-top: 2rem; font-size: 20px; }
---

<!-- _header: '' -->
<!-- _footer: '' -->

# SKS Pilot

## Legacy Data Modernization with EntitySpaces

One business rule, moved from .NET Framework to .NET 10 — with evidence.

<div class="stats">
  <div class="stat"><b>21</b>tests</div>
  <div class="stat"><b>55/55</b>custom files intact</div>
  <div class="stat"><b>0</b>database changes</div>
</div>

<!--
Narración (EN):
This is a legacy POS application translated from VB6 to .NET Framework by a commercial tool.
It compiles and runs. But one write silently stopped working.
-->

---

# From compiled code to a testable rule

![w:1100](images/pipeline.svg)

G1 rule map · G2 layer contract · G3 extracted class · G4 parity evidence

<!--
Narración (EN):
The goal is narrow: move one business rule to .NET 10, behind tests, without rewriting
the application and without touching the database. Four steps: generate, map, extract,
prove. At four checkpoints, a person decides.
-->

---

# What it proves

<div class="stats">
  <div class="stat"><b>21</b>tests</div>
  <div class="stat"><b>55/55</b>custom files intact</div>
  <div class="stat"><b>0</b>database changes</div>
</div>

<div class="links">
github.com/paulcordova/sks-legacy-data-modernization<br/>
github.com/paulcordova/EntitySpaces
</div>

<!--
Narración (EN):
For a legacy team this means controlled, incremental progress: one rule at a time, with
tests and without touching the database. The code, the tests and the regeneration check
are in the repository.
-->