import type { ConnectEnd } from "./connect";

// A point a line bends through.
export interface Bend {
  x: number;
  y: number;
}

// Where a line was last drawn: its visible ends, the middle where its bend handle sits, its two ends as anchors, a
// component id or a place, the point it bends through, if any, the points it curves through, if it has a curve, and
// every point it passes through from its visible start to its visible end.
export interface DrawnLine {
  startX: number;
  startY: number;
  endX: number;
  endY: number;
  middleX: number;
  middleY: number;
  from: ConnectEnd;
  to: ConnectEnd;
  via: Bend | null;
  curve: Bend[] | null;
  path: Bend[];
  editable: boolean;
}

// The new ends, bend and curve of a line being dragged.
export interface LineEdit {
  from: ConnectEnd;
  to: ConnectEnd;
  via: Bend | null;
  curve: Bend[] | null;
}

// Which point of a curve the middle handle sits on and moves: the middle one, or the one just before the middle when
// there is an even count.
export function middleOf(points: Bend[]): number {
  return Math.floor((points.length - 1) / 2);
}

export interface LineHandlers {
  // Whether the board's tool selects right now, which is when lines can be picked and dragged.
  canEdit(): boolean;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // The id of the component under a point on the screen, if any.
  componentAt(clientX: number, clientY: number): string | null;
  // Every line as it was last drawn, by id.
  lines(): Map<string, DrawnLine>;
  // The ids selected right now.
  selection(): string[];
  // Called when the selection changes.
  select(ids: string[]): void;
  // Called while dragging with the line's ends and bend so far, and with null when the drag ends.
  preview(edit: ({ id: string } & LineEdit) | null): void;
  // Called once when a drag ends with the line's new ends and bend.
  reanchored(id: string, edit: LineEdit): void;
}

// How close, in board units, a press has to be to a line, or to the handle at one of its ends, to pick it.
const reach = 8;
const handleReach = 12;

// How far a point is from the segment between two others.
function distanceToSegment(x: number, y: number, x1: number, y1: number, x2: number, y2: number): number {
  const length = (x2 - x1) ** 2 + (y2 - y1) ** 2;
  const t = length === 0 ? 0 : Math.max(0, Math.min(1, ((x - x1) * (x2 - x1) + (y - y1) * (y2 - y1)) / length));

  return Math.hypot(x - (x1 + t * (x2 - x1)), y - (y1 + t * (y2 - y1)));
}

// How far a point is from a drawn line, followed through each point it bends or curves through. A curve runs close to
// the straight runs between its points, which is near enough to pick it.
function distanceToLine(x: number, y: number, line: DrawnLine): number {
  return Math.min(...line.path.slice(1).map((point, i) => distanceToSegment(x, y, line.path[i]?.x ?? point.x, line.path[i]?.y ?? point.y, point.x, point.y)));
}

// With the select tool, a press on a line or its label selects the line, and dragging it moves the whole line, which
// lets go of the components it was attached to, as in Excalidraw. A selected line shows a handle at each end and one in
// its middle; dragging an end handle moves that end, which attaches to a component it is dropped on, and dragging the
// middle handle bends the line through the pointer. On a line that curves through a list of points, the middle handle
// moves only the point it sits on, and dragging the whole line moves every point. Presses that aren't on a line are left to the select tool, so this
// has to start listening before it. Returns a function that stops listening.
export function watchLines(frame: HTMLElement, handlers: LineHandlers): () => void {
  let drag: { pointer: number; id: string; end: "from" | "to" | "via" | null; line: DrawnLine; startX: number; startY: number; edit: LineEdit | null } | null = null;

  const down = (event: PointerEvent): void => {
    const target = event.target as Element | null;
    const onBox = target?.closest(".av-component:not(.av-label):not(.av-action)") ?? null;
    const label = target?.closest<HTMLElement>(".av-label[data-id]")?.dataset.id ?? null;
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    const lines = handlers.lines();
    const selected = handlers.selection();

    // A label being edited takes its own presses, for typing and selecting text.
    if (!handlers.canEdit() || target?.closest(".av-editing")) return;

    // A handle of a selected line comes first, then a label, then the line itself, unless the press is on a component.
    const handle = [...lines].map(([id, line]) => ({ id, line }))
      .filter(({ id, line }) => line.editable && selected.includes(id))
      .flatMap(({ id, line }) => [
        { id, line, end: "from" as const, distance: Math.hypot(x - line.startX, y - line.startY) },
        { id, line, end: "to" as const, distance: Math.hypot(x - line.endX, y - line.endY) },
        { id, line, end: "via" as const, distance: Math.hypot(x - line.middleX, y - line.middleY) },
      ])
      .filter((each) => each.distance <= handleReach)
      .sort((a, b) => a.distance - b.distance)[0];
    const near = onBox ? undefined : [...lines].find(([, line]) => distanceToLine(x, y, line) <= reach)?.[0];
    const id = handle?.id ?? label ?? near ?? null;
    const line = id ? lines.get(id) : undefined;

    if (!id || !line) return;

    // The press is the line's, so the select tool doesn't also act on it.
    event.stopImmediatePropagation();
    event.preventDefault();

    if (!selected.includes(id) || selected.length > 1) handlers.select(event.shiftKey ? [...selected, id] : [id]);

    if (!line.editable) return;

    drag = { pointer: event.pointerId, id, end: handle?.end ?? null, line, startX: x, startY: y, edit: null };
    frame.setPointerCapture(event.pointerId);
  };

  const move = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    const dx = x - drag.startX;
    const dy = y - drag.startY;
    const over = handlers.componentAt(event.clientX, event.clientY);
    const dropped: ConnectEnd = { id: over, x, y };
    const line = drag.line;

    // Dragging an end handle moves that end, onto a component under the pointer or to the pointer itself, and dragging the
    // middle handle bends the line through the pointer; the rest stays. Dragging the line moves both ends, which become
    // places where the line showed, as in Excalidraw, and its bend with them.
    const moving = drag.end === null;
    const from = drag.end === "from" ? dropped : moving ? { id: null, x: line.startX + dx, y: line.startY + dy } : line.from;
    const to = drag.end === "to" ? dropped : moving ? { id: null, x: line.endX + dx, y: line.endY + dy } : line.to;
    const bending = drag.end === "via";
    const via = bending && !line.curve ? { x, y } : moving && line.via ? { x: line.via.x + dx, y: line.via.y + dy } : line.via;
    const middle = line.curve ? middleOf(line.curve) : -1;
    const curve = line.curve?.map((point, i) => (bending && i === middle ? { x, y } : moving ? { x: point.x + dx, y: point.y + dy } : point)) ?? null;
    const attachedToItself = from.id !== null && from.id === to.id;

    drag.edit = attachedToItself ? drag.edit : { from, to, via, curve };

    if (drag.edit) handlers.preview({ id: drag.id, ...drag.edit });
  };

  const up = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    const finished = drag;
    drag = null;
    handlers.preview(null);

    if (finished.edit) handlers.reanchored(finished.id, finished.edit);
  };

  frame.addEventListener("pointerdown", down);
  frame.addEventListener("pointermove", move);
  frame.addEventListener("pointerup", up);
  frame.addEventListener("pointercancel", up);

  return () => {
    frame.removeEventListener("pointerdown", down);
    frame.removeEventListener("pointermove", move);
    frame.removeEventListener("pointerup", up);
    frame.removeEventListener("pointercancel", up);
  };
}
