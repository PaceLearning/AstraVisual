export interface Box {
  x: number;
  y: number;
  width: number;
  height: number;
}

export type Outline = "Rectangle" | "Ellipse" | "Diamond" | "None";

// Where a line from the middle of `box`, heading toward (towardX, towardY), leaves the box's outline. A component
// without an outline is cut at its box.
export function edgePoint(box: Box, outline: Outline, towardX: number, towardY: number): [number, number] {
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

  return [middleX + dx * t, middleY + dy * t];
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
