import rough from "roughjs";
import { watchDisplay } from "./drawing/display";
import { watchConnect, type ConnectEnd } from "./drawing/connect";
import { watchCreate } from "./drawing/create";
import { arrowhead, edgePoint, type Box, type Outline } from "./drawing/edges";
import { watchFit } from "./drawing/fit";
import { seedOf } from "./drawing/seed";
import { watchSelect } from "./drawing/select";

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

interface LineEnd {
  x: number;
  y: number;
  box: Area | null;
  outline: Outline | null;
  id: string | null;
}

interface LineShape {
  id: string;
  from: LineEnd;
  to: LineEnd;
  heads: "End" | "Start" | "Both" | "None";
  faded: boolean;
}

interface StepView {
  area: Area | null;
  focus: string[] | null;
  emphasized: string[];
}

// The board's C# side, which the script tells about what a person did.
interface Editor {
  invokeMethodAsync(method: string, ...args: unknown[]): Promise<unknown>;
}

// Everything the script knows about one board. There is one per canvas for as long as the board lives: the first draw
// makes it and starts listening, and each later draw updates it in place, so the listeners can hold on to it.
interface Painting {
  canvas: HTMLCanvasElement;
  frame: HTMLElement;
  width: number;
  height: number;
  shapes: Shape[];
  lines: LineShape[];
  step: StepView;
  scale: number;
  placed: boolean;
  tool: string | null;
  selection: string[];
  // How far the components being dragged have moved so far, so their outlines and lines follow them.
  offset: { ids: Set<string>; dx: number; dy: number } | null;
  // The label of each line, by the line's id, which the script places since it draws the lines.
  labels: Map<string, HTMLElement>;
  // What the create tool makes: its outline and default size, or null when the tool doesn't create.
  create: { outline: Outline; width: number; height: number } | null;
  // The box being dragged out with the create tool, drawn with the outline of what it will create.
  preview: Box | null;
  // The line being drawn with the connect tool, from where it started to the pointer.
  linking: { from: ConnectEnd; to: ConnectEnd } | null;
  editor: Editor | null;
  stop: () => void;
}

// The space the camera leaves around the components it frames, in board units, and how far it may zoom in.
const cameraMargin = 40;
const cameraMaxScale = 2;

// The space a line leaves between its end and the outline of the component it is anchored on, as Excalidraw does.
const lineGap = 8;

const paintings = new WeakMap<HTMLCanvasElement, Painting>();

export function draw(
  frame: HTMLElement,
  canvas: HTMLCanvasElement,
  width: number,
  height: number,
  json: string,
  linesJson: string,
  view: string,
  tool: string | null,
  createJson: string | null,
  selection: string[],
  editor: Editor | null,
): void {
  const painting = paintings.get(canvas) ?? start(frame, canvas);

  // A drag moved boxes ahead of the board; now the board has drawn them where they belong.
  for (const element of frame.querySelectorAll<HTMLElement>(".av-component")) element.style.translate = "";

  // A scale of 0 never matches, so the first fit after new shapes always paints.
  Object.assign(painting, {
    width,
    height,
    shapes: JSON.parse(json) as Shape[],
    lines: JSON.parse(linesJson) as LineShape[],
    step: JSON.parse(view) as StepView,
    scale: 0,
    tool,
    selection,
    offset: null,
    labels: new Map([...frame.querySelectorAll<HTMLElement>(".av-label[data-id]")].map((label) => [label.dataset.id ?? "", label])),
    create: createJson ? (JSON.parse(createJson) as { outline: Outline; width: number; height: number }) : null,
    preview: null,
    linking: null,
    editor,
  });
  fit(painting);
}

export function release(canvas: HTMLCanvasElement): void {
  paintings.get(canvas)?.stop();
  paintings.delete(canvas);
}

