# Slides — video walkthrough

Four slides for the 8-minute video, written in **Marp** and rendered with the VS Code extensions you
already use. One Mermaid diagram, exported to SVG with **ExportMermaid2File**.

No extra tooling is required beyond:

- Marp for VS Code (deck preview and PDF/PNG export)
- ExportMermaid2File (diagram export)
- Markdown Preview Mermaid Support (to see the diagram while editing it)

The deck uses `class: invert` (dark theme), the same look as the RakinWine guide, and closes with a
"Let's talk" slide: photo on the left, contact details on the right.

## 1. Export the diagram

1. Open `diagrams/pipeline.md` in VS Code.
2. Run **ExportMermaid2File** (Command Palette → `Export Mermaid`).
3. Save the output as `slides/images/pipeline.svg`.

## 2. Preview and export the deck

1. Open `slides.md` in VS Code.
2. **Marp: Toggle Preview** to check the layout.
3. **Marp: Export Slide Deck** → PDF or PNG sequence.

For recording, export to **PDF** and show it full screen, or use the Marp preview in a 16:9 window.

## 3. Recording

- Full screen, 16:9, zoom 100 %.
- OBS at 1080p, 30 fps.
- Narration for each slide is in the HTML comments of `slides.md`.

## Slides

| # | Content |
|---|---|
| 1 | Title, subtitle and the three numbers (21 tests, 55/55 custom intact, 0 database changes) |
| 2 | The pipeline diagram (legacy → generate → map → extract → prove) and the four gates |
| 3 | What it proves: the three numbers, repository and EntitySpaces links |
| 4 | Closing: "Let's talk" with photo, what I can help with, and contact details |

## Why this format

Marp is already part of your workflow and exports directly to PDF. Mermaid is not rendered by Marp, so
the diagram is exported once with ExportMermaid2File and referenced as an image — the same pattern used
in the Agrícolas deck.