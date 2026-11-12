# Diagram export tools

Exports every figure source in `../../../figures/src/` (generated from the chapters) to `../../../figures/<same name>.png`.

- Setup once here: `npm install`, then download PlantUML 1.2024.7 as `plantuml.jar` in this folder. Needs Node 18+ and Java 11+.
- Run: `./render.sh`.
- Mermaid: mermaid-cli 11.17.0 at 2×, neutral theme. ELK layout by default (`mermaid-elk.json`); the four figures listed in `DAGRE` in `render.sh` use `mermaid-dagre.json`.
- PlantUML: laid out by Graphviz, run as WebAssembly through Node (`dot`, `dot.mjs`), so no Graphviz install is needed.
- `sanitize.py`: a bare `;` outside quotes ends a Mermaid statement and silently draws the rest as extra nodes. The script replaces it in a temporary copy and prints a note; fix the chapter source when it does.
- `handmade/`: figures Graphviz cannot lay out cleanly, drawn as SVG with fixed positions by a Python script and exported with Chrome; `render.sh` skips them. Figure 2.1 (use case diagram) is one: same use cases and relations as the PlantUML block of chapter 2, actors joined to their use cases by straight bus lines. Re-export: `python handmade/fig-2-1-use-case-diagram.py` in `handmade/`, then `chrome --headless=new --force-device-scale-factor=2 --window-size=1300,1566 --screenshot=../../../../figures/fig-2-1-use-case-diagram.png fig-2-1-use-case-diagram.html` (the script prints the size). If chapter 2 changes a use case, change the lists at the top of the script too.
- `dot.cmd`: the Windows version of `dot` for PlantUML.
- `proposals/`: a redrawn source waiting for the chapter owner (Figure 2.1's proposal is replaced by `handmade/`). `fig-2-1-use-case-diagram.puml` has the same use cases and relations as chapter 2, grouped into four boxes and laid out top to bottom; it replaces the PlantUML block of Figure 2.1 in `docs/en/a01/ch2-functional-requirements.md` once approved.
