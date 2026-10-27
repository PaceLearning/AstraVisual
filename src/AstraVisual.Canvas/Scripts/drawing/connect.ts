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

// How far, in screen pixels, a press has to move before it counts as a drag instead of a click.
const stillness = 4;

// Draws a line between two components or places, either by clicking where it starts and clicking where it ends, with
// the line following the pointer in between, or by dragging from one to the other. An end over a component is anchored
// on it; any other end is a place on the board. Escape lets go of a line that was started. Returns a function that
// stops listening.
export function watchConnect(frame: HTMLElement, handlers: ConnectHandlers): () => void {
  // The line's start once it is set, and the press being held, if any, with where on the screen it began.
  let from: ConnectEnd | null = null;
  let press: { pointer: number; clientX: number; clientY: number; started: boolean } | null = null;

  const endAt = (event: PointerEvent): ConnectEnd => {
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);

    return { id: handlers.componentAt(event.clientX, event.clientY), x, y };
  };

  const cancel = (): void => {
    from = null;
    press = null;
    handlers.clear();
  };

  // Makes the line from the start to this end, unless they are on the same component or both at nearly the same place.
  const finish = (to: ConnectEnd): boolean => {
    const start = from;
    const sameComponent = start !== null && start.id !== null && start.id === to.id;
    const tooShort = start !== null && start.id === null && to.id === null && Math.hypot(to.x - start.x, to.y - start.y) < shortest;

    if (!start || sameComponent || tooShort) return false;

    cancel();
    handlers.connected(start, to);
    return true;
  };

  const down = (event: PointerEvent): void => {
    if (!handlers.canConnect()) return;

    // The first press sets where the line starts; a press after that is the click that ends it.
    const started = from === null;
    from = from ?? endAt(event);
    press = { pointer: event.pointerId, clientX: event.clientX, clientY: event.clientY, started };
    frame.setPointerCapture(event.pointerId);
    event.preventDefault();
  };

  const move = (event: PointerEvent): void => {
    if (!handlers.canConnect() && from) cancel();

    if (!from || (press && event.pointerId !== press.pointer)) return;

    handlers.preview(from, endAt(event));
  };

  const up = (event: PointerEvent): void => {
    if (!press || event.pointerId !== press.pointer || !from) return;

    const moved = Math.hypot(event.clientX - press.clientX, event.clientY - press.clientY) >= stillness;
    const startedHere = press.started;
    press = null;

    // A press that set the start and didn't move is the first click: the line now follows the pointer until the next
    // click. Anything else, a drag or the second click, ends the line here; a second click on the start's own component
    // is ignored, so the line keeps waiting for an end.
    if (startedHere && !moved) return;

    if (!finish(endAt(event)) && startedHere) cancel();
  };

  const key = (event: KeyboardEvent): void => {
    if (event.key === "Escape" && from) cancel();
  };

  frame.addEventListener("pointerdown", down);
  frame.addEventListener("pointermove", move);
  frame.addEventListener("pointerup", up);
  frame.addEventListener("pointercancel", cancel);
  document.addEventListener("keydown", key);

  return () => {
    frame.removeEventListener("pointerdown", down);
    frame.removeEventListener("pointermove", move);
    frame.removeEventListener("pointerup", up);
    frame.removeEventListener("pointercancel", cancel);
    document.removeEventListener("keydown", key);
  };
}
