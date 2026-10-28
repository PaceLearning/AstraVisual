import { getStroke } from "perfect-freehand";
import rough from "roughjs";
import { watchClick } from "./drawing/click";
import { watchDisplay } from "./drawing/display";
import { watchConnect, type ConnectEnd } from "./drawing/connect";
import { watchCreate } from "./drawing/create";
import { watchDraw, type StrokePoint } from "./drawing/draw";
import { watchEdit } from "./drawing/edit";
import { arrowhead, edgePoint, scalePath, type Box, type Outline } from "./drawing/edges";
import { watchFit } from "./drawing/fit";
import { watchKeys } from "./drawing/keys";
import { middleOf, watchLines, type Bend, type DrawnLine, type LineEdit } from "./drawing/lines";
import { watchPan } from "./drawing/pan";
import { partBox } from "./drawing/parts";
import { watchResize } from "./drawing/resize";
import { seedOf } from "./drawing/seed";
import { watchSelect } from "./drawing/select";

interface Shape {
  id: string;
  x: number;
  y: number;
  width: number;
  height: number;
  outline: Outline;
  colour: string | null;
  // For a Path outline, its SVG path in a square of 100 units, stretched to the box.
  path?: string | null;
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
  parts?: string[] | null;
  path?: string | null;
}

interface LineShape {
  id: string;
  from: LineEnd;
  to: LineEnd;
  heads: "End" | "Start" | "Both" | "None";
  faded: boolean;
  editable: boolean;
  via: Bend | null;
  colour: string | null;
  curve: Bend[] | null;
  dashed: boolean;
  flow: { forward: boolean; speed: number } | null;
  retargeted: boolean;
}

interface StrokeShape {
  id: string;
  points: StrokePoint[];
  faded: boolean;
  colour: string | null;
}

// A part of a component the camera frames, with the component's whole box to frame when its view marks no such part.
interface CameraPart {
  id: string;
  parts: string[];
  fallback: Area;
}

interface StepView {
  area: Area | null;
  focus: string[] | null;
  emphasized: string[];
  moved: string[];
  state: string | null;
  parts: CameraPart[];
}

// Components sliding to the place a state moves them to, or back: how far each still has to go when the slide starts, in
// board units, and when it started.
interface Tween {
  deltas: Map<string, [number, number]>;
  start: number;
}

// Line ends sliding to the anchor a state retargets them to, or back: where each end showed when the slide started, in
// board units, and when it started.
interface Retween {
  ends: Map<string, [number, number]>;
  start: number;
}

// One flowing line as it was last painted: the points it passes through, the box its label's words cut out of it, and
// how its dots look and travel.
interface Flowing {
  path: Bend[];
  hole: Box | null;
  colour: string;
  alpha: number;
  forward: boolean;
  speed: number;
}

// The board's C# side, which the script tells about what a person did.
interface Editor {
  invokeMethodAsync(method: string, ...args: unknown[]): Promise<unknown>;
}

// Blazor's own script, which wraps bytes so C# can read them as a stream.
declare const DotNet: {
  createJSStreamReference(data: ArrayBufferView): unknown;
};

// Everything the script knows about one board. There is one per canvas for as long as the board lives: the first draw
// makes it and starts listening, and each later draw updates it in place, so the listeners can hold on to it.
interface Painting {
  canvas: HTMLCanvasElement;
  frame: HTMLElement;
  width: number;
  height: number;
  shapes: Shape[];
  lines: LineShape[];
  strokes: StrokeShape[];
  step: StepView;
  scale: number;
  placed: boolean;
  tool: string | null;
  selection: string[];
  // The single keys the app picks a tool with.
  shortcuts: string[];
  // How far the components being dragged have moved so far, so their outlines and lines follow them.
  offset: { ids: Set<string>; dx: number; dy: number } | null;
  // The label of each line, by the line's id, which the script places since it draws the lines.
  labels: Map<string, HTMLElement>;
  // What the create tool makes: its outline and default size, or null when the tool doesn't create.
  create: { outline: Outline; width: number; height: number; path?: string | null } | null;
  // The palette name of what the tool makes, which it is drawn in while a person makes it, or null for ink.
  colour: string | null;
  // The box being dragged out with the create tool, drawn with the outline of what it will create.
  preview: Box | null;
  // The line being drawn with the connect tool, from where it started to the pointer.
  linking: { from: ConnectEnd; to: ConnectEnd } | null;
  // Where each line was last drawn, so a press can pick it and its ends can be dragged.
  drawn: Map<string, DrawnLine>;
  // The stroke being drawn with the draw tool, until the board has it.
  drawing: StrokePoint[] | null;
  // A line whose ends or bend are being dragged, drawn with them until the board has them.
  editing: ({ id: string } & LineEdit) | null;
  // The box being dragged out on empty board with the select tool, which selects what lies inside it.
  boxing: Box | null;
  // A box whose corner handle is being dragged, with its size so far, so its outline and lines follow it.
  resizing: { id: string; box: Box } | null;
  // The top left of each component's box as the board last placed it, so a moved component can slide from there.
  places: Map<string, [number, number]>;
  tween: Tween | null;
  retween: Retween | null;
  // The animation frame that paints the next step of the slide.
  tweenFrame: number;
  // The canvas over the ink that holds only the dots of flowing lines, the lines that flow, and the animation frame that
  // moves their dots.
  flowCanvas: HTMLCanvasElement | null;
  flows: Flowing[];
  flowFrame: number;
  // How many canvas pixels the last paint gave each board unit, which the flow canvas matches.
  density: number;
  // The person's own pan, in screen pixels, and zoom, as a factor, on top of where the state's camera puts the board.
  view: { x: number; y: number; zoom: number };
  // The paint waiting for a person to stop zooming.
  sharpen: number;
  editor: Editor | null;
  // Zooms by a factor around a point on the screen, the way Ctrl+wheel does.
  zoom: (factor: number, clientX: number, clientY: number) => void;
  stop: () => void;
}

