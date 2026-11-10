# A01 chapter 3: non-functional requirements

- **Date:** 2026-11-03
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written; baselines, DEV-03/DEV-04 and Unity data types still `TODO(team)`, team review pending)

## What Changed
- `docs/en/a01/ch3-non-functional-requirements.md`: mobile constraints → NFRs, NFR-01–NFR-22 with metric, threshold and source (Android vitals, Google Play API 36, WCAG 2.2, OWASP MASVS v2.1, ISO/IEC 25010:2023), reference devices DEV-01–DEV-05, a measurement method per NFR, permissions, security, Data safety draft, offline/network table, gaps before A02.
- `outline.md`: new NFR-20 (maintainability), NFR-21 (photosensitive safety), NFR-22 (app in background); NFR-07/08 reworded; new code work in section 7.

## Decisions
- LAN traffic stays plain UDP (local network, no tokens); Online through Relay must use DTLS.

## Next
- Code before A02 (each is small): Relay DTLS (`isSecure`), remove the player-ID log in `NetworkBootstrap`, start Unity Services only in the online lobby, transport timeout 5 s, Min API 26 / Target API 36 in the Editor, test the app going to the background.
- Huy: COL-09 baselines into Table 3.5; COL-11 now also covers "HW statistics" and engine diagnostics (both on today).
- DEV-03 must be a ~4 GB Android phone (NFR-01 reference).
- Open question: does the profile get a delete endpoint (promised in Table 3.9)? Settle in chapter 5.
- Next chapter: `/a01-chapter 4` in a new session.

## AI Use
- Claude Code wrote chapter 3 and the outline updates. Checked by: pending.
