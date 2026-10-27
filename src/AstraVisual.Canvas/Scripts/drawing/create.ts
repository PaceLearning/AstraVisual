import type { Box } from "./edges";

export interface CreateHandlers {
  // The default size of what the tool creates, or null when the board's tool doesn't create right now.
  shape(): { width: number; height: number } | null;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // Called while dragging with the box so far, and with null when the drag ends.
  preview(box: Box | null): void;
  // Called once when the drag ends: with the box dragged out, or for a click, with its default size centred on it.
  created(x: number, y: number, width: number | null, height: number | null): void;
}

// A drag smaller than this, in board units, counts as a click, so a slip of the hand doesn't make a sliver.
const smallest = 20;

// Dragging out a box creates a component in it, in any direction; Shift keeps the box square. A click creates one at
// its default size, centred on the click. Returns a function that stops listening.
export function watchCreate(frame: HTMLElement, handlers: CreateHandlers): () => void {
  let drag: { pointer: number; x: number; y: number } | null = null;

  const boxOf = (event: PointerEvent): Box => {
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    const width = x - (drag?.x ?? x);
    const height = y - (drag?.y ?? y);
    const side = Math.max(Math.abs(width), Math.abs(height));
    const across = event.shiftKey ? Math.sign(width || 1) * side : width;
    const down = event.shiftKey ? Math.sign(height || 1) * side : height;
    const left = Math.min(drag?.x ?? x, (drag?.x ?? x) + across);
    const top = Math.min(drag?.y ?? y, (drag?.y ?? y) + down);

    return { x: left, y: top, width: Math.abs(across), height: Math.abs(down) };
  };

  const down = (event: PointerEvent): void => {
    if (!handlers.shape()) return;

    const [x, y] = handlers.toBoard(event.clientX, event.clientY);
    drag = { pointer: event.pointerId, x, y };
    frame.setPointerCapture(event.pointerId);
    event.preventDefault();
  };

  const move = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    handlers.preview(boxOf(event));
  };

  const up = (event: PointerEvent): void => {
    const shape = handlers.shape();

    if (!drag || event.pointerId !== drag.pointer || !shape) return;

    const box = boxOf(event);
    const start = drag;
    const clicked = box.width < smallest && box.height < smallest;
    drag = null;
    handlers.preview(null);

    if (clicked) handlers.created(start.x - shape.width / 2, start.y - shape.height / 2, null, null);

    if (!clicked) handlers.created(box.x, box.y, box.width, box.height);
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