// Makes the painting for a new board and starts listening to the screen and the pointer on its behalf.
function start(frame: HTMLElement, canvas: HTMLCanvasElement): Painting {
  const painting: Painting = {
    canvas,
    frame,
    width: 0,
    height: 0,
    shapes: [],
    lines: [],
    step: { area: null, focus: null, emphasized: [] },
    scale: 0,
    placed: false,
    tool: null,
    selection: [],
    offset: null,
    labels: new Map(),
    create: null,
    preview: null,
    linking: null,
    editor: null,
    stop: () => {},
  };

  // Where a point on the screen is on the board: the board's box on screen already includes the camera's move and zoom.
  const toBoard = (clientX: number, clientY: number): [number, number] => {
    const box = canvas.parentElement?.getBoundingClientRect();
    const scale = painting.scale || 1;

    return [(clientX - (box?.left ?? 0)) / scale, (clientY - (box?.top ?? 0)) / scale];
  };

  const stopDisplay = watchDisplay(() => paint(painting));
  const stopFit = watchFit(frame, () => fit(painting));
  const stopSelect = watchSelect(frame, {
    canSelect: () => painting.tool === "select",
    scale: () => painting.scale || 1,
    selection: () => painting.selection,
    select: (ids) => {
      painting.selection = ids;
      paint(painting);
      void painting.editor?.invokeMethodAsync("Select", ids);
    },
    moving: (ids, dx, dy) => {
      painting.offset = { ids: new Set(ids), dx, dy };
      paint(painting);
    },
    moved: (ids, dx, dy) => void painting.editor?.invokeMethodAsync("Moved", ids, dx, dy),
  });
  const stopCreate = watchCreate(frame, {
    shape: () => painting.create,
    toBoard,
    preview: (box) => {
      painting.preview = box;
      paint(painting);
    },
    created: (x, y, createdWidth, createdHeight) => void painting.editor?.invokeMethodAsync("Created", x, y, createdWidth, createdHeight),
  });
  const stopConnect = watchConnect(frame, {
    canConnect: () => painting.tool === "connect",
    toBoard,
    componentAt: (clientX, clientY) => {
      const element = document.elementFromPoint(clientX, clientY)?.closest<HTMLElement>(".av-component[data-id]:not(.av-label):not(.av-action)");

      return element && frame.contains(element) ? (element.dataset.id ?? null) : null;
    },
    preview: (from, to) => {
      painting.linking = { from, to };
      paint(painting);
    },
    clear: () => {
      painting.linking = null;
      paint(painting);
    },
    connected: (from, to) => void painting.editor?.invokeMethodAsync("Connected", from.id, from.x, from.y, to.id, to.x, to.y),
  });

  painting.stop = () => {
    stopDisplay();
    stopFit();
    stopSelect();
    stopCreate();
    stopConnect();
  };
  paintings.set(canvas, painting);

  return painting;
}

// The frame takes the height of the whole board shrunk to the frame's width, never past its own size, since a
// transform doesn't change how much room an element takes on the page. Without a camera area the board fills it that
// way; with one, the board moves and zooms so the area sits in the middle of the frame.
function fit(painting: Painting): void {
  const board = painting.canvas.parentElement;
  const frameWidth = painting.frame.clientWidth;

  if (!board || frameWidth === 0) return;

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
  paint(painting);
}

