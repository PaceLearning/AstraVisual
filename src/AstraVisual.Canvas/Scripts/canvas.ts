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

interface Area {
  x: number;
  y: number;
  width: number;
  height: number;
}

interface StepView {
  area: Area | null;
  focus: string[] | null;
  emphasized: string[];
}

interface Painting {
  frame: HTMLElement;
  width: number;
  height: number;
  shapes: Shape[];
  step: StepView;
  scale: number;
  placed: boolean;
  stop: () => void;
}

// The space the camera leaves around the components it frames, in board units, and how far it may zoom in.
const cameraMargin = 40;
const cameraMaxScale = 2;

const paintings = new WeakMap<HTMLCanvasElement, Painting>();

export function draw(frame: HTMLElement, canvas: HTMLCanvasElement, width: number, height: number, json: string, view: string): void {
  const known = paintings.get(canvas);
  const stopDisplay = known ? null : watchDisplay(() => paint(canvas));
  const stopFit = known ? null : watchFit(frame, () => fit(canvas));
  const stop = known?.stop ?? (() => { stopDisplay?.(); stopFit?.(); });

  // A scale of 0 never matches, so the first fit after new shapes always paints.
  paintings.set(canvas, {
    frame,
    width,
    height,
    shapes: JSON.parse(json) as Shape[],
    step: JSON.parse(view) as StepView,
    scale: 0,
    placed: known?.placed ?? false,
    stop,
  });
  fit(canvas);
}

export function release(canvas: HTMLCanvasElement): void {
  paintings.get(canvas)?.stop();
  paintings.delete(canvas);
}

// The frame takes the height of the whole board shrunk to the frame's width, never past its own size, since a
// transform doesn't change how much room an element takes on the page. Without a camera area the board fills it that
// way; with one, the board moves and zooms so the area sits in the middle of the frame.
function fit(canvas: HTMLCanvasElement): void {
  const painting = paintings.get(canvas);
  const board = canvas.parentElement;
  const frameWidth = painting?.frame.clientWidth ?? 0;

  if (!painting || !board || frameWidth === 0) return;

  const whole = Math.min(1, frameWidth / painting.width);
  const frameHeight = painting.height * whole;
  const area = painting.step.area;
  const framed = area && {
    x: area.x - cameraMargin,
    y: area.y - cameraMargin,
    width: area.width + cameraMargin * 2,
    height: area.height + cameraMargin * 2,
  };
  const scale = framed ? Math.min(frameWidth / framed.width, frameHeight / framed.height, cameraMaxScale) : whole;
  const x = framed ? frameWidth / 2 - (framed.x + framed.width / 2) * scale : 0;
  const y = framed ? frameHeight / 2 - (framed.y + framed.height / 2) * scale : 0;

  // The first placing jumps straight there; after that the board's transition animates each move.
  if (!painting.placed) board.style.transition = "none";
  board.style.transform = `translate(${x}px, ${y}px) scale(${scale})`;
  painting.frame.style.height = `${frameHeight}px`;
  if (!painting.placed) void board.offsetWidth;
  board.style.transition = "";
  painting.placed = true;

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

  const focus = painting.step.focus ? new Set(painting.step.focus) : null;
  const emphasized = new Set(painting.step.emphasized);
  const accent = getComputedStyle(canvas).getPropertyValue("--av-accent").trim() || ink;

  for (const shape of painting.shapes) {
    context.globalAlpha = focus && !focus.has(shape.id) ? 0.25 : 1;

    // An emphasized outline keeps its seed, so it wobbles the same way, only in the accent colour and thicker.
    const stands = emphasized.has(shape.id);
    const options = { seed: seedOf(shape.id), stroke: stands ? accent : ink, strokeWidth: stands ? 3 : 2, roughness: 1, preserveVertices: true };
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
