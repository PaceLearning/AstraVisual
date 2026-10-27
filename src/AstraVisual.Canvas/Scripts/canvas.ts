import rough from "roughjs";
import { watchDisplay } from "./drawing/display";
import { seedOf } from "./drawing/seed";

interface Shape {
  id: string;
  x: number;
  y: number;
  width: number;
  height: number;
  outline: "Rectangle" | "Ellipse" | "Diamond";
}

interface Painting {
  width: number;
  height: number;
  shapes: Shape[];
  stop: () => void;
}

const paintings = new WeakMap<HTMLCanvasElement, Painting>();

export function draw(canvas: HTMLCanvasElement, width: number, height: number, json: string): void {
  const stop = paintings.get(canvas)?.stop ?? watchDisplay(() => paint(canvas));

  paintings.set(canvas, { width, height, shapes: JSON.parse(json) as Shape[], stop });
  paint(canvas);
}

export function release(canvas: HTMLCanvasElement): void {
  paintings.get(canvas)?.stop();
  paintings.delete(canvas);
}

function paint(canvas: HTMLCanvasElement): void {
  const painting = paintings.get(canvas);
  const context = canvas.getContext("2d");

  if (!painting || !context) return;

  // The canvas gets one pixel per screen pixel and draws scaled, so lines stay sharp at any density. Setting its size
  // also clears it.
  const density = devicePixelRatio || 1;
  canvas.width = Math.round(painting.width * density);
  canvas.height = Math.round(painting.height * density);
  context.setTransform(density, 0, 0, density, 0, 0);

  const ink = getComputedStyle(canvas).getPropertyValue("--av-ink").trim() || "#1e1e1e";
  const board = rough.canvas(canvas);

  for (const shape of painting.shapes) {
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

    if (shape.outline === "Ellipse") board.ellipse(middleX, middleY, width, height, options);

    if (shape.outline === "Diamond") board.polygon(corners, options);
  }
}
