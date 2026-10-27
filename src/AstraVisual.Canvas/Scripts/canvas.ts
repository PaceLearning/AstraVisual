import rough from "roughjs";
import { watchDisplay } from "./drawing/display";
import { watchFit } from "./drawing/fit";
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
  frame: HTMLElement;
  width: number;
  height: number;
  shapes: Shape[];
  scale: number;
  stop: () => void;
}

const paintings = new WeakMap<HTMLCanvasElement, Painting>();

export function draw(frame: HTMLElement, canvas: HTMLCanvasElement, width: number, height: number, json: string): void {
  const known = paintings.get(canvas);
  const stopDisplay = known ? null : watchDisplay(() => paint(canvas));
  const stopFit = known ? null : watchFit(frame, () => fit(canvas));
  const stop = known?.stop ?? (() => { stopDisplay?.(); stopFit?.(); });

  // A scale of 0 never matches, so the first fit after new shapes always paints.
  paintings.set(canvas, { frame, width, height, shapes: JSON.parse(json) as Shape[], scale: 0, stop });
  fit(canvas);
}

export function release(canvas: HTMLCanvasElement): void {
  paintings.get(canvas)?.stop();
  paintings.delete(canvas);
}

// Shrinks the board to the frame's width, never past its own size, and gives the frame the height of the shrunk board,
// since a transform doesn't change how much room an element takes on the page.
function fit(canvas: HTMLCanvasElement): void {
  const painting = paintings.get(canvas);
  const board = canvas.parentElement;

  if (!painting || !board || painting.frame.clientWidth === 0) return;

  const scale = Math.min(1, painting.frame.clientWidth / painting.width);
  board.style.transform = `scale(${scale})`;
  painting.frame.style.height = `${painting.height * scale}px`;

  if (scale === painting.scale) return;

  painting.scale = scale;
  paint(canvas);
}

function paint(canvas: HTMLCanvasElement): void {
  const painting = paintings.get(canvas);
  const context = canvas.getContext("2d");

  if (!painting || !context || painting.scale === 0) return;

  // The canvas gets one pixel per screen pixel at the board's scale and draws scaled, so lines stay sharp at any
  // density and any fit. Setting its size also clears it.
  const density = (devicePixelRatio || 1) * painting.scale;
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
