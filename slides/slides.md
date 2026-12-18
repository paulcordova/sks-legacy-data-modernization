---
marp: true
theme: gaia
class: invert
paginate: true
header: 'SKS Pilot — Legacy Data Modernization with EntitySpaces'
footer: 'Netstep.cl — 2026'
style: |
  section { font-size: 26px; }
  .stats { display: flex; gap: 2.5rem; justify-content: center; margin-top: 1.8rem; }
  .stat { text-align: center; }
  .stat b { display: block; font-size: 46px; }
  .links { text-align: center; margin-top: 2rem; font-size: 20px; }
---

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

![height:440px](images/pipeline.png)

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

---

# Let's talk

![bg right height:4in width:4in](images/Paul-Cordova.png)

### How I can help

- Extract one rule, prove it, then scale.
- Modernize business logic without a rewrite.
- Leave a tested layer your team can own.

📧 [paul.cordova@netstep.cl] |
📞 [WhatsApp: +56 9 6345 8757]

<!--
Narración (EN):
If you have a legacy application where the rules live inside the forms, this is the
starting point. Extract one rule, prove it with tests, and then decide how far to go.
-->