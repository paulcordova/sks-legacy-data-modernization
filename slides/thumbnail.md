---
marp: true
theme: default
paginate: false
style: |
  section {
    background: #0b0f14;
    color: #f4f6f8;
    font-family: 'Segoe UI', Arial, sans-serif;
    padding: 64px 76px;
    display: flex;
    flex-direction: column;
    justify-content: center;
  }
  .wrap { display: flex; align-items: center; justify-content: space-between; gap: 48px; width: 100%; }
  .left { flex: 1; }
  .right { flex: 1.15; }
  .kicker { font-size: 24px; letter-spacing: 4px; color: #6ea8fe; font-weight: 600; margin-bottom: 18px; }
  .title { font-size: 84px; line-height: 1.0; font-weight: 800; margin: 0; color: #ffffff; }
  .arrow { color: #6ea8fe; font-weight: 400; }
  .sub { font-size: 38px; color: #cbd5e1; margin-top: 18px; }
  .entity { color: #6ea8fe; font-weight: 700; }
  .code { background: #11161d; border: 1px solid #263041; border-radius: 18px; padding: 26px 28px; font-family: 'Cascadia Mono', Consolas, monospace; font-size: 20px; line-height: 1.6; color: #e6edf3; }
  .code .muted { color: #9aa7b6; }
  .code .bad { color: #ff6b6b; font-weight: 800; }
  .badge { margin-top: 24px; display: inline-block; padding: 12px 24px; border-radius: 999px; background: #16a34a; color: #ffffff; font-size: 26px; font-weight: 700; }
---

<div class="wrap">
  <div class="left">
    <div class="kicker">LEGACY MODERNIZATION</div>
    <h1 class="title">WinForms<br/><span class="arrow">→</span> .NET 10</h1>
    <div class="sub">with <span class="entity">EntitySpaces</span></div>
  </div>
  <div class="right">
    <div class="code">
      <div class="muted">Update Products</div>
      <div class="muted">&nbsp;&nbsp;Set UnitsInStock = UnitsInStock + delta</div>
      <div class="bad">Where ProductId = '&amp; currentIdProduct &amp;'</div>
    </div>
    <div class="badge">21 tests · 55/55 custom intact</div>
  </div>
</div>
