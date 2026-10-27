import type { Box } from "./edges";

export interface ResizeHandlers {
  // Whether the board's tool selects right now, which is when a selected box can be resized.
  canResize(): boolean;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // Called while dragging with the box so far, in board units.
  resizing(id: string, box: Box): void;
  // Called once when a drag ends with the new box, in board units.
  resized(id: string, box: Box): void;
}

// The smallest a box can be resized to, in board units.
const smallest = 20;

// With the select tool, dragging one of the corner handles of a selected box resizes it while the opposite corner
// stays; Shift keeps the box's shape. The box changes on the page at once, and the board is told only when the drag
// ends. Presses that aren't on a handle are left to the select tool, so this has to start listening before it. Returns a
// function that stops listening.
export function watchResize(frame: HTMLElement, handlers: ResizeHandlers): () => void {
  let drag: { pointer: number; id: string; element: HTMLElement; style: string; start: Box; right: boolean; bottom: boolean; startX: number; startY: number; box: Box | null } | null = null;

  const down = (event: PointerEvent): void => {
    const handle = (event.target as Element | null)?.closest<HTMLElement>(".av-resize[data-id]");
    const id = handle?.dataset.id ?? "";
    const element = handle ? frame.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label):not(.av-action)`) : null;
    const corner = handle?.dataset.corner ?? "";
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);

    if (!handlers.canResize() || !handle || !element) return;

    // The press is the handle's, so the select tool doesn't also move the box.
    event.stopImmediatePropagation();
    event.preventDefault();

    const start = { x: element.offsetLeft, y: element.offsetTop, width: element.offsetWidth, height: element.offsetHeight };

    drag = { pointer: event.pointerId, id, element, style: element.style.cssText, start, right: corner.includes("e"), bottom: corner.includes("s"), startX: x, startY: y, box: null };
    frame.setPointerCapture(event.pointerId);
  };

  const move = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    // The dragged corner follows the pointer from where it was pressed, so the box doesn't jump to the pointer, and the
    // opposite corner stays where it is.
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    const start = drag.start;
    const across = Math.max(smallest, start.width + (x - drag.startX) * (drag.right ? 1 : -1));
    const down = Math.max(smallest, start.height + (y - drag.startY) * (drag.bottom ? 1 : -1));
    const grow = Math.max(across / start.width, down / start.height, smallest / start.width, smallest / start.height);
    const width = event.shiftKey ? start.width * grow : across;
    const height = event.shiftKey ? start.height * grow : down;
    const box = { x: drag.right ? start.x : start.x + start.width - width, y: drag.bottom ? start.y : start.y + start.height - height, width, height };

    drag.box = box;
    Object.assign(drag.element.style, { left: `${box.x}px`, top: `${box.y}px`, width: `${box.width}px`, height: `${box.height}px` });
    // Marks the box as resized here, which the board's own style for it doesn't have.
    drag.element.style.setProperty("--av-resized", "1");
    handlers.resizing(drag.id, box);
  };

  const up = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    const finished = drag;
    drag = null;

    if (!finished.box) return;

    // The box stays at its new size until the board draws again, then goes back to the board's style if the board didn't
    // take the new size.
    finished.element.dataset.resizedFrom = finished.style;
    handlers.resized(finished.id, finished.box);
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
