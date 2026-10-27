import type { Box } from "./edges";

export interface SelectHandlers {
  // Whether the board's tool selects and moves right now.
  canSelect(): boolean;
  // How many screen pixels one board unit takes, so a drag can be turned into board units.
  scale(): number;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // The ids selected right now.
  selection(): string[];
  // Called when the selection changes.
  select(ids: string[]): void;
  // Called while dragging, with how far the selected components have moved so far, in board units.
  moving(ids: string[], dx: number, dy: number): void;
  // Called once when a drag ends, with how far the selected components moved, in board units.
  moved(ids: string[], dx: number, dy: number): void;
  // Called while a box is dragged out on empty board with the box so far, and with null when the drag ends.
  boxing(box: Box | null): void;
  // The ids of the components lying wholly inside a box on the board.
  inside(box: Box): string[];
}

// The boxes that can be dragged: components, not line labels or step action views.
const movable = ".av-component:not(.av-label):not(.av-action)";

// Clicking a component selects it and Shift adds or removes it; clicking empty board clears the selection. Dragging
// moves every selected box: they follow the pointer at once, and the board is told only when the drag ends. Dragging on
// empty board draws a box instead, which selects what lies wholly inside it, added to the selection with Shift. Returns
// a function that stops listening.
export function watchSelect(frame: HTMLElement, handlers: SelectHandlers): () => void {
  let drag: { ids: string[]; elements: HTMLElement[]; clicked: string; pointer: number; startX: number; startY: number; moved: boolean } | null = null;
  let boxing: { pointer: number; x: number; y: number; box: Box | null } | null = null;

  const distance = (event: PointerEvent): [number, number] => {
    const scale = handlers.scale();

    return drag ? [(event.clientX - drag.startX) / scale, (event.clientY - drag.startY) / scale] : [0, 0];
  };

  const down = (event: PointerEvent): void => {
    // A component being edited takes its own presses, for typing and selecting text, and so does a button in a view.
    if ((event.target as Element | null)?.closest(".av-editing, .av-component button")) return;

    const element = (event.target as Element | null)?.closest<HTMLElement>(".av-component[data-id]");
    const id = element?.dataset.id ?? null;
    const selected = handlers.selection();
    const already = id !== null && selected.includes(id);

    if (!handlers.canSelect()) return;

    // Empty board clears the selection, unless Shift is held to keep it, and starts a box.
    if (id === null) {
      const [x, y] = handlers.toBoard(event.clientX, event.clientY);

      if (!event.shiftKey && selected.length > 0) handlers.select([]);
      boxing = { pointer: event.pointerId, x, y, box: null };
      frame.setPointerCapture(event.pointerId);
      event.preventDefault();
      return;
    }

    const next = event.shiftKey ? (already ? selected.filter((each) => each !== id) : [...selected, id]) : already ? selected : [id];

    if (next.join() !== selected.join()) handlers.select(next);

    const elements = [...frame.querySelectorAll<HTMLElement>(movable)].filter((each) => next.includes(each.dataset.id ?? ""));

    drag = { ids: elements.map((each) => each.dataset.id ?? ""), elements, clicked: id, pointer: event.pointerId, startX: event.clientX, startY: event.clientY, moved: false };
    frame.setPointerCapture(event.pointerId);
    event.preventDefault();
  };

  const move = (event: PointerEvent): void => {
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);

    if (boxing && event.pointerId === boxing.pointer) {
      boxing.box = { x: Math.min(boxing.x, x), y: Math.min(boxing.y, y), width: Math.abs(x - boxing.x), height: Math.abs(y - boxing.y) };
      handlers.boxing(boxing.box);
    }

    if (!drag || event.pointerId !== drag.pointer || drag.ids.length === 0) return;

    const [dx, dy] = distance(event);
    drag.moved = drag.moved || dx !== 0 || dy !== 0;

    for (const element of drag.elements) element.style.translate = `${dx}px ${dy}px`;

    handlers.moving(drag.ids, dx, dy);
  };

  const up = (event: PointerEvent): void => {
    const boxed = boxing && event.pointerId === boxing.pointer ? boxing.box : null;
    const selected = handlers.selection();

    if (boxing && event.pointerId === boxing.pointer) boxing = null;

    if (boxed) {
      handlers.boxing(null);
      handlers.select([...selected, ...handlers.inside(boxed).filter((id) => !selected.includes(id))]);
    }

    if (!drag || event.pointerId !== drag.pointer) return;

    const [dx, dy] = distance(event);
    const finished = drag;
    drag = null;

    if (finished.moved) handlers.moved(finished.ids, dx, dy);

    // A plain click on one of several selected components, without dragging, selects only that one.
    if (!finished.moved && !event.shiftKey && handlers.selection().length > 1) handlers.select([finished.clicked]);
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
