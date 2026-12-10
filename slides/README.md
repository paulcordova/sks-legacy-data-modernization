# Slides — video walkthrough

Three slides for the 8-minute video, built with [Slidev](https://sli.dev). Mermaid renders natively,
so the diagram is part of the deck and not a pre-rendered image.

## Run

```powershell
cd slides
npm install
npm run dev        # opens http://localhost:3030
```

## Record

1. `npm run dev` and open the deck in a 16:9 browser window.
2. Full screen, zoom 100 %.
3. Record with OBS (1080p, 30 fps) while you move through the three slides.
4. The narration for each slide is in the speaker notes (`<!-- ... -->` in `slides.md`).

## Optional export

PDF/PNG export needs a Chromium runtime:

```powershell
npx playwright install chromium
npm run export
```

## Why Slidev and not Marp

Marp does not render Mermaid: diagrams must be exported to SVG first and referenced as images. Slidev
supports fenced `mermaid` blocks directly, which keeps the source of the diagram in the same file.