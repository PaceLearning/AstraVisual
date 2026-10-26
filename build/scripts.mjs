// Bundles one project's TypeScript: every file directly in its Scripts folder is an entry, written to wwwroot/dist as an ES module.
// Usage: node build/scripts.mjs <project directory> [Debug|Release]
import { build } from "esbuild";
import { readdirSync } from "node:fs";
import { join, resolve } from "node:path";

const [project, configuration = "Debug"] = process.argv.slice(2);
if (!project) {
  console.error("Name the project directory, such as src/AstraVisual.Canvas.");
  process.exit(1);
}

const scripts = join(resolve(project), "Scripts");
const entryPoints = readdirSync(scripts)
  .filter((file) => file.endsWith(".ts") && !file.endsWith(".d.ts"))
  .map((file) => join(scripts, file));

const release = configuration === "Release";

await build({
  entryPoints,
  outdir: join(resolve(project), "wwwroot", "dist"),
  bundle: true,
  format: "esm",
  target: "es2022",
  sourcemap: !release,
  minify: release,
  logLevel: "warning",
});
