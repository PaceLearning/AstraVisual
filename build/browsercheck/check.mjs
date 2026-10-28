// Opens a lesson page in headless Chrome through the DevTools protocol, waits for the Blazor circuit, presses Next
// through every step and prints every console error, uncaught exception and circuit error it sees, with the step it
// happened on. Run from the repository root:
//   node build/browsercheck/check.mjs http://localhost:5317/lessons/programming-2 [steps]
// Node 22 or later, for its built in WebSocket.
import { spawn } from "node:child_process";
import { setTimeout as sleep } from "node:timers/promises";

const url = process.argv[2];
const steps = Number(process.argv[3] ?? 20);
const port = 9333;
const chrome = ["C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", "C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe"];
const browser = spawn(chrome[0], [`--remote-debugging-port=${port}`, "--headless=new", "--disable-gpu", "--no-first-run", "--window-size=1600,1000", `--user-data-dir=${process.env.TEMP}\\av-browsercheck`, "about:blank"], { stdio: "ignore" });

try {
  // The browser takes a moment to listen.
  let targets = [];
  for (let i = 0; i < 40 && targets.length === 0; i++) {
    await sleep(250);
    targets = await fetch(`http://127.0.0.1:${port}/json/list`).then((r) => r.json()).catch(() => []);
  }
  const page = targets.find((t) => t.type === "page");
  if (!page) throw new Error("No page target.");

  const ws = new WebSocket(page.webSocketDebuggerUrl);
  await new Promise((resolve, reject) => { ws.onopen = resolve; ws.onerror = reject; });
  let next = 1;
  const waiting = new Map();
  const events = [];
  let step = "load";
  ws.onmessage = (m) => {
    const msg = JSON.parse(m.data);
    if (msg.id && waiting.has(msg.id)) { waiting.get(msg.id)(msg); waiting.delete(msg.id); return; }
    if (msg.method === "Runtime.consoleAPICalled" && (msg.params.type === "error" || msg.params.type === "warning")) {
      events.push(`${step}: console.${msg.params.type}: ${msg.params.args.map((a) => a.value ?? a.description ?? "").join(" ").slice(0, 600)}`);
    }
    if (msg.method === "Runtime.exceptionThrown") {
      const d = msg.params.exceptionDetails;
      events.push(`${step}: exception: ${d.exception?.description ?? d.text}`.slice(0, 800));
    }
    if (msg.method === "Log.entryAdded" && msg.params.entry.level === "error") {
      events.push(`${step}: log: ${msg.params.entry.text.slice(0, 400)}`);
    }
  };
  const send = (method, params = {}) => new Promise((resolve) => { const id = next++; waiting.set(id, resolve); ws.send(JSON.stringify({ id, method, params })); });
  const evaluate = async (expression) => (await send("Runtime.evaluate", { expression, returnByValue: true, awaitPromise: true })).result?.result?.value;

  await send("Runtime.enable");
  await send("Log.enable");
  await send("Page.enable");
  await send("Page.navigate", { url });
  await sleep(6000);

  const title = await evaluate("document.title");
  const boxes = await evaluate("document.querySelectorAll('.av-component').length");
  const connected = await evaluate("!!document.querySelector('.av-board canvas') && document.querySelector('.av-board').style.transform !== ''");
  console.log(`title: ${title}; components in DOM: ${boxes}; board placed by the canvas script: ${connected}`);

  for (let i = 0; i < steps; i++) {
    const label = await evaluate("document.querySelector('.where small')?.textContent ?? ''");
    const disabled = await evaluate("document.querySelector('.arrow[title^=\"Next\"]')?.disabled ?? true");
    if (disabled) break;
    step = `after Next from "${label.trim()}"`;
    await evaluate("document.querySelector('.arrow[title^=\"Next\"]').click(); true");
    await sleep(2500);
    const after = await evaluate("document.querySelector('.where small')?.textContent ?? ''");
    const gone = await evaluate("!!document.querySelector('#components-reconnect-modal, .components-reconnect-show, [class*=reconnect]:not([style*=\"display: none\"])')");
    console.log(`${step} -> "${after.trim()}"${gone ? " (circuit lost: reconnect dialog showing)" : ""}`);
    if (gone) break;
  }

  for (const e of events) console.log(e);
  if (events.length === 0) console.log("No browser errors.");
  ws.close();
} finally {
  browser.kill();
}
