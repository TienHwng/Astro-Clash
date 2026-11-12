# A01 Presentation (HTML)

The deck for the A01 defence: 19 slides, about 13 minutes, three speakers (Hưng, Huy, Khôi). `../report/slides.tex` is the same deck in Beamer, kept as a backup.

| File | What |
| --- | --- |
| `index.html` | Every slide (`<section class="slide">`) and its speaker notes in English and Vietnamese (`<aside class="notes">`) |
| `css/fonts.css` | The game's VT323 font, embedded so it also loads from disk (licence in `assets/fonts/OFL.txt`) |
| `css/deck.css` | Colours, layout and animations |
| `js/deck.js` | Navigation, count-up numbers, presenter view, overview, print mode, starfield |

Images come from `../figures/` by relative path, so this folder must stay next to `figures/`.

## Present

- Open `index.html` in Chrome or Edge, from disk or through VS Code Live Server. No network is needed.
- Keys: Right, PageDown or Space next; Left or PageUp back; Home, End; F fullscreen; O overview; B black screen; S presenter view (notes, next slide, timer); N notes on the slide; T reset the timer.
- `#/7` opens slide 7. `?print` shows every slide in its final state: print to PDF, landscape, no margins, background graphics on.
- A number on a slide is written as `<span class="num" data-value="132">`: the deck counts up to `data-value`. Change the value there and in `../report/slides.tex`, and only to a number the chapters give.

## Online

`.github/workflows/presentation-pages.yml` publishes this folder and the images to GitHub Pages on every push to `dev` or `main` that touches them (or by hand from Actions). The deck is at `https://<owner>.github.io/<repo>/a01/presentation/`. Once per repository: Settings > Pages > Source: GitHub Actions, and Settings > Environments > `github-pages` > Deployment branches: add `dev`. Pages on a private repository needs GitHub Pro (free with the GitHub Student Developer Pack).