// The space the camera leaves around the components it frames, in board units, and how far it may zoom in.
const cameraMargin = 40;
const cameraMaxScale = 2;

// How far a person may zoom out and in, as a factor of where the camera puts the board.
const zoomLeast = 0.1;
const zoomMost = 5;

// The largest canvas painted, along a side and in all, since a bigger one is slow or fails to draw at all.
const canvasMostSide = 16384;
const canvasMostPixels = 32 * 1024 * 1024;

// The space a line leaves between its end and the outline of the component it is anchored on, as Excalidraw does.
const lineGap = 8;

// The space between a step action's view and the component it shows beside, and between views on the same side.
const actionGap = 16;

// How long a component takes to slide to the place a state moves it to, the same as the camera's own move.
const tweenTime = 500;

// The space between the dots of a flowing line and their size, in board units.
const flowGap = 36;
const flowDot = 3.5;

// The dashes and gaps of a dashed line, in board units.
const dashPattern = [12, 8];

// How much of a slide is still to go at a time, eased in and out, from 1 when it starts to 0 when it ends.
function tweenLeft(tween: { start: number } | null, now: number): number {
  const done = tween ? Math.min(1, (now - tween.start) / tweenTime) : 1;

  return 1 - (done < 0.5 ? 2 * done * done : 1 - Math.pow(-2 * done + 2, 2) / 2);
}

const paintings = new WeakMap<HTMLCanvasElement, Painting>();

export function draw(
  frame: HTMLElement,
  canvas: HTMLCanvasElement,
  width: number,
  height: number,
  json: string,
  linesJson: string,
  strokesJson: string,
  view: string,
  tool: string | null,
  createJson: string | null,
  colour: string | null,
  selection: string[],
  shortcuts: string[],
  editor: Editor | null,
): void {
  const painting = paintings.get(canvas) ?? start(frame, canvas);
  const step = JSON.parse(view) as StepView;
  const zoomed = painting.view.zoom !== 1;
  const stepped = step.state !== painting.step.state;
  // Where each component shows right now, part way through a slide or not, which a new slide starts from.
  const now = performance.now();
  const togo = tweenLeft(painting.tween, now);
  const seen = new Map([...painting.places].map(([id, [x, y]]) => {
    const [dx, dy] = painting.tween?.deltas.get(id) ?? [0, 0];
    return [id, [x + dx * togo, y + dy * togo] as [number, number]];
  }));
  const sliding = new Set([...painting.step.moved, ...step.moved, ...(painting.tween?.deltas.keys() ?? [])]);

  // A drag moved boxes ahead of the board; now the board has drawn them where they belong.
  for (const element of frame.querySelectorAll<HTMLElement>(".av-component")) element.style.translate = "";

  // A resize changed a box ahead of the board too. The board replaced its style if it took the new size; if the mark
  // the resize left is still there, the board kept the old size, so the box goes back to it.
  for (const element of frame.querySelectorAll<HTMLElement>(".av-component[data-resized-from]")) {
    if (element.style.getPropertyValue("--av-resized")) element.style.cssText = element.dataset.resizedFrom ?? "";
    delete element.dataset.resizedFrom;
  }

  // A component a state moves, or stops moving, slides from where it showed to where the board now places it, and a drag
  // or an edit that moves anything else jumps. A slide under way carries on while nothing it moves was placed anew.
  const places = new Map([...frame.querySelectorAll<HTMLElement>(".av-component[data-id]:not(.av-label):not(.av-action)")].map((element) => [element.dataset.id ?? "", [element.offsetLeft, element.offsetTop] as [number, number]]));
  const replaced = [...sliding].some((id) => painting.places.get(id)?.join() !== places.get(id)?.join());
  const deltas = new Map([...sliding].flatMap((id) => {
    const from = seen.get(id);
    const to = places.get(id);
    return from && to && Math.hypot(from[0] - to[0], from[1] - to[1]) > 0.5 ? [[id, [from[0] - to[0], from[1] - to[1]] as [number, number]]] : [];
  }));
  const still = matchMedia("(prefers-reduced-motion: reduce)").matches;
  const tween = !replaced ? painting.tween : deltas.size > 0 && !still ? { deltas, start: now } : null;

  painting.places = places;
  painting.tween = tween;

  // A line whose end a state retargets, or stops retargeting, slides that end from where it showed to its new anchor. A
  // drag or an edit that moves the end of any other line jumps.
  const lines = JSON.parse(linesJson) as LineShape[];
  const endKey = (end: LineEnd): string => end.id ?? `${end.x},${end.y}`;
  const ends = new Map(lines.flatMap((line) => {
    const before = painting.lines.find((each) => each.id === line.id);
    const shown = painting.drawn.get(line.id);
    return before && shown && (before.retargeted || line.retargeted) && endKey(before.to) !== endKey(line.to) ? [[line.id, [shown.endX, shown.endY] as [number, number]]] : [];
  }));

  painting.retween = ends.size > 0 && !still ? { ends, start: now } : painting.retween;

  // A scale of 0 never matches, so the first fit after new shapes always paints.
  Object.assign(painting, {
    width,
    height,
    shapes: JSON.parse(json) as Shape[],
    lines,
    strokes: JSON.parse(strokesJson) as StrokeShape[],
    step,
    scale: 0,
    // Another state moves the camera there, and takes away the person's own pan and zoom.
    view: stepped ? { x: 0, y: 0, zoom: 1 } : painting.view,
    tool,
    selection,
    shortcuts,
    offset: null,
    labels: new Map([...frame.querySelectorAll<HTMLElement>(".av-label[data-id]")].map((label) => [label.dataset.id ?? "", label])),
    create: createJson ? (JSON.parse(createJson) as { outline: Outline; width: number; height: number; path?: string | null }) : null,
    colour,
    preview: null,
    linking: null,
    drawing: null,
    editing: null,
    boxing: null,
    resizing: null,
    editor,
  });
  fit(painting);
  slide(painting);

  if (stepped && zoomed) void editor?.invokeMethodAsync("Zoomed", 1);
}

