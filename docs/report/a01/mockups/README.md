# Hi-fi mockups (Figures 6.8–6.27)

The mockups are drawn in HTML with the game's own UI kit, so they match the build pixel for pixel: `astro-ui.js` copies `PixelUI.cs` (frames, buttons, windows, fields, placement with Unity anchors) and draws text with the game's 5 × 7 pixel font, whose glyphs `glyphs.js` takes from `PixelFont.cs`. Body text is VT323, the font the game loads. Every colour and size is a token of chapter 6, section 6.4. A frame is 1920 × 1080, the game's reference canvas.

| File | Figure |
| --- | --- |
| `design-system.html` | 6.8 Design system sheet |
| `scr-01-title.html` | 6.9 SCR-01 Title screen |

## Export the report images

Needs Node 18+ and Chrome, plus `npm install` once in `../tools/diagrams/` (it brings puppeteer).

```
node export.mjs                 # every board
node export.mjs scr-01-title.html
```

Each board is written to `../figures/<figure name>.png`. If `PixelFont.cs` changes, regenerate the glyphs: `python make_glyphs.py <path to PixelFont.cs> glyphs.js` (the script is kept in this folder).

## Bring the mockups into Figma (for the prototype, task DRW-20)

1. Install the **html.to.design** plugin in Figma (Community → Plugins → "html.to.design" by divRIOTS) and its **Chrome extension** of the same name.
2. In Chrome, open `chrome://extensions`, find html.to.design, **Details → Allow access to file URLs** (the boards are local files).
3. Open one frame of a board in Chrome: the board file with `?figma&frame=1` at the end of the address (`frame=2` for the second state, and so on), for example `.../mockups/scr-01-title.html?figma&frame=1`. The page then shows only that 1920 × 1080 frame. Click the html.to.design extension icon, set the viewport to **1920** and choose **Capture Full Page**; it downloads a `.h2d` file. (Capturing a whole board puts all its frames into one layer that cannot be split.)
4. In Figma, open the plugin (Plugins → html.to.design), choose **Import a file**, drop the `.h2d` file. The board arrives as frames: windows, buttons and text are layers; the pixel titles are images (in the game they are images too).
5. Rename the imported frame to its state (`SCR-01 / Default` …; the browser tab shows the name), and put the frames of one screen in a **Section** named after the screen.
6. Optional but useful for the A02 comparison: open **Local variables** and add the colour tokens of section 6.4 (`color/background` #0B1020 …); select a layer and swap its fill to the variable.
7. Prototype: switch to the **Prototype** tab, drag from a button to the frame it opens, following flows P-1 to P-6 of chapter 6, Table 6.30 (for example `SCR-01 / Default` PLAY → `SCR-02 / List`). Interaction "On tap → Navigate to", animation **Dissolve, 300 ms**. Set the first frame of each flow as a flow starting point.
8. **Share → Anyone with the link → can view**, open the link in a private window to check the lecturer can see it, and put the link in chapter 6, section 6.7.
