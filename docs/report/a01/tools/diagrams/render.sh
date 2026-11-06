#!/bin/bash
# Export every diagram source in figures/src to figures/<same name>.png at 2x, in the report's black-and-white style.
# Needs Node 18+ and Java 11+ on PATH. Setup once in this folder: `npm install`, then download PlantUML 1.2024.7
# (https://github.com/plantuml/plantuml/releases) as plantuml.jar here. Run: ./render.sh (from any folder).
# Layout: ELK (orthogonal lines, no overlapping labels) by default; the figures in DAGRE read better with Mermaid's
# default layout. Sequence and quadrant charts are the same either way.
T=$(cd "$(dirname "$0")" && pwd); F="${1:-$T/../../figures}"; M="$T/node_modules/.bin/mmdc"; ok=0; fail=0
DAGRE=" fig-1-5-core-loop-shoot-move fig-4-11-st-1-bot-finite fig-4-12-st-2-match-phases fig-6-2-main-user-flow-from "
for f in "$F"/src/*.mmd; do
  n=$(basename "$f" .mmd)
  cfg="$T/mermaid-elk.json"; [[ "$DAGRE" == *" $n "* ]] && cfg="$T/mermaid-dagre.json"
  # A bare ';' outside quotes ends a Mermaid statement and silently turns the rest into new nodes; see sanitize.py.
  python3 -I "$T/sanitize.py" "$f" "$T/tmp-$n.mmd" 2> "$T/$n.sanitize.log" && [ -s "$T/$n.sanitize.log" ] && echo "note: $n has ';' outside quotes, fix the chapter source"
  if "$M" -q -i "$T/tmp-$n.mmd" -o "$F/$n.png" -s 2 -b white -c "$cfg" > "$T/$n.log" 2>&1; then ok=$((ok+1)); else fail=$((fail+1)); echo "FAIL $n (see $T/$n.log)"; fi
  rm -f "$T/tmp-$n.mmd"
done
# PlantUML lays diagrams out with Graphviz; ./dot runs the WebAssembly build of Graphviz through Node.
for f in "$F"/src/*.puml; do
  if GRAPHVIZ_DOT="$T/dot" java -DGRAPHVIZ_DOT="$T/dot" -jar "$T/plantuml.jar" -Sdpi=192 -tpng -o "$F" "$f"; then ok=$((ok+1)); else fail=$((fail+1)); echo "FAIL $(basename "$f")"; fi
done
echo "ok=$ok fail=$fail"
