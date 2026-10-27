// One end of a line being drawn: on a component, by its id, or at a place on the board.
export interface ConnectEnd {
  id: string | null;
  x: number;
  y: number;
}

export interface ConnectHandlers {
  // Whether the board's tool connects right now.
  canConnect(): boolean;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // The id of the component under a point on the screen, if any.
  componentAt(clientX: number, clientY: number): string | null;
  // Called while dragging with the line so far, and with null when the drag ends.
  preview(from: ConnectEnd, to: ConnectEnd): void;
  clear(): void;
  // Called once when the drag ends with the line's two ends.
  connected(from: ConnectEnd, to: ConnectEnd): void;
}

// A drag shorter than this, in board units, between two places, makes no line, so a click does nothing.
const shortest = 10;

// Dragging from a component or a place to another draws a line between them. An end that starts or ends over a
// component is anchored on it; any other end is a place on the board. Returns a function that stops listening.
export function watchConnect(frame: HTMLElement, handlers: ConnectHandlers): () => void {
  let drag: { pointer: number; from: ConnectEnd } | null = null;

  const endAt = (event: PointerEvent): ConnectEnd => {
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);

    return { id: handlers.componentAt(event.clientX, event.clientY), x, y };
  };

  const down = (event: PointerEvent): void => {
    if (!handlers.canConnect()) return;

    drag = { pointer: event.pointerId, from: endAt(event) };
    frame.setPointerCapture(event.pointerId);
    event.preventDefault();
  };

  const move = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    handlers.preview(drag.from, endAt(event));
  };

  const up = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    const from = drag.from;
    const to = endAt(event);
    const sameComponent = from.id !== null && from.id === to.id;
    const tooShort = from.id === null && to.id === null && Math.hypot(to.x - from.x, to.y - from.y) < shortest;
    drag = null;
    handlers.clear();

    if (!sameComponent && !tooShort) handlers.connected(from, to);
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
