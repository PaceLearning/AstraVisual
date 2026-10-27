export interface PanHandlers {
  // Whether the board has no tool, so it can only be looked at and a plain drag pans it.
  looking(): boolean;
  // Called with how far to move the board, in screen pixels.
  pan(dx: number, dy: number): void;
  // Called with how much to zoom, as a factor, around a point on the screen.
  zoom(factor: number, clientX: number, clientY: number): void;
}

// The most one wheel event zooms by, in hundredths, so a notch of a mouse wheel zooms by about a tenth while a trackpad
// pinch, which arrives as many small Ctrl wheel events, follows the fingers.
const zoomStep = 10;

// The wheel pans the board, and Ctrl+wheel, which is also how a trackpad pinch arrives, zooms it around the pointer;
// neither scrolls nor zooms the page. Dragging with Space held or with the middle button pans with any tool, and so does a
// plain drag on a board without a tool. Space is only taken while the pointer is over the board and nothing is typed into.
// Has to start listening before the tools, so a press that pans isn't also theirs. Returns a function that stops
// listening.
export function watchPan(frame: HTMLElement, handlers: PanHandlers): () => void {
  let space = false;
  let drag: { pointer: number; x: number; y: number } | null = null;

  const show = (): void => {
    frame.dataset.pan = drag ? "grabbing" : space ? "grab" : "";
  };

  const wheel = (event: WheelEvent): void => {
    // A wheel over what is being edited scrolls its text instead.
    if ((event.target as Element | null)?.closest(".av-editing")) return;

    // Some browsers count the wheel in lines or pages rather than pixels.
    const unit = event.deltaMode === 1 ? 16 : event.deltaMode === 2 ? frame.clientHeight : 1;

    event.preventDefault();

    if (event.ctrlKey) handlers.zoom(Math.exp(-Math.max(-zoomStep, Math.min(zoomStep, event.deltaY * unit)) / 100), event.clientX, event.clientY);

    if (!event.ctrlKey) handlers.pan(-event.deltaX * unit, -event.deltaY * unit);
  };

  const keyDown = (event: KeyboardEvent): void => {
    const focused = document.activeElement;
    const typing = focused instanceof HTMLInputElement || focused instanceof HTMLTextAreaElement || (focused instanceof HTMLElement && focused.isContentEditable);

    if (event.code !== "Space" || typing || frame.querySelector(".av-editing") || !frame.matches(":hover")) return;

    // Held over the board, Space doesn't also scroll the page or press the button that has focus.
    event.preventDefault();
    space = true;
    show();
  };

  const keyUp = (event: KeyboardEvent): void => {
    if (event.code !== "Space" || !space) return;

    event.preventDefault();
    space = false;
    show();
  };

  // A Space let go in another window never arrives.
  const blur = (): void => {
    space = false;
    show();
  };

  const down = (event: PointerEvent): void => {
    const target = event.target as Element | null;
    // On a board without a tool, links, buttons and fields in a view keep their presses.
    const control = target?.closest("a, button, input, textarea, select, label, [contenteditable]") ?? null;
    const panning = (event.button === 0 && (space || (handlers.looking() && !control))) || event.button === 1;

    if (!panning || target?.closest(".av-editing")) return;

    // The press is the pan's, so no tool also acts on it.
    event.stopImmediatePropagation();
    event.preventDefault();
    drag = { pointer: event.pointerId, x: event.clientX, y: event.clientY };
    frame.setPointerCapture(event.pointerId);
    show();
  };

  // The middle button would start the browser's own scrolling.
  const middle = (event: MouseEvent): void => {
    if (event.button === 1) event.preventDefault();
  };

  const move = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    handlers.pan(event.clientX - drag.x, event.clientY - drag.y);
    drag.x = event.clientX;
    drag.y = event.clientY;
  };

  const up = (event: PointerEvent): void => {
    if (!drag || event.pointerId !== drag.pointer) return;

    drag = null;
    show();
  };

  frame.addEventListener("wheel", wheel, { passive: false });
  frame.addEventListener("pointerdown", down);
  frame.addEventListener("mousedown", middle);
  frame.addEventListener("pointermove", move);
  frame.addEventListener("pointerup", up);
  frame.addEventListener("pointercancel", up);
  document.addEventListener("keydown", keyDown);
  document.addEventListener("keyup", keyUp);
  window.addEventListener("blur", blur);

  return () => {
    frame.removeEventListener("wheel", wheel);
    frame.removeEventListener("pointerdown", down);
    frame.removeEventListener("mousedown", middle);
    frame.removeEventListener("pointermove", move);
    frame.removeEventListener("pointerup", up);
    frame.removeEventListener("pointercancel", up);
    document.removeEventListener("keydown", keyDown);
    document.removeEventListener("keyup", keyUp);
    window.removeEventListener("blur", blur);
  };
}
