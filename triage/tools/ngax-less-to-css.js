// Converts the ngax .less files to plain .css files.
// usage: node ngax-less-to-css.js <folder with node_modules/less 4.2.0> <less dir> <out dir>
// Then run stylelint --fix on the output (no autoprefixer: its prefixes would be removed by stylelint and leave duplicates).
const path = require("path");
const fs = require("fs");
const [root, lessDir, outDir] = process.argv.slice(2);
const req = (m) => require(path.join(root, "node_modules", m));
const less = req("less");

const importLine = /^@import '([^']+)\.less';\r?$/;
const toCssImport = (line) => line.replace(importLine, '@import url("$1.css");');

// Files with nesting are compiled by lessc; the others only get their imports renamed
const compiled = new Set(["base", "form"]);

(async () => {
  fs.mkdirSync(outDir, { recursive: true });
  for (const file of fs.readdirSync(lessDir).filter((f) => f.endsWith(".less"))) {
    const name = file.slice(0, -5);
    const src = fs.readFileSync(path.join(lessDir, file), "utf8");
    const eol = src.includes("\r\n") ? "\r\n" : "\n";
    const lines = src.split(/\r?\n/);
    let out;
    if (!compiled.has(name)) {
      out = lines.map(toCssImport).join(eol);
    } else {
      const imports = lines.filter((l) => importLine.test(l)).map(toCssImport);
      const body = lines.filter((l) => !importLine.test(l)).join("\n");
      const css = (await less.render(body, { math: "parens-division" })).css;
      const prefixed = css;
      // lessc indents with 2 spaces; the sources use 4
      const reindented = prefixed.split("\n").map((l) => l.replace(/^( +)/, (s) => s + s));
      // Keep the leading comment above the imports
      let head = 0;
      if (reindented[0].startsWith("/*")) while (!reindented[head++].includes("*/"));
      const parts = [...reindented.slice(0, head), ...imports, ...(imports.length ? [""] : []), ...reindented.slice(head)];
      out = parts.join("\n").replace(/\n+$/, "") + "\n";
      out = out.split("\n").join(eol);
    }
    fs.writeFileSync(path.join(outDir, name + ".css"), out);
  }
})();
