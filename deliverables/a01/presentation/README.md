# A01 Presentation (HTML)

The deck for the A01 defence. It tells one story in 16 main slides: about 12:25 of talk plus a 3:00 live demo, so 15:25 in total. Three people present it: Hưng, Huy and Khôi. After the thank-you slide come backup slides B0–B13 for questions. They are not timed and have no progress bar.

| Stage | Slides | Speaker |
| --- | --- | --- |
| Hook | 1–2: title, Minh and his three friends | Hưng |
| Problem | 3–5: survey, data → decisions, other games | Huy |
| Answer | 6: what the game is | Khôi |
| Demo | 7: live demo on two phones | Khôi |
| How | 8–10: host-authoritative model, architecture, bots | Khôi |
| How | 11: what happens when something breaks | Huy |
| Proof | 12–13: screens and checks, numbers and traceability | Hưng |
| Status | 14–16: done and to do, back to Minh, thank you | Hưng |

The backups hold the chapter detail: B0 is the demo fallback; B1–B13 cover hypotheses, use cases, FR/AC/MoSCoW, NFR, mobile constraints, C4, network sequence, ERD, API, navigation, mockups, traceability, and the bot values of today's build.

`short.html` is a 10-minute version of the same story for a short slot: 13 slides, 7:15 of talk plus a 2:45 demo, no backups and no screens slide (the demo shows the real screens) (open `index.html` and press End for them). It keeps the use case diagram (slide 10, one click zooms into "Get into a match") and draws the architecture as three boxes instead of the C4 and network figures. Same engine, theme and keys; open it like `index.html`.

`rehearsal-guide.md` (in Vietnamese, for the team) has the timing, each speaker's opening and link lines, the demo script and the pre-demo checklist.

`../report/slides.tex` is the older 19-slide Beamer version. It does not follow this story order yet.

| File | What |
| --- | --- |
| `index.html` | Every slide (`<section class="slide">`) and its speaker notes in English and Vietnamese (`<aside class="notes">`). `data-sec` is the stage, `data-time` the planned seconds, `data-backup` marks a backup slide, `data-end` the thank-you slide |
| `css/fonts.css` | The game's VT323 font, embedded so it also loads from disk (licence in `assets/fonts/OFL.txt`) |
| `css/deck.css` | Colours, layout and animations; text on the main slides is 28px or larger |
| `js/deck.js` | Navigation, count-up numbers, presenter view, overview, print mode, starfield |
| `assets/demo-fallback.mp4` | TODO(team): a 60-second recording of the real build (join, fight, result, rematch), under 15 MB. Until it exists, B0 shows a TODO box and three screenshots |

Images come from `../figures/` by relative path, so this folder must stay next to `figures/`.

## Present

- Open `index.html` in Chrome or Edge, from disk or through VS Code Live Server. No network is needed.
- Keys: Right, PageDown or Space next; Left or PageUp back; Home first slide; End the thank-you slide (backups follow it); F fullscreen; O overview (backups are labelled B0–B13); B black screen; S presenter view (notes, next slide, timer against the 15:25 plan); N notes on the slide; T reset the timer.
- `#/7` opens slide 7. `?print` shows every slide in its final state: print to PDF, landscape, no margins, background graphics on.
- A number on a slide is written as `<span class="num" data-value="132">` with a source comment beside it: the deck counts up to `data-value`. Change the value and the text together, and only to a number the chapters give.

## Online

`.github/workflows/presentation-pages.yml` publishes this folder, the figures and the screenshots the deck uses to GitHub Pages on every push to `dev` or `main` that touches them (or by hand from Actions). The deck is at `https://<owner>.github.io/<repo>/a01/presentation/`. Once per repository: Settings > Pages > Source: GitHub Actions, and Settings > Environments > `github-pages` > Deployment branches: add `dev`. Pages on a private repository needs GitHub Pro (free with the GitHub Student Developer Pack).
