# A01 deck: light theme for the projector, dark title and end slides

- **Date:** 2026-11-12
- **Member:** Hwng
- **Branch:** feat/a01-deck-light
- **Status:** done

## What Changed
- `deliverables/a01/presentation/`: slides 2–15 and the backups use a light theme (pale background, dark text); the title and thank-you slides keep the dark theme (`data-theme="dark"`) with larger, brighter text.
- The starfield runs on both themes. Moving between a dark and a light slide plays a warp: a circle of the new background grows (from the ship on the title slide) while the stars streak.
- Numbers on light slides: pixel shadow in their own colour, highlighted numbers in orange (54M, 132, 28 were navy). The count-up ramps the colour from grey to the final colour as the number nears its value, then pops.
- Theme colours are CSS variables on `.light` and `.dark` in `css/deck.css`; the presenter window uses the dark theme.

## Decisions
- Light by default because classroom projectors wash out dark backgrounds and grey text; the dark theme stays where the slide has little text and sets the game's mood.

## Next
- All: open slides 3, 5 and 12 on the real projector from the back row before the talk.
- If the light starfield looks like dust on the projector, lower the star counts in `js/deck.js` (the `k` sizes in the starfield).

## AI Use
- Claude Code wrote the themes, the starfield and the transition. Logged in `ai-usage-log.md`; checked by: pending.
