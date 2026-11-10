# A01 aligned with the new LAN flow; Android API levels set

- **Date:** 2026-11-04
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (docs done and compiled, 157 pages; the LAN code is still only on `feature/ios-port`)

## What Changed
- A01 now describes Khôi's LAN commit `60f1dfa` (`feature/ios-port`): rooms found on the same Wi-Fi (`LanDiscovery`, UDP 47777), LAN waiting room (`LanRoom`), no port field. Chapter 2 UC-03, UC-04, FR-05, FR-06, FR-11, US-06, AC-05.1–05.5, AC-06.1–06.4; chapter 3 Local Network prompt and LAN finder privacy note; chapter 4 container diagram and CMP-03; chapter 5 PlayerPrefs and API-30/API-31; chapter 6 SCR-19 spec, flows, mockup slot (Figure 6.27), touch targets. Chapter 6 tables after SCR-18 are renumbered (6.29–6.42).
- New IDs: SCR-19 (LAN room), API-30 (`LanHello`, `LanRoster`), API-31 (room finder). Decision row in `decisions.md` (en, vi).
- Player Settings: Minimum API 26, Target API 36 (commit `3febc11`, pushed); chapter 3 no longer lists it as a gap.
- Converter: an uncaptioned table no longer shifts LaTeX table numbers (chapters 2, 5, 6 were off by one).

## Decisions
- The specification follows the LAN code of `60f1dfa`; that commit must reach `dev` before A02.

## Next
- Merge `feature/ios-port` into `dev` before A02 (the docs mark the LAN room Built).
- Khôi: test build with `aapt dump badging` (API 26/36); export Figure 6.27 (SCR-19 mockup) with DRW-19.
- Hwng: decide O-16 (touch targets) and O-17 (ship tints).

## AI Use
- Claude Code compared the commit with A01 and rewrote the LAN parts. Checked by: pending.