// Zooms to a factor of where the camera puts the board, around the middle of the frame. A zoom of 1 takes the person's
// pan away too, so the board is back where the camera puts it.
export function zoomTo(canvas: HTMLCanvasElement, zoom: number): void {
  const painting = paintings.get(canvas);
  const box = painting?.frame.getBoundingClientRect();

  if (!painting || !box) return;

  if (zoom === 1) painting.view = { x: 0, y: 0, zoom: 1 };

  painting.zoom(zoom / painting.view.zoom, box.left + box.width / 2, box.top + box.height / 2);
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
    strokes: [],
    step: { area: null, focus: null, emphasized: [], moved: [], state: null, parts: [] },
    scale: 0,
    placed: false,
    tool: null,
    selection: [],
    shortcuts: [],
    offset: null,
    labels: new Map(),
    create: null,
    colour: null,
    preview: null,
    linking: null,
    drawing: null,
    drawn: new Map(),
    editing: null,
    boxing: null,
    resizing: null,
    places: new Map(),
    tween: null,
    retween: null,
    tweenFrame: 0,
    flowCanvas: canvas.parentElement?.querySelector<HTMLCanvasElement>("canvas.av-flow") ?? null,
    flows: [],
    flowFrame: 0,
    density: 1,
    view: { x: 0, y: 0, zoom: 1 },
    sharpen: 0,
    editor: null,
    // The point under the pointer stays under it: the board's place moves toward the pointer as much as it zooms.
    zoom: (factor, clientX, clientY) => {
      const before = painting.view;
      const zoom = Math.min(zoomMost, Math.max(zoomLeast, before.zoom * factor));
      const box = frame.getBoundingClientRect();
      const across = clientX - box.left - frame.clientLeft;
      const down = clientY - box.top - frame.clientTop;

      painting.view = { x: across - (across - before.x) * (zoom / before.zoom), y: down - (down - before.y) * (zoom / before.zoom), zoom };
      fit(painting, true);
      void painting.editor?.invokeMethodAsync("Zoomed", zoom);
    },
    stop: () => {},
  };

  // Where a point on the screen is on the board: the board's box on screen already includes the camera's move and zoom.
  const toBoard = (clientX: number, clientY: number): [number, number] => {
    const box = canvas.parentElement?.getBoundingClientRect();
    const scale = painting.scale || 1;

    return [(clientX - (box?.left ?? 0)) / scale, (clientY - (box?.top ?? 0)) / scale];
  };

  // The component under a point on the screen, not counting line labels and step action views.
  const componentAt = (clientX: number, clientY: number): string | null => {
    const element = document.elementFromPoint(clientX, clientY)?.closest<HTMLElement>(".av-component[data-id]:not(.av-label):not(.av-action)");

    return element && frame.contains(element) ? (element.dataset.id ?? null) : null;
  };

  const select = (ids: string[]): void => {
    painting.selection = ids;
    paint(painting);
    void painting.editor?.invokeMethodAsync("Select", ids);
  };

  const stopDisplay = watchDisplay(() => paint(painting));
  const stopFit = watchFit(frame, () => fit(painting));

  // Clicks listen first of all, since they only report and never take a press from panning or a tool.
  const stopClick = watchClick(frame, {
    clicked: (id, part) => void painting.editor?.invokeMethodAsync("Clicked", id, part),
  });

  // Panning listens before everything else, so a press that pans isn't also a tool's.
  const stopPan = watchPan(frame, {
    looking: () => painting.tool === null,
    pan: (dx, dy) => {
      painting.view = { ...painting.view, x: painting.view.x + dx, y: painting.view.y + dy };
      fit(painting, true);
    },
    zoom: (factor, clientX, clientY) => painting.zoom(factor, clientX, clientY),
  });

  // Editing listens next, so a press that stops editing is seen before lines and the select tool act on it.
  const stopEdit = watchEdit(frame, {
    canEdit: () => painting.tool === "select",
    edit: (id) => void painting.editor?.invokeMethodAsync("Edit", id),
  });

  // Lines listen before the select tool, so a press on a line is the line's, and anything else is left to selecting.
  const stopLines = watchLines(frame, {
    canEdit: () => painting.tool === "select",
    toBoard,
    componentAt,
    lines: () => painting.drawn,
    selection: () => painting.selection,
    select,
    preview: (edit) => {
      painting.editing = edit;
      paint(painting);
    },
    reanchored: (id, { from, to, via, curve }) => {
      if (curve) void painting.editor?.invokeMethodAsync("Recurved", id, from.id, from.x, from.y, to.id, to.x, to.y, curve.flatMap((point) => [point.x, point.y]));

      if (!curve) void painting.editor?.invokeMethodAsync("Reanchored", id, from.id, from.x, from.y, to.id, to.x, to.y, via?.x ?? null, via?.y ?? null);
    },
  });
  // Resizing listens before the select tool too, so a press on a corner handle doesn't also move the box.
  const stopResize = watchResize(frame, {
    canResize: () => painting.tool === "select",
    toBoard,
    resizing: (id, box) => {
      painting.resizing = { id, box };
      paint(painting);
    },
    resized: (id, box) => void painting.editor?.invokeMethodAsync("Resized", id, box.x, box.y, box.width, box.height),
  });
  const stopSelect = watchSelect(frame, {
    canSelect: () => painting.tool === "select",
    scale: () => painting.scale || 1,
    toBoard,
    selection: () => painting.selection,
    select,
    moving: (ids, dx, dy) => {
      painting.offset = { ids: new Set(ids), dx, dy };
      paint(painting);
    },
    moved: (ids, dx, dy) => void painting.editor?.invokeMethodAsync("Moved", ids, dx, dy),
    boxing: (box) => {
      painting.boxing = box;
      paint(painting);
    },
    // Boxes count by their whole box, lines by where their two ends were drawn.
    inside: (box) => {
      const holds = (x: number, y: number): boolean => x >= box.x && y >= box.y && x <= box.x + box.width && y <= box.y + box.height;
      const boxes = [...frame.querySelectorAll<HTMLElement>(".av-component[data-id]:not(.av-label):not(.av-action)")]
        .filter((element) => holds(element.offsetLeft, element.offsetTop) && holds(element.offsetLeft + element.offsetWidth, element.offsetTop + element.offsetHeight));
      const lines = [...painting.drawn].filter(([, line]) => holds(line.startX, line.startY) && holds(line.endX, line.endY));

      return [...boxes.map((element) => element.dataset.id ?? ""), ...lines.map(([id]) => id)];
    },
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
    componentAt,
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
  const stopDraw = watchDraw(frame, {
    canDraw: () => painting.tool === "draw",
    toBoard,
    preview: (points) => {
      painting.drawing = points;
      paint(painting);
    },
    // A long stroke is bigger than one Blazor message may be, so its points go as a stream of bytes.
    drew: (points) => void painting.editor?.invokeMethodAsync("Drew", DotNet.createJSStreamReference(new Float32Array(points.flatMap((point) => [point.x, point.y, point.pressure ?? -1])))),
  });
  const stopKeys = watchKeys(frame, {
    canKey: () => painting.tool !== null,
    shortcuts: () => painting.shortcuts,
    busy: () => painting.preview !== null || painting.linking !== null || painting.drawing !== null || painting.editing !== null || painting.boxing !== null || painting.resizing !== null,
    selection: () => painting.selection,
    shortcut: (key) => void painting.editor?.invokeMethodAsync("Shortcut", key),
    clear: () => select([]),
    delete: () => void painting.editor?.invokeMethodAsync("Delete"),
    duplicate: () => void painting.editor?.invokeMethodAsync("Duplicate"),
    copy: () => void painting.editor?.invokeMethodAsync("Copy"),
    cut: () => void painting.editor?.invokeMethodAsync("Cut"),
    paste: () => void painting.editor?.invokeMethodAsync("Paste"),
    undo: () => void painting.editor?.invokeMethodAsync("Undo"),
    redo: () => void painting.editor?.invokeMethodAsync("Redo"),
  });

  painting.stop = () => {
    stopDisplay();
    stopFit();
    stopClick();
    stopPan();
    clearTimeout(painting.sharpen);
    cancelAnimationFrame(painting.tweenFrame);
    cancelAnimationFrame(painting.flowFrame);
    stopEdit();
    stopLines();
    stopResize();
    stopSelect();
    stopCreate();
    stopConnect();
    stopDraw();
    stopKeys();
  };
  paintings.set(canvas, painting);

  return painting;
}

// Paints each frame of a slide, of components or of retargeted line ends, until both are done, then once more with
// everything at its place.
function slide(painting: Painting): void {
  cancelAnimationFrame(painting.tweenFrame);

  const next = (): void => {
    const now = performance.now();
    const tween = painting.tween;

    if (!tween && !painting.retween) return;

    if (painting.retween && now - painting.retween.start >= tweenTime) painting.retween = null;

    if (tween && now - tween.start >= tweenTime) {
      painting.tween = null;

      for (const id of tween.deltas.keys()) {
        for (const element of painting.frame.querySelectorAll<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label), .av-action[data-anchor="${CSS.escape(id)}"]`)) element.style.translate = "";
      }
    }

    paint(painting);

    if (painting.tween || painting.retween) painting.tweenFrame = requestAnimationFrame(next);
  };

  painting.tweenFrame = requestAnimationFrame(next);
}

// The frame takes the height of the whole board shrunk to the frame's width, never past its own size, since a
// transform doesn't change how much room an element takes on the page. Without a camera area the board fills it that
// way; with one, the board moves and zooms so the area sits in the middle of the frame. A board that fills keeps the
// frame's own height instead, and the whole board sits in the middle of it. The person's own pan and zoom go on top, and
// when they move the board it jumps there instead of animating.
function fit(painting: Painting, jump = false): void {
  const board = painting.canvas.parentElement;
  const frameWidth = painting.frame.clientWidth;
  const filling = painting.frame.closest(".av-filling") !== null;
  const fitted = Math.min(1, frameWidth / painting.width);
  const frameHeight = filling ? painting.frame.clientHeight : painting.height * fitted;

  if (!board || frameWidth === 0 || frameHeight === 0) return;

  const whole = filling ? Math.min(fitted, frameHeight / painting.height) : fitted;
  // The camera's parts are measured where the views draw them and joined to the area around everything else.
  const boxes = [
    ...(painting.step.area ? [painting.step.area] : []),
    ...(painting.step.parts ?? []).map((part) => partBox(board, part.id, part.parts) ?? part.fallback),
  ];
  const area = boxes.length === 0 ? null : (() => {
    const left = Math.min(...boxes.map((each) => each.x));
    const top = Math.min(...boxes.map((each) => each.y));

    return { x: left, y: top, width: Math.max(...boxes.map((each) => each.x + each.width)) - left, height: Math.max(...boxes.map((each) => each.y + each.height)) - top };
  })();
  const framed = area && {
    x: area.x - cameraMargin,
    y: area.y - cameraMargin,
    width: area.width + cameraMargin * 2,
    height: area.height + cameraMargin * 2,
  };
  const camera = framed ? Math.min(frameWidth / framed.width, frameHeight / framed.height, cameraMaxScale) : whole;
  const view = painting.view;
  const scale = camera * view.zoom;
  const left = filling ? (frameWidth - painting.width * whole) / 2 : 0;
  const top = filling ? (frameHeight - painting.height * whole) / 2 : 0;
  const x = view.x + view.zoom * (framed ? frameWidth / 2 - (framed.x + framed.width / 2) * camera : left);
  const y = view.y + view.zoom * (framed ? frameHeight / 2 - (framed.y + framed.height / 2) * camera : top);

  // The first placing jumps straight there; after that the board's transition animates each move.
  if (!painting.placed || jump) board.style.transition = "none";
  board.style.transform = `translate(${x}px, ${y}px) scale(${scale})`;
  if (!filling) painting.frame.style.height = `${frameHeight}px`;
  if (!painting.placed || jump) void board.offsetWidth;
  board.style.transition = "";
  painting.placed = true;

  if (scale === painting.scale) return;

  painting.scale = scale;
  clearTimeout(painting.sharpen);

  // Each paint makes the canvas again at the new size, so while a person zooms it waits for a pause, and the browser
  // stretches the last paint until then.
  if (jump) painting.sharpen = setTimeout(() => paint(painting), 150);

  if (!jump) paint(painting);
}

function paint(painting: Painting): void {
  const canvas = painting.canvas;
  const context = canvas.getContext("2d");

  if (!context || painting.scale === 0) return;

  // The canvas gets one pixel per screen pixel at the board's scale and draws scaled, so lines stay sharp at any
  // density and any fit, up to the largest canvas painted. Setting its size also clears it.
  const density = Math.min((devicePixelRatio || 1) * painting.scale, canvasMostSide / Math.max(painting.width, painting.height), Math.sqrt(canvasMostPixels / (painting.width * painting.height)));
  canvas.width = Math.round(painting.width * density);
  canvas.height = Math.round(painting.height * density);
  context.setTransform(density, 0, 0, density, 0, 0);
  painting.density = density;

  const ink = getComputedStyle(canvas).getPropertyValue("--av-ink").trim() || "#1e1e1e";
  const board = rough.canvas(canvas);

  const focus = painting.step.focus ? new Set(painting.step.focus) : null;
  const emphasized = new Set(painting.step.emphasized);
  const accent = getComputedStyle(canvas).getPropertyValue("--av-accent").trim() || ink;
  // Each palette colour is looked up once a paint, so a switch to dark mode shows on the next one.
  const colours = new Map<string, string>();
  const colourOf = (name: string | null): string => {
    if (!name) return ink;

    const found = colours.get(name) ?? (getComputedStyle(canvas).getPropertyValue(`--av-palette-${name}`).trim() || ink);
    colours.set(name, found);
    return found;
  };
  const offset = painting.offset;
  const resizing = painting.resizing;
  const tween = painting.tween;
  const togo = tweenLeft(tween, performance.now());
  // A component is drawn where a drag has taken it so far, and where a slide has taken it so far.
  const shifted = (id: string | null, x: number, y: number): [number, number] => {
    const [tweenX, tweenY] = id !== null ? (tween?.deltas.get(id) ?? [0, 0]) : [0, 0];
    const dragged = offset !== null && id !== null && offset.ids.has(id);

    return [x + tweenX * togo + (dragged ? offset.dx : 0), y + tweenY * togo + (dragged ? offset.dy : 0)];
  };
  const boardElement = canvas.parentElement;
  const shiftedEnd = (end: LineEnd): LineEnd => {
    // An end on a box being resized heads from the middle of its new box.
    if (resizing && end.id === resizing.id) return { ...end, x: resizing.box.x + resizing.box.width / 2, y: resizing.box.y + resizing.box.height / 2, box: resizing.box };

    // An end on a part the view marks heads from the middle of the part and is cut at its box.
    const part = partBox(boardElement, end.id, end.parts);
    const own = part ? { ...end, x: part.x + part.width / 2, y: part.y + part.height / 2, box: part, outline: "Rectangle" as Outline } : end;
    const [x, y] = shifted(own.id, own.x, own.y);
    const [boxX, boxY] = own.box ? shifted(own.id, own.box.x, own.box.y) : [0, 0];

    return { ...own, x, y, box: own.box ? { ...own.box, x: boxX, y: boxY } : null };
  };

  // A step action's view takes the size its content needs, so it is placed here once it can be measured: beside its
  // component, or the part of it the view marks, after any earlier view on the same side.
  const stacked = new Map<string, number>();

  for (const element of boardElement?.querySelectorAll<HTMLElement>(".av-action[data-anchor][data-side]") ?? []) {
    const component = boardElement?.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(element.dataset.anchor ?? "")}"]:not(.av-label):not(.av-action)`);
    const parts = element.dataset.parts ? (JSON.parse(element.dataset.parts) as string[]) : null;
    const part = partBox(boardElement, element.dataset.anchor ?? null, parts);
    const anchor = part ?? (component ? { x: component.offsetLeft, y: component.offsetTop, width: component.offsetWidth, height: component.offsetHeight } : null);
    const side = element.dataset.side;
    const key = `${element.dataset.anchor} ${part ? (element.dataset.parts ?? "") : ""} ${side}`;
    const before = stacked.get(key) ?? 0;

    if (!anchor) continue;

    const across = side === "Right" ? anchor.x + anchor.width + actionGap : side === "Left" ? anchor.x - element.offsetWidth - actionGap : anchor.x + before;
    const down = side === "Above" ? anchor.y - element.offsetHeight - actionGap : side === "Below" ? anchor.y + anchor.height + actionGap : anchor.y + before;

    element.style.left = `${across}px`;
    element.style.top = `${down}px`;
    stacked.set(key, before + (side === "Right" || side === "Left" ? element.offsetHeight : element.offsetWidth) + actionGap);
  }

  // While components slide, their boxes and the views of step actions anchored on them slide with them.
  for (const id of tween?.deltas.keys() ?? []) {
    const [dx, dy] = shifted(id, 0, 0);

    for (const element of boardElement?.querySelectorAll<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label), .av-action[data-anchor="${CSS.escape(id)}"]`) ?? []) element.style.translate = `${dx}px ${dy}px`;
  }

  // While components are dragged, what hangs off them follows: the views of step actions anchored on them.
  for (const element of boardElement?.querySelectorAll<HTMLElement>(".av-action[data-anchor]") ?? []) {
    const moving = offset !== null && offset.ids.has(element.dataset.anchor ?? "");

    if (moving) element.style.translate = `${offset.dx}px ${offset.dy}px`;
  }

  // Sketches one outline in a box, with Excalidraw's rounded rectangles, or along a Path outline's own path stretched to it.
  const sketch = (outline: Outline, x: number, y: number, width: number, height: number, options: { seed: number; stroke: string; strokeWidth: number; roughness: number; preserveVertices: boolean }, path?: string | null): void => {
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

    const traced = outline === "Path" && path ? scalePath(path, { x, y, width, height }) : null;

    if (traced) board.path(traced, options);
  };

  // A freehand stroke, filled the way perfect-freehand outlines it: thicker and thinner with a pen's pressure, or with
  // the drawing's speed where there was no pen.
  const paintStroke = (points: StrokePoint[], dx: number, dy: number, colour: string): void => {
    const pen = points.every((point) => point.pressure !== null);
    const outline = getStroke(points.map((point) => [point.x + dx, point.y + dy, point.pressure ?? 0.5]), { size: 6, thinning: 0.6, smoothing: 0.5, streamline: 0.5, simulatePressure: !pen });
    const first = outline[0];

    if (!first) return;

    context.beginPath();
    context.moveTo(first[0] ?? 0, first[1] ?? 0);

    for (const [x, y] of outline.slice(1)) context.lineTo(x ?? 0, y ?? 0);

    context.closePath();
    context.fillStyle = colour;
    context.fill();
  };

  for (const stroke of painting.strokes) {
    context.globalAlpha = stroke.faded ? 0.25 : 1;

    const [dx, dy] = shifted(stroke.id, 0, 0);
    paintStroke(stroke.points, dx, dy, emphasized.has(stroke.id) ? accent : colourOf(stroke.colour));
  }

  if (painting.drawing) {
    context.globalAlpha = 1;
    paintStroke(painting.drawing, 0, 0, colourOf(painting.colour));
  }

  for (const shape of painting.shapes) {
    context.globalAlpha = focus && !focus.has(shape.id) ? 0.25 : 1;

    // An emphasized outline keeps its seed, so it wobbles the same way, only in the accent colour and thicker.
    const stands = emphasized.has(shape.id);
    const [x, y] = shifted(shape.id, shape.x, shape.y);
    const box = resizing?.id === shape.id ? resizing.box : { x, y, width: shape.width, height: shape.height };
    sketch(shape.outline, box.x, box.y, box.width, box.height, { seed: seedOf(shape.id), stroke: stands ? accent : colourOf(shape.colour), strokeWidth: stands ? 3 : 2, roughness: 1, preserveVertices: true }, shape.path);
  }

  // The box being dragged out with the create tool, in the outline of what it will create; a component without an
  // outline shows as a dashed box.
  const preview = painting.preview;
  const making = painting.create;

  if (preview && making) {
    context.globalAlpha = 0.7;
    sketch(making.outline, preview.x, preview.y, preview.width, preview.height, { seed: 1, stroke: colourOf(painting.colour), strokeWidth: 2, roughness: 1, preserveVertices: true }, making.path);
  }

  if (preview && making?.outline === "None") {
    context.strokeStyle = accent;
    context.setLineDash([6, 4]);
    context.strokeRect(preview.x, preview.y, preview.width, preview.height);
    context.setLineDash([]);
  }

  // The box and outline of a component on the board, from its view's box, for a line end that is on it.
  const boxOf = (id: string | null): { box: Box; outline: Outline; path: string | null } | null => {
    const element = id ? boardElement?.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label):not(.av-action)`) : null;
    const shape = painting.shapes.find((each) => each.id === id);

    return element ? { box: { x: element.offsetLeft, y: element.offsetTop, width: element.offsetWidth, height: element.offsetHeight }, outline: shape?.outline ?? "Rectangle", path: shape?.path ?? null } : null;
  };

  // A line end from an anchor being dragged: on a component it heads from the component's middle, at a place it is the place.
  const endOf = (end: ConnectEnd): LineEnd => {
    const found = boxOf(end.id);

    return found
      ? { x: found.box.x + found.box.width / 2, y: found.box.y + found.box.height / 2, box: found.box, outline: found.outline, id: end.id, path: found.path }
      : { x: end.x, y: end.y, box: null, outline: null, id: null };
  };
  const anchorOf = (end: LineEnd): ConnectEnd => ({ id: end.id, x: end.x, y: end.y });
  const editing = painting.editing;
  const retween = painting.retween;
  const retweenLeft = tweenLeft(retween, performance.now());
  const flows: Flowing[] = [];

  painting.drawn = new Map();

  for (const line of painting.lines) {
    context.globalAlpha = line.faded ? 0.25 : 1;

    const stands = emphasized.has(line.id);
    const colour = stands ? accent : colourOf(line.colour);
    const options = { seed: seedOf(line.id), stroke: colour, strokeWidth: stands ? 3 : 2, roughness: 1, preserveVertices: true };
    // A dashed line draws one stroke instead of rough's two, so the dashes stay clean; its heads stay solid.
    const lineOptions = line.dashed ? { ...options, strokeLineDash: dashPattern, disableMultiStroke: true } : options;
    const edited = editing?.id === line.id ? editing : null;
    const from = edited ? endOf(edited.from) : shiftedEnd(line.from);
    const to = edited ? endOf(edited.to) : shiftedEnd(line.to);
    const via = edited ? edited.via : line.via;
    const curve = edited ? edited.curve : line.curve;
    const bends = curve ?? (via ? [via] : []);
    const first = bends[0];
    const last = bends[bends.length - 1];

    // An end on a component is cut where the line leaves that component's outline, heading toward the first or last
    // point it passes through if there is one, then pulled back by the gap along the way the line leaves it.
    const [x1, y1] = from.box ? edgePoint(from.box, from.outline ?? "Rectangle", first?.x ?? to.x, first?.y ?? to.y, from.path) : [from.x, from.y];
    const [x2, y2] = to.box ? edgePoint(to.box, to.outline ?? "Rectangle", last?.x ?? from.x, last?.y ?? from.y, to.path) : [to.x, to.y];
    const [awayX, awayY] = first ? [first.x - x1, first.y - y1] : [x2 - x1, y2 - y1];
    const [intoX, intoY] = last ? [x2 - last.x, y2 - last.y] : [x2 - x1, y2 - y1];
    const away = Math.hypot(awayX, awayY);
    const into = Math.hypot(intoX, intoY);
    const startGap = from.box ? lineGap : 0;
    const endGap = to.box ? lineGap : 0;
    const room = first ? away > startGap && into > endGap : away > startGap + endGap;
    const startUx = room ? awayX / away : 0;
    const startUy = room ? awayY / away : 0;
    const startX = x1 + startUx * startGap;
    const startY = y1 + startUy * startGap;
    // A retargeted end sliding to its new anchor shows part way from where it was, and its head turns to match.
    const back = edited ? undefined : retween?.ends.get(line.id);
    const settledX = x2 - (room ? intoX / into : 0) * endGap;
    const settledY = y2 - (room ? intoY / into : 0) * endGap;
    const endX = back ? settledX + (back[0] - settledX) * retweenLeft : settledX;
    const endY = back ? settledY + (back[1] - settledY) * retweenLeft : settledY;
    const headX = endX - (last?.x ?? startX);
    const headY = endY - (last?.y ?? startY);
    const head = Math.hypot(headX, headY);
    const endUx = room && head > 0 ? headX / head : 0;
    const endUy = room && head > 0 ? headY / head : 0;
    const middle = bends[middleOf(bends)];
    const middleX = middle?.x ?? (startX + endX) / 2;
    const middleY = middle?.y ?? (startY + endY) / 2;
    const path = [{ x: startX, y: startY }, ...bends, { x: endX, y: endY }];
    const label = painting.labels.get(line.id);

    // The label sits in the middle of the line: on its bend, or halfway along the part that shows.
    if (label) {
      label.style.left = `${middleX - label.offsetWidth / 2}px`;
      label.style.top = `${middleY - label.offsetHeight / 2}px`;
      label.style.visibility = "visible";
    }

    painting.drawn.set(line.id, { startX, startY, endX, endY, middleX, middleY, from: anchorOf(line.from), to: anchorOf(line.to), via: line.via, curve: line.curve, path, editable: line.editable });

    // Components that touch or overlap leave no room for a line between them.
    if (!room) continue;

    // The line is cut where its label's words sit, so they float with nothing behind them. The label's box is the size
    // the app gave it, so the cut follows what the view put inside it instead.
    const words = label?.firstElementChild instanceof HTMLElement ? label.firstElementChild : null;
    const hole = words ? { x: middleX - words.offsetWidth / 2, y: middleY - words.offsetHeight / 2, width: words.offsetWidth, height: words.offsetHeight } : null;

    context.save();

    if (hole) {
      context.beginPath();
      context.rect(-1e5, -1e5, 2e5, 2e5);
      context.rect(hole.x, hole.y, hole.width, hole.height);
      context.clip("evenodd");
    }

    if (bends.length > 0) board.curve(path.map((point): [number, number] => [point.x, point.y]), lineOptions);

    if (bends.length === 0) board.line(startX, startY, endX, endY, lineOptions);

    context.restore();

    if (line.flow) flows.push({ path, hole, colour, alpha: line.faded ? 0.25 : 1, forward: line.flow.forward, speed: line.flow.speed });

    if (line.heads === "End" || line.heads === "Both") board.linearPath(arrowhead(endX, endY, endUx, endUy), options);

    if (line.heads === "Start" || line.heads === "Both") board.linearPath(arrowhead(startX, startY, -startUx, -startUy), options);
  }

  painting.flows = flows;
  flow(painting);

  // The line being drawn with the connect tool. An end on a component heads from its middle and is cut at its outline,
  // like a finished line, and each component it will attach to gets a dashed accent box.
  const linking = painting.linking;

  if (linking) {
    const start = boxOf(linking.from.id);
    const finish = boxOf(linking.to.id);
    const fromX = start ? start.box.x + start.box.width / 2 : linking.from.x;
    const fromY = start ? start.box.y + start.box.height / 2 : linking.from.y;
    const toX = finish ? finish.box.x + finish.box.width / 2 : linking.to.x;
    const toY = finish ? finish.box.y + finish.box.height / 2 : linking.to.y;
    const [x1, y1] = start ? edgePoint(start.box, start.outline, toX, toY, start.path) : [fromX, fromY];
    const [x2, y2] = finish ? edgePoint(finish.box, finish.outline, fromX, fromY, finish.path) : [toX, toY];
    const length = Math.hypot(x2 - x1, y2 - y1);
    const startGap = start ? lineGap : 0;
    const endGap = finish ? lineGap : 0;
    const options = { seed: 2, stroke: colourOf(painting.colour), strokeWidth: 2, roughness: 1, preserveVertices: true };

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

  // A dashed accent box around each selected component, and around a component an end being dragged will attach to.
  // While something is being edited, no selection marks show, so only what is typed into is left.
  const typing = boardElement?.querySelector(".av-editing") != null;
  const selected = new Set(typing ? [] : painting.selection);
  const attaching = [editing?.from.id, editing?.to.id].map((id) => boxOf(id ?? null)).filter((found) => found !== null);
  context.globalAlpha = 1;
  context.strokeStyle = accent;
  context.lineWidth = 1.5;
  context.setLineDash([6, 4]);

  for (const element of boardElement?.querySelectorAll<HTMLElement>(".av-component[data-id]:not(.av-label)") ?? []) {
    const id = element.dataset.id ?? "";

    if (!selected.has(id)) continue;

    const [x, y] = shifted(id, element.offsetLeft, element.offsetTop);
    context.strokeRect(x - 6, y - 6, element.offsetWidth + 12, element.offsetHeight + 12);
  }

  for (const found of attaching) context.strokeRect(found.box.x - 6, found.box.y - 6, found.box.width + 12, found.box.height + 12);

  if (painting.boxing) context.strokeRect(painting.boxing.x, painting.boxing.y, painting.boxing.width, painting.boxing.height);

  context.setLineDash([]);

  // A selected line shows a round handle at each end, drawn here, and one in its middle that bends it, when the line can
  // be changed. The middle one is a page element above the labels, since the label sits on the middle of the line.
  const handles = boardElement?.querySelector<HTMLElement>(".av-handles");
  context.fillStyle = getComputedStyle(canvas).getPropertyValue("--av-paper").trim() || "#ffffff";
  handles?.replaceChildren();

  for (const [id, line] of painting.drawn) {
    if (!selected.has(id)) continue;

    const middle = line.editable ? document.createElement("div") : null;

    if (middle) {
      middle.className = "av-handle";
      middle.dataset.line = id;
      middle.style.left = `${line.middleX}px`;
      middle.style.top = `${line.middleY}px`;
      handles?.append(middle);
    }

    for (const [x, y] of [[line.startX, line.startY], [line.endX, line.endY]]) {
      context.beginPath();
      context.arc(x ?? 0, y ?? 0, 5, 0, Math.PI * 2);
      context.fill();
      context.stroke();
    }
  }

  // A single selected box that isn't a line or a stroke shows a square handle at each corner of its selection mark, which
  // resizes it. They are page elements like the middle handle, so they can be grabbed over the box's view.
  const only = selected.size === 1 && painting.tool === "select" ? [...selected][0] : undefined;
  const sized = only ? boardElement?.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(only)}"]:not(.av-label):not(.av-action):not(.av-stroke)`) : null;

  if (!only || !sized) return;

  const [left, top] = shifted(only, sized.offsetLeft - 6, sized.offsetTop - 6);
  const right = left + sized.offsetWidth + 12;
  const bottom = top + sized.offsetHeight + 12;

  for (const [corner, x, y] of [["nw", left, top], ["ne", right, top], ["sw", left, bottom], ["se", right, bottom]] as const) {
    const handle = document.createElement("div");
    handle.className = "av-resize";
    handle.dataset.id = only;
    handle.dataset.corner = corner;
    handle.style.left = `${x}px`;
    handle.style.top = `${y}px`;
    handles?.append(handle);
  }
}

// Keeps the dots of flowing lines moving on the flow canvas, one frame at a time, painting only them over the board,
// and clears them once nothing flows. A person who asked for reduced motion gets the dots standing still.
function flow(painting: Painting): void {
  const canvas = painting.flowCanvas;
  const context = canvas?.getContext("2d");

  cancelAnimationFrame(painting.flowFrame);

  if (!canvas || !context) return;

  const still = matchMedia("(prefers-reduced-motion: reduce)").matches;

  const next = (now: number): void => {
    const width = Math.round(painting.width * painting.density);
    const height = Math.round(painting.height * painting.density);

    // Setting a canvas's size clears it, so it is only set when the board's size or sharpness changed.
    if (canvas.width !== width || canvas.height !== height) {
      canvas.width = width;
      canvas.height = height;
    }

    context.setTransform(1, 0, 0, 1, 0, 0);
    context.clearRect(0, 0, canvas.width, canvas.height);
    context.setTransform(painting.density, 0, 0, painting.density, 0, 0);

    for (const line of painting.flows) {
      const along = pathSamples(line.path);
      const length = along[along.length - 1]?.distance ?? 0;
      const travelled = still ? 0 : ((now / 1000) * line.speed) % flowGap;

      context.save();
      context.globalAlpha = line.alpha;
      context.fillStyle = line.colour;

      if (line.hole) {
        context.beginPath();
        context.rect(-1e5, -1e5, 2e5, 2e5);
        context.rect(line.hole.x, line.hole.y, line.hole.width, line.hole.height);
        context.clip("evenodd");
      }

      context.beginPath();

      for (let distance = travelled; distance < length; distance += flowGap) {
        const [x, y] = pointAlong(along, line.forward ? distance : length - distance);
        context.moveTo(x + flowDot, y);
        context.arc(x, y, flowDot, 0, Math.PI * 2);
      }

      context.fill();
      context.restore();
    }

    if (painting.flows.length > 0 && !still) painting.flowFrame = requestAnimationFrame(next);
  };

  next(performance.now());
}

// Points along the smooth curve the canvas draws through a line's path, each with how far along the curve it is. The
// curve is the one rough draws: Catmull-Rom through each point, turned into Bezier segments.
function pathSamples(path: Bend[]): { x: number; y: number; distance: number }[] {
  const steps = path.length > 2 ? 16 : 1;
  const points = path.slice(0, -1).flatMap((p1, i) => {
    const p0 = path[i - 1] ?? p1;
    const p2 = path[i + 1] ?? p1;
    const p3 = path[i + 2] ?? p2;
    const c1 = { x: p1.x + (p2.x - p0.x) / 6, y: p1.y + (p2.y - p0.y) / 6 };
    const c2 = { x: p2.x - (p3.x - p1.x) / 6, y: p2.y - (p3.y - p1.y) / 6 };

    return Array.from({ length: steps }, (_, k) => {
      const t = k / steps;
      const u = 1 - t;
      return { x: u * u * u * p1.x + 3 * u * u * t * c1.x + 3 * u * t * t * c2.x + t * t * t * p2.x, y: u * u * u * p1.y + 3 * u * u * t * c1.y + 3 * u * t * t * c2.y + t * t * t * p2.y };
    });
  });
  const end = path[path.length - 1];
  const all = end ? [...points, end] : points;
  let distance = 0;

  return all.map((point, i) => {
    const before = all[i - 1];
    distance += before ? Math.hypot(point.x - before.x, point.y - before.y) : 0;
    return { x: point.x, y: point.y, distance };
  });
}

// The point a distance along sampled points, between the two samples it falls between.
function pointAlong(samples: { x: number; y: number; distance: number }[], distance: number): [number, number] {
  const after = samples.findIndex((sample) => sample.distance >= distance);
  const to = samples[after < 0 ? samples.length - 1 : after];
  const from = samples[Math.max(0, after - 1)];

  if (!to || !from) return [0, 0];

  const span = to.distance - from.distance;
  const t = span > 0 ? (distance - from.distance) / span : 0;

  return [from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t];
}
