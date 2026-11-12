# Hi-fi mockups and clickable prototype (Figures 6.8–6.27, tasks DRW-18 to DRW-20)

The mockups are drawn in HTML by a small UI kit that copies the game's own UI code, so a mockup and the build show the same pixels. This is what chapter 6, sections 6.4, 6.6 and 6.7 describe.

| File | What |
| --- | --- |
| `astro-ui.js` | The UI kit: colour tokens, frames, buttons, windows, fields, sliders, the pixel font renderer and placement with Unity anchors (`place`, `offsets`), copied from `PixelUI.cs` and `PixelFont.cs` |
| `data.js` | Generated from the game code by `make_data.py`: pixel font glyphs, item icons, map previews. Do not edit |
| `screens.js` | Every screen and state of chapter 6, Table 6.29 (SCR-01 to SCR-19) |
| `board.html` | `board.html?s=02` shows every state of one screen (the report figure); without `?s` it lists the boards |
| `design-system.html` | Figure 6.8 |
| `prototype.html` | The clickable prototype: flows P-1 to P-6 of Table 6.30, one frame at a time scaled to the window (works on a phone) |
| `export.mjs` | Writes Figures 6.8–6.27 to `../figures/` |
| `assets/` | `ships.png` (from `Art/Ships`), `VT323-Regular.ttf` (the game's body font) |

## Open and export

- Open `prototype.html` or `board.html` in Chrome, Edge or Safari. No server or network is needed.
- Export the report images (Node 18+, Chrome, and `npm install` once in `../report/tools/diagrams/`):
  ```
  node export.mjs          # every board
  node export.mjs 10 ds    # SCR-10 and the design system only
  ```
- After a change in `PixelFont.cs`, `ItemIcons.cs` or `MapCatalog.cs`: `python make_data.py <path to Assets/_Project/Scripts>`.

## Change a screen

Each screen in `screens.js` mirrors the C# that builds it: `place(element, anchor, position, size, pivot)` takes the same numbers as `PixelUI.Place`, so a layout change in the game is copied over number for number. A new state is one more entry in that screen's `frames`; if the prototype should reach it, add a link in `LINKS` in `prototype.html` (frame name → button key or label → target frame).

## Publish the prototype (link for the lecturer)

Either drag this `mockups/` folder onto https://app.netlify.com/drop, or publish it with GitHub Pages. Open the link in a private window to check it works signed out, then put it in chapter 6, section 6.7.

## Optional: Figma

A single frame opens alone with `board.html?s=01&figma&frame=1`, which the html.to.design Chrome extension can capture into Figma (its free plan allows only a few imports).
