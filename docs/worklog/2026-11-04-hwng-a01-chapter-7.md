# A01 chapter 7, consistency fixes and mock grading; report assembled

- **Date:** 2026-11-04
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written and compiled, 197 pages; waits for team data and the diagram exports)

## What Changed
- New `docs/en/a01/ch7-traceability.md` (1.7): Table 7.1 FR → chapter 1 source → UC → AC → SCR → CMP → API; reverse coverage; NFR → component → test; UC → flows → SD/ST; ACs by test kind; checks K-1–K-12; defects D-01–D-32; canonical values; glossary; work items W-01–W-27 for A02.
- 32 defects fixed in their source chapters, among them: outline master tables synced; ch2 UC-01 flows D1/ED1, status line 6 s, use case diagram relations, new AC-08.5, AC-10.6, AC-28.5, AC-28.6 (now **132 ACs**); ch3 NFR-04 measurement, token storage reason; ch4 **new SD-6 LAN** (Figure 4.10, ST figures now 4.11–4.13), Figure 4.4 component arrows; ch5 `submit_match_result` now `security definer` with insert revoked, Figure 5.2 fields.
- Executive summary, revision 0.8, slides (1.7 frames), task split DRW-11/DRW-12/WRT-06 (en, vi). PDF numbers match all 212 Markdown captions.
- Mock grading by a second agent (strict lecturer, rubric only): 69.75 → 74.75/100 after fixes; 22.75 lost to team data, 1.75 to O-16/O-17.
- LAN commit `60f1dfa` is already on `dev` (PR #5); this branch lacks the LAN scripts.

## Decisions
- None. O-16 and O-17 stay open (section 7.2.4).

## Next
- **Khôi (biggest gain, ~10 points):** export the 26 diagram sources in `docs/report/a01/figures/src/` (DRW-06–DRW-15; note the new `fig-4-10-sd-6-host-join.mmd` and renamed ST files); mockups DRW-19, prototype link DRW-20, design sheet, wireframe photos; student ID.
- **Huy:** COL-02 survey (and n in the executive summary), COL-03 interviews, COL-04 sessions, COL-05, COL-06 DEV-03/DEV-04, COL-09 baselines, COL-11 Unity data types, `ACCESS_NETWORK_STATE`.
- **Hưng:** fill Tables 1.3, 1.29 and the personas from the data, decide O-16/O-17 and the † values (T-5), then re-run `/a01-chapter 7`. **Team:** REP-02 usability results, W-xx owners, cover class/group, shares, revision 1.0, review Appendix A rows.

## AI Use
- Claude Code wrote chapter 7, the consistency fixes and the summary, and ran the mock grading. Checked by: pending.
