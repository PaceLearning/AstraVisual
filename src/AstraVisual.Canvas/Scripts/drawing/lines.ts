import type { ConnectEnd } from "./connect";

// Where a line was last drawn: its visible ends, and its two ends as anchors, a component id or a place.
export interface DrawnLine {
  startX: number;
  startY: number;
  endX: number;
  endY: number;
  from: ConnectEnd;
  to: ConnectEnd;
  editable: boolean;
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
  // Called while dragging with the line's ends so far, and with null when the drag ends.
  preview(edit: { id: string; from: ConnectEnd; to: ConnectEnd } | null): void;
  // Called once when a drag ends with the line's new ends.
  reanchored(id: string, from: ConnectEnd, to: ConnectEnd): void;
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

// With the select tool, a press on a line or its label selects the line, and dragging it moves the whole line, which
// lets go of the components it was attached to, as in Excalidraw. A selected line shows a handle at each end; dragging
// a handle moves that end, which attaches to a component it is dropped on. Presses that aren't on a line are left to
// the select tool, so this has to start listening before it. Returns a function that stops listening.
export function watchLines(frame: HTMLElement, handlers: LineHandlers): () => void {
  let drag: { pointer: number; id: string; end: "from" | "to" | null; line: DrawnLine; startX: number; startY: number; edit: { from: ConnectEnd; to: ConnectEnd } | null } | null = null;

  const down = (event: PointerEvent): void => {
    const target = event.target as Element | null;
    const onBox = target?.closest(".av-component:not(.av-label):not(.av-action)") ?? null;
    const label = target?.closest<HTMLElement>(".av-label[data-id]")?.dataset.id ?? null;
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    const lines = handlers.lines();
    const selected = handlers.selection();

    if (!handlers.canEdit()) return;

    // A handle of a selected line comes first, then a label, then the line itself, unless the press is on a component.
    const handle = [...lines].map(([id, line]) => ({ id, line }))
      .filter(({ id, line }) => line.editable && selected.includes(id))
      .flatMap(({ id, line }) => [
        { id, line, end: "from" as const, distance: Math.hypot(x - line.startX, y - line.startY) },
        { id, line, end: "to" as const, distance: Math.hypot(x - line.endX, y - line.endY) },
      ])
      .filter((each) => each.distance <= handleReach)
      .sort((a, b) => a.distance - b.distance)[0];
    const near = onBox ? undefined : [...lines].find(([, line]) => distanceToSegment(x, y, line.startX, line.startY, line.endX, line.endY) <= reach)?.[0];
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

    // Dragging a handle moves that end, onto a component under the pointer or to the pointer itself; the other end stays.
    // Dragging the line moves both ends, which become places where the line showed, as in Excalidraw.
    const from = drag.end === "from" ? dropped : drag.end === "to" ? line.from : { id: null, x: line.startX + dx, y: line.startY + dy };
    const to = drag.end === "to" ? dropped : drag.end === "from" ? line.to : { id: null, x: line.endX + dx, y: line.endY + dy };
    const attachedToItself = from.id !== null && from.id === to.id;

    drag.edit = attachedToItself ? drag.edit : { from, to };

    if (drag.edit) handlers.preview({ id: drag.id, ...drag.edit });
  };

  const up = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    const finished = drag;
    drag = null;
    handlers.preview(null);

    if (finished.edit) handlers.reanchored(finished.id, finished.edit.from, finished.edit.to);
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
