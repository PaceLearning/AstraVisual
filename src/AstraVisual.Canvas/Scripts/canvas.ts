import rough from "roughjs";
import { seedOf } from "./drawing/seed";

interface Shape {
  id: string;
  x: number;
  y: number;
  width: number;
  height: number;
  outline: "Rectangle" | "Ellipse" | "Diamond";
}

export function draw(canvas: HTMLCanvasElement, json: string): void {
  const shapes = JSON.parse(json) as Shape[];
  const context = canvas.getContext("2d");
  const ink = getComputedStyle(canvas).getPropertyValue("--av-ink").trim() || "#1e1e1e";
  const board = rough.canvas(canvas);
  
  if (!context) return;
  context.clearRect(0, 0, canvas.width, canvas.height);

  for (const shape of shapes) {
    const options = { seed: seedOf(shape.id), stroke: ink, strokeWidth: 2, roughness: 1, preserveVertices: true };
    const { x, y, width, height } = shape;
    const middleX = x + width / 2;
    const middleY = y + height / 2;
    const corners: [number, number][] = [
      [middleX, y],
      [x + width, middleY],
      [middleX, y + height],
      [x, middleY],
    ];

    const radius = Math.min(Math.min(width, height) * 0.25, 32);
    const rounded =
      `M ${x + radius} ${y} L ${x + width - radius} ${y} Q ${x + width} ${y}, ${x + width} ${y + radius} ` +
      `L ${x + width} ${y + height - radius} Q ${x + width} ${y + height}, ${x + width - radius} ${y + height} ` +
      `L ${x + radius} ${y + height} Q ${x} ${y + height}, ${x} ${y + height - radius} ` +
      `L ${x} ${y + radius} Q ${x} ${y}, ${x + radius} ${y}`;

    if (shape.outline === "Rectangle") board.path(rounded, options);

    if (shape.outline === "Ellipse") board.ellipse(middleX, middleY, shape.width, shape.height, options);

    if (shape.outline === "Diamond") board.polygon(corners, options);
  }
}