function paint(painting: Painting): void {
  const canvas = painting.canvas;
  const context = canvas.getContext("2d");

  if (!context || painting.scale === 0) return;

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
  const offset = painting.offset;
  const shifted = (id: string | null, x: number, y: number): [number, number] =>
    offset && id !== null && offset.ids.has(id) ? [x + offset.dx, y + offset.dy] : [x, y];
  const shiftedEnd = (end: LineEnd): LineEnd => {
    const [x, y] = shifted(end.id, end.x, end.y);
    const [boxX, boxY] = end.box ? shifted(end.id, end.box.x, end.box.y) : [0, 0];

    return { ...end, x, y, box: end.box ? { ...end.box, x: boxX, y: boxY } : null };
  };

  const boardElement = canvas.parentElement;

  // While components are dragged, what hangs off them follows: the views of step actions anchored on them.
  for (const element of boardElement?.querySelectorAll<HTMLElement>(".av-action[data-anchor]") ?? []) {
    const moving = offset !== null && offset.ids.has(element.dataset.anchor ?? "");

    if (moving) element.style.translate = `${offset.dx}px ${offset.dy}px`;
  }

  // Sketches one outline in a box, with Excalidraw's rounded rectangles.
  const sketch = (outline: Outline, x: number, y: number, width: number, height: number, options: { seed: number; stroke: string; strokeWidth: number; roughness: number; preserveVertices: boolean }): void => {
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

    if (outline === "Rectangle") board.path(rounded, options);

    if (outline === "Ellipse") board.ellipse(middleX, middleY, width, height, options);

    if (outline === "Diamond") board.polygon(corners, options);
  };

  for (const shape of painting.shapes) {
    context.globalAlpha = focus && !focus.has(shape.id) ? 0.25 : 1;

    // An emphasized outline keeps its seed, so it wobbles the same way, only in the accent colour and thicker.
    const stands = emphasized.has(shape.id);
    const [x, y] = shifted(shape.id, shape.x, shape.y);
    sketch(shape.outline, x, y, shape.width, shape.height, { seed: seedOf(shape.id), stroke: stands ? accent : ink, strokeWidth: stands ? 3 : 2, roughness: 1, preserveVertices: true });
  }

  // The box being dragged out with the create tool, in the outline of what it will create; a component without an
  // outline shows as a dashed box.
  const preview = painting.preview;
  const making = painting.create;

  if (preview && making) {
    context.globalAlpha = 0.7;
    sketch(making.outline, preview.x, preview.y, preview.width, preview.height, { seed: 1, stroke: ink, strokeWidth: 2, roughness: 1, preserveVertices: true });
  }

  if (preview && making?.outline === "None") {
    context.strokeStyle = accent;
    context.setLineDash([6, 4]);
    context.strokeRect(preview.x, preview.y, preview.width, preview.height);
    context.setLineDash([]);
  }

  for (const line of painting.lines) {
    context.globalAlpha = line.faded ? 0.25 : 1;

    const stands = emphasized.has(line.id);
    const options = { seed: seedOf(line.id), stroke: stands ? accent : ink, strokeWidth: stands ? 3 : 2, roughness: 1, preserveVertices: true };
    const from = shiftedEnd(line.from);
    const to = shiftedEnd(line.to);


    // An end on a component is cut where the line leaves that component's outline, then pulled back by the gap.
    const [x1, y1] = from.box ? edgePoint(from.box, from.outline ?? "Rectangle", to.x, to.y) : [from.x, from.y];
    const [x2, y2] = to.box ? edgePoint(to.box, to.outline ?? "Rectangle", from.x, from.y) : [to.x, to.y];
    const length = Math.hypot(x2 - x1, y2 - y1);
    const label = painting.labels.get(line.id);

    // The label sits in the middle of the part of the line that shows, so it follows the line wherever it goes.
    if (label) {
      label.style.left = `${(x1 + x2) / 2 - label.offsetWidth / 2}px`;
      label.style.top = `${(y1 + y2) / 2 - label.offsetHeight / 2}px`;
      label.style.visibility = "visible";
    }
    const startGap = from.box ? lineGap : 0;
    const endGap = to.box ? lineGap : 0;

    // Components that touch or overlap leave no room for a line between them.
    if (length <= startGap + endGap) continue;

    const ux = (x2 - x1) / length;
    const uy = (y2 - y1) / length;
    const startX = x1 + ux * startGap;
    const startY = y1 + uy * startGap;
    const endX = x2 - ux * endGap;
    const endY = y2 - uy * endGap;

    board.line(startX, startY, endX, endY, options);

    if (line.heads === "End" || line.heads === "Both") board.linearPath(arrowhead(endX, endY, ux, uy), options);

    if (line.heads === "Start" || line.heads === "Both") board.linearPath(arrowhead(startX, startY, -ux, -uy), options);
  }

  // The line being drawn with the connect tool. An end on a component heads from its middle and is cut at its outline,
  // like a finished line, and each component it will attach to gets a dashed accent box.
  const linking = painting.linking;
  const boxOf = (id: string | null): { box: Box; outline: Outline } | null => {
    const element = id ? boardElement?.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label):not(.av-action)`) : null;

    return element ? { box: { x: element.offsetLeft, y: element.offsetTop, width: element.offsetWidth, height: element.offsetHeight }, outline: painting.shapes.find((shape) => shape.id === id)?.outline ?? "Rectangle" } : null;
  };

  if (linking) {
    const start = boxOf(linking.from.id);
    const finish = boxOf(linking.to.id);
    const fromX = start ? start.box.x + start.box.width / 2 : linking.from.x;
    const fromY = start ? start.box.y + start.box.height / 2 : linking.from.y;
    const toX = finish ? finish.box.x + finish.box.width / 2 : linking.to.x;
    const toY = finish ? finish.box.y + finish.box.height / 2 : linking.to.y;
    const [x1, y1] = start ? edgePoint(start.box, start.outline, toX, toY) : [fromX, fromY];
    const [x2, y2] = finish ? edgePoint(finish.box, finish.outline, fromX, fromY) : [toX, toY];
    const length = Math.hypot(x2 - x1, y2 - y1);
    const startGap = start ? lineGap : 0;
    const endGap = finish ? lineGap : 0;
    const options = { seed: 2, stroke: ink, strokeWidth: 2, roughness: 1, preserveVertices: true };

    context.globalAlpha = 0.8;

    if (length > startGap + endGap + 1) {
      const ux = (x2 - x1) / length;
      const uy = (y2 - y1) / length;

      board.line(x1 + ux * startGap, y1 + uy * startGap, x2 - ux * endGap, y2 - uy * endGap, options);
      board.linearPath(arrowhead(x2 - ux * endGap, y2 - uy * endGap, ux, uy), options);
    }

    context.globalAlpha = 1;
    context.strokeStyle = accent;
    context.lineWidth = 1.5;
    context.setLineDash([6, 4]);

    for (const attached of [start, finish]) {
      if (attached) context.strokeRect(attached.box.x - 6, attached.box.y - 6, attached.box.width + 12, attached.box.height + 12);
    }

    context.setLineDash([]);
  }

  // A dashed accent box around each selected component, and around the label of each selected line.
  const selected = new Set(painting.selection);
  context.globalAlpha = 1;
  context.strokeStyle = accent;
  context.lineWidth = 1.5;
  context.setLineDash([6, 4]);

  for (const element of boardElement?.querySelectorAll<HTMLElement>(".av-component[data-id]") ?? []) {
    const id = element.dataset.id ?? "";

    if (!selected.has(id)) continue;

    const [x, y] = shifted(id, element.offsetLeft, element.offsetTop);
    context.strokeRect(x - 6, y - 6, element.offsetWidth + 12, element.offsetHeight + 12);
  }

  context.setLineDash([]);
}
