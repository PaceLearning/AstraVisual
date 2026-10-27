// One point of a freehand stroke, in board units, with a pen's pressure, or null when it wasn't drawn with a pen.
export interface StrokePoint {
  x: number;
  y: number;
  pressure: number | null;
}

export interface DrawHandlers {
  // Whether the board's tool draws right now.
  canDraw(): boolean;
  // Where a point on the screen is on the board, in board units.
  toBoard(clientX: number, clientY: number): [number, number];
  // Called while drawing with the stroke so far, and with null when it ends.
  preview(points: StrokePoint[] | null): void;
  // Called once when a stroke ends, with all its points.
  drew(points: StrokePoint[]): void;
}

// Drawing freehand follows the pointer from press to release, keeping a pen's pressure at each point. A press without
// any movement still leaves a dot. Returns a function that stops listening.
export function watchDraw(frame: HTMLElement, handlers: DrawHandlers): () => void {
  let drawing: { pointer: number; points: StrokePoint[] } | null = null;

  const pointOf = (event: PointerEvent): StrokePoint => {
    const [x, y] = handlers.toBoard(event.clientX, event.clientY);

    return { x, y, pressure: event.pointerType === "pen" ? event.pressure : null };
  };

  const down = (event: PointerEvent): void => {
    if (!handlers.canDraw()) return;

    drawing = { pointer: event.pointerId, points: [pointOf(event)] };
    frame.setPointerCapture(event.pointerId);
    event.preventDefault();
    handlers.preview(drawing.points);
  };

  const move = (event: PointerEvent): void => {
    if (!drawing || event.pointerId !== drawing.pointer) return;

    // A fast pointer reports several positions per event; each one makes the stroke smoother.
    const events = event.getCoalescedEvents?.() ?? [event];

    drawing.points.push(...(events.length > 0 ? events : [event]).map(pointOf));
    handlers.preview(drawing.points);
  };

  const up = (event: PointerEvent): void => {
    if (!drawing || event.pointerId !== drawing.pointer) return;

    const points = drawing.points;
    drawing = null;
    handlers.preview(null);
    handlers.drew(points);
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
