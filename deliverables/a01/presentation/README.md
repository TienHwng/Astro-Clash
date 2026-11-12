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

`short.html` is a 16-minute version centred on the game: 16 slides, 13:00 of talk plus a 3:00 demo, no backups (open `index.html` and press End for them). It follows one persona, Minh, from start to end. Hưng (1–5, 3:45): the title; Minh, his three friction points and the one-minute test; the survey with Minh's three problems in orange; what would make his friends say yes, each survey number shown in the real build (the LAN room list, pilot name only, the BOTS row); and the rivals, where online play is marked Soon. Khôi (6–10, 4:05 plus the 3:00 demo): what the game is, the demo, what is in a match, bots, and who runs the match (two-ship picture, host and friends' phones, online as a dashed Soon box, one shot step by step). Huy (11–16, 5:10): the use cases, MoSCoW as four bands, one requirement traced from the list to the code with four rows of the chapter 7 matrix, six NFRs, a one-slide summary back to Minh with the 21 of 29 Musts, and thanks. Online play (Unity Lobby + Relay) does not run yet, so the deck says "LAN today, online next" everywhere. The notes of slides 11 and 13 carry a glossary and likely lecturer questions with answers from chapters 2, 4 and 7. Classes used only by this deck start with `sd-`; `data-step` on a `.num` makes a small number count one by one. Same engine, theme and keys; open it like `index.html`. The Pages workflow publishes the screenshots both decks use.

`rehearsal-guide.md` (in Vietnamese, for the team) has the timing, each speaker's opening and link lines, the demo script and the pre-demo checklist.

`../report/slides.tex` is the older 19-slide Beamer version. It does not follow this story order yet.

| File | What |
| --- | --- |
| `index.html` | Every slide (`<section class="slide">`) and its speaker notes in English and Vietnamese (`<aside class="notes">`). `data-sec` is the stage, `data-time` the planned seconds, `data-backup` marks a backup slide, `data-end` the thank-you slide |
| `css/fonts.css` | The game's VT323 font, embedded so it also loads from disk (licence in `assets/fonts/OFL.txt`) |
| `css/deck.css` | Colours, layout and animations; text on the main slides is 28px or larger. Light theme by default (dark text on a pale background reads better on a projector in a lit room); the title and thank-you slides carry `data-theme="dark"` and use the dark theme with larger, brighter text |
| `js/deck.js` | Navigation, count-up numbers, presenter view, overview, print mode, starfield |
| `assets/demo-fallback.mp4` | TODO(team): a 60-second recording of the real build (join, fight, result, rematch), under 15 MB. Until it exists, B0 shows a TODO box and three screenshots |

Images come from `../figures/` by relative path, so this folder must stay next to `figures/`.

## Present

- Open `index.html` in Chrome or Edge, from disk or through VS Code Live Server. No network is needed.
- Keys: Right, PageDown or Space next; Left or PageUp back; Home first slide; End the thank-you slide (backups follow it); F fullscreen; O overview (backups are labelled B0–B13); B black screen; S presenter view (notes, next slide, timer against the 15:25 plan); N notes on the slide; T reset the timer.
- Themes: every slide is light unless it has `data-theme="dark"`. Moving between a dark and a light slide grows a circle of the new background (from the ship on the title slide) while the starfield streaks into a warp; the starfield runs on both themes (pale stars on dark, pixel-art four-point stars with a soft glow in three sizes on light, which fade out where they would cross text).
- `#/7` opens slide 7. `?print` shows every slide in its final state: print to PDF, landscape, no margins, background graphics on.
- A number on a slide is written as `<span class="num" data-value="132">` with a source comment beside it: the deck counts up to `data-value`, ramping the number's colour from grey to its own colour as it nears the value and popping it on landing. Change the value and the text together, and only to a number the chapters give.

## Online

`.github/workflows/presentation-pages.yml` publishes this folder, the figures and the screenshots the deck uses to GitHub Pages on every push to `dev` or `main` that touches them (or by hand from Actions). The site root `https://<owner>.github.io/<repo>/` opens the short deck (`a01/presentation/short.html`); the full deck with backups is at `https://<owner>.github.io/<repo>/a01/presentation/`. Once per repository: Settings > Pages > Source: GitHub Actions, and Settings > Environments > `github-pages` > Deployment branches: add `dev`. Pages on a private repository needs GitHub Pro (free with the GitHub Student Developer Pack).
