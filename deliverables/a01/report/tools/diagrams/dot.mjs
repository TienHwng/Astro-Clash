// A stand-in for Graphviz's `dot` command for PlantUML, using the WebAssembly build of Graphviz.
// Reads DOT from stdin and writes the layout in the format given by -T (svg by default) to stdout.
import { Graphviz } from "@hpcc-js/wasm-graphviz";
const args = process.argv.slice(2);
if (args.includes("-V")) { process.stderr.write("dot - graphviz version 12.2.1 (wasm)\n"); process.exit(0); }
let format = "svg";
for (const a of args) if (a.startsWith("-T")) format = a.slice(2).split(":")[0] || "svg";
let src = ""; process.stdin.setEncoding("utf8");
for await (const chunk of process.stdin) src += chunk;
const gv = await Graphviz.load();
process.stdout.write(gv.layout(src, format, "dot"));
