export interface Box {
  x: number;
  y: number;
  width: number;
  height: number;
}

export type Outline = "Rectangle" | "Ellipse" | "Diamond" | "None" | "Path";

// A Path outline is written in a square this many units wide and tall, stretched to the component's box.
const pathSquare = 100;
const pathToken = /[MmLlHhVvCcSsQqTtAaZz]|[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?/g;
// What each argument of a path command is: x and y are places, stretched and moved onto the box when the command is in
// capitals; w and h are lengths, only stretched; n is kept as it is, like an arc's turn and flags.
const pathArguments: Record<string, string> = { M: "xy", L: "xy", T: "xy", H: "x", V: "y", C: "xyxyxy", S: "xyxy", Q: "xyxy", A: "whnnnxy", Z: "" };
let probe: CanvasRenderingContext2D | null = null;

// A Path outline's SVG path, written in the square of 100 units, stretched onto `box` in board units. Null when the path
// can't be read, so nothing is sketched for it.
export function scalePath(path: string, box: Box): string | null {
  const tokens = path.match(pathToken) ?? [];
  const scaleX = box.width / pathSquare;
  const scaleY = box.height / pathSquare;
  const written: string[] = [];
  let command = "";

  if (path.replace(pathToken, "").replace(/[\s,]/g, "") !== "" || tokens.length === 0) return null;

  for (let i = 0; i < tokens.length; ) {
    const token = tokens[i] ?? "";
    const letter = /^[a-z]$/i.test(token);

    if (letter) {
      command = token;
      written.push(token);
      i++;
    }

    const pattern = pathArguments[command.toUpperCase()];

    if (pattern === undefined) return null;

    // A command with no arguments takes no numbers after it.
    if (pattern === "" && letter) continue;

    const group = tokens.slice(i, i + pattern.length);

    if (pattern === "" || group.length < pattern.length || group.some((each) => /^[a-z]$/i.test(each))) return null;

    const absolute = command === command.toUpperCase();

    written.push(
      group
        .map((each, k) => {
          const value = Number(each);
          const role = pattern[k];

          return role === "x" ? value * scaleX + (absolute ? box.x : 0)
            : role === "y" ? value * scaleY + (absolute ? box.y : 0)
            : role === "w" ? value * scaleX
            : role === "h" ? value * scaleY
            : value;
        })
        .join(" "),
    );
    i += pattern.length;
  }

  return written.join(" ");
}

// Where a line from the middle of `box`, heading toward (towardX, towardY), leaves the box's outline. A component
// without an outline is cut at its box. A Path outline is cut where the line last leaves the path's filled shape on its
// way out, found by stepping in from the box's edge, or at the box when the path can't be read or the line never
// crosses it.
export function edgePoint(box: Box, outline: Outline, towardX: number, towardY: number, path?: string | null): [number, number] {
  const middleX = box.x + box.width / 2;
  const middleY = box.y + box.height / 2;
  const dx = towardX - middleX;
  const dy = towardY - middleY;
  const a = box.width / 2;
  const b = box.height / 2;

  if (dx === 0 && dy === 0) return [middleX, middleY];

  const t =
    outline === "Ellipse" ? 1 / Math.sqrt((dx / a) ** 2 + (dy / b) ** 2)
    : outline === "Diamond" ? 1 / (Math.abs(dx) / a + Math.abs(dy) / b)
    : Math.min(a / Math.abs(dx), b / Math.abs(dy));
  const edge: [number, number] = [middleX + dx * t, middleY + dy * t];
  const scaled = outline === "Path" && path ? scalePath(path, box) : null;

  if (!scaled) return edge;

  // Any 2D context can tell whether a point is inside a path, so one is made the first time and kept.
  probe ??= document.createElement("canvas").getContext("2d");

  const context = probe;

  if (!context) return edge;

  const shape = new Path2D(scaled);
  const at = (along: number): [number, number] => [middleX + (edge[0] - middleX) * along, middleY + (edge[1] - middleY) * along];
  const inside = (along: number): boolean => {
    const [x, y] = at(along);

    return context.isPointInPath(shape, x, y);
  };
  const steps = 64;
  let outer = 1;

  while (outer > 0 && !inside(outer - 1 / steps)) outer -= 1 / steps;

  if (outer <= 0) return edge;

  // The crossing lies between a point inside and the one outside it, narrowed down by halving.
  let low = outer - 1 / steps;
  let high = outer;

  for (let i = 0; i < 10; i++) {
    const half = (low + high) / 2;
    const within = inside(half);

    low = within ? half : low;
    high = within ? high : half;
  }

  return at((low + high) / 2);
}

// The two strokes of an arrowhead whose tip is at (tipX, tipY), pointing along (ux, uy), as one path through the tip.
export function arrowhead(tipX: number, tipY: number, ux: number, uy: number): [number, number][] {
  const size = 18;
  const angle = Math.PI / 7;
  const wing = (turn: number): [number, number] => [
    tipX - size * (ux * Math.cos(turn) - uy * Math.sin(turn)),
    tipY - size * (uy * Math.cos(turn) + ux * Math.sin(turn)),
  ];

  return [wing(angle), [tipX, tipY], wing(-angle)];
}
