# Graphics and Sound Direction

> Team decision (2026-10-27): **pixel art, indie style.** All assets, UI, fonts and sound must follow this direction.

## Visuals

- **2D pixel art**, top-down view, orthographic camera.
- **Suggested sizes:** ship 32×32, bullet 8×8, tile 32×32, power-up icon 16×16. The same Pixels Per Unit for all assets.
- **Fixed palette** of 16–32 colors (suggested to pick from Lospec); record the color codes in the design token table.
- **Player colors:** 6 colors distinguishable by colorblind players, with enough contrast on a dark space background.
- **Animation:** frame-by-frame using sprite sheets.
- **Game feel effects:** a flash on hit, a light screen shake on explosions, pixel particles when a ship breaks apart.

## Unity Setup

- Texture: Filter Mode = **Point**, Compression = **None**, mipmaps off.
- Use the **Pixel Perfect Camera** (URP 2D) so sprites don't blur or jitter on different phone resolutions.
- Group sprites into a **Sprite Atlas** to reduce draw calls.
- Sorting Layer: Background → World → Ship → Projectile → FX → UI.

## UI

- Pixel font with an open license (credit it).
- Still follow the course accessibility rules: touch buttons ≥ 48 dp, text contrast ≥ 4.5:1, spacing on an 8-unit grid.
- Every screen has loading, empty and error states, in the same pixel style.

## Sound

- **Chiptune / 8-bit** SFX: shooting, hits, explosions, picking up power-ups, dashing, button presses.
- Chiptune background music for the menu and during matches.

## Copyright

- Downloaded assets must list their source and license in `docs/en/credits.md` (create it when the first asset arrives).
- AI-generated assets must be declared in `docs/en/ai-usage-log.md`.

## Already Done

The Astro Station map on the `feature/ios-port` branch already uses pixel art decoration.
