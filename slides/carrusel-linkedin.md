---
marp: true
theme: default
paginate: false
size: 1080x1350
style: |
  section {
    background: #0b0f14;
    color: #f4f6f8;
    font-family: 'Segoe UI', Arial, sans-serif;
    padding: 72px 76px;
    display: flex;
    flex-direction: column;
    justify-content: center;
  }
  .kicker { color: #6ea8fe; letter-spacing: 4px; font-weight: 700; font-size: 30px; margin-bottom: 24px; }
  h1 { color: #ffffff; font-size: 78px; line-height: 1.05; margin: 0 0 24px; font-weight: 800; }
  h2 { color: #ffffff; font-size: 58px; line-height: 1.08; margin: 0 0 28px; font-weight: 800; }
  .sub { color: #cbd5e1; font-size: 40px; line-height: 1.25; }
  .blue { color: #6ea8fe; }
  .red { color: #ff6b6b; }
  .green { color: #34d399; }
  .code { background: #11161d; border: 1px solid #263041; border-radius: 16px; padding: 28px 30px; font-family: 'Cascadia Mono', Consolas, monospace; font-size: 30px; line-height: 1.5; color: #e6edf3; }
  .code .muted { color: #9aa7b6; }
  .code .bad { color: #ff6b6b; font-weight: 800; }
  .step { font-size: 42px; margin: 12px 0; font-weight: 600; }
  .step b { color: #6ea8fe; }
  .card { background: #11161d; border: 1px solid #263041; border-radius: 16px; padding: 26px 30px; margin: 14px 0; }
  .card h3 { margin: 0 0 10px; font-size: 30px; }
  .card .lbl { color: #6ea8fe; font-weight: 700; letter-spacing: 2px; font-size: 24px; }
  .stat { display: flex; gap: 24px; margin-top: 30px; }
  .stat div { background: #11161d; border: 1px solid #263041; border-radius: 16px; padding: 30px 20px; flex: 1; text-align: center; }
  .stat .n { font-size: 66px; font-weight: 800; color: #ffffff; line-height: 1; }
  .stat .l { color: #9aa7b6; font-size: 27px; margin-top: 10px; }
  .cta { font-size: 46px; color: #ffffff; font-weight: 700; margin-top: 24px; }
---

# La app decía «éxito»…
<div class="sub">…y el stock seguía en <b class="red">94</b>, no en <b class="green">100</b>.</div>

<div class="sub" style="margin-top:28px;">VB6 → .NET con una herramienta de migración automática. Compila, corre… y miente.</div>

---

## El defecto era una línea

<div class="code">
<div class="muted">Update Products</div>
<div class="muted">&nbsp;&nbsp;Set UnitsInStock = UnitsInStock + delta</div>
<div class="bad">Where ProductId = '&amp; currentIdProduct &amp;'</div>
</div>

<div class="sub" style="margin-top:28px;">Cadena interpolada sin llaves: la variable nunca se evalúa. Ninguna fila coincide.</div>

---

## La deuda no era el código

<div class="card">
<div class="lbl">DESPUÉS DE MIGRAR</div>
<div class="sub" style="font-size:36px;">Las reglas de negocio quedaron dentro de los formularios, pegadas al SQL.</div>
</div>

<div class="card" style="border-color:#6ea8fe;">
<div class="lbl">RESULTADO</div>
<div class="sub" style="font-size:36px;">Nadie podía probarlas. Este proceso lo detecta en la primera corrida y deja la regla organizada y fácil de probar.</div>
</div>

---

## El método en 4 pasos

<div class="step"><b>1 · Generar</b> la capa de datos desde el esquema</div>
<div class="step"><b>2 · Mapear</b> las reglas (agente + skill)</div>
<div class="step"><b>3 · Extraer</b> la regla a .NET 10</div>
<div class="step"><b>4 · Probar</b> que el comportamiento se conserva</div>

---

## Antes y después

<div class="card">
<div class="lbl">ANTES · EN EL FORMULARIO</div>
<div class="code" style="margin-top:12px; font-size:26px;">ExecuteSql($"Update Products …<br/>&nbsp;&nbsp;Where ProductId = '&amp; currentIdProduct &amp;'")</div>
</div>

<div class="card">
<div class="lbl">DESPUÉS · EN LA ENTIDAD</div>
<div class="code" style="margin-top:12px; font-size:26px;">IsValidAdjustment(price, qty)<br/>DeltaPrice(price) · ApplyAdjustment(...)</div>
</div>

---

## Evidencia

<div class="stat">
  <div><div class="n">21</div><div class="l">tests</div></div>
  <div><div class="n">55/55</div><div class="l">custom intactos</div></div>
  <div><div class="n">0</div><div class="l">cambios en la base</div></div>
</div>

---

# Agenda 20 minutos

<div class="sub">Y te digo honestamente si este método aplica a tu sistema legacy.</div>

<div class="cta blue">netstep.cl/modernizacion-legacy</div>

<div class="sub" style="margin-top:30px; font-size:30px; color:#9aa7b6;">Los enlaces al video y al repositorio están en el primer comentario.</div>
