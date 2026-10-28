export interface ClickHandlers {
  // Called with the id of the component a person clicked, and the part of it under the pointer when its view marks one.
  clicked(id: string, part: string | null): void;
}

// A press and release this close together, in screen pixels, is a click rather than a drag.
const clickDistance = 4;

// Reports a click on a component, or a part of one, with any tool or none, so the board can raise clicked where a handler
// listens for it. It never takes the press from a tool, and the board decides what the click means, so a click nobody
// listens for still selects. Has to start listening before panning, which keeps presses to itself on a board without a
// tool. Returns a function that stops listening.
export function watchClick(frame: HTMLElement, handlers: ClickHandlers): () => void {
  let press: { pointer: number; clientX: number; clientY: number; id: string; part: string | null } | null = null;

  const under = (clientX: number, clientY: number): { id: string; part: string | null } | null => {
    const element = document.elementFromPoint(clientX, clientY);
    const component = element?.closest<HTMLElement>(".av-component[data-id]:not(.av-action)");
    const part = element?.closest<HTMLElement>("[data-part]");

    if (!component || !frame.contains(component) || !component.dataset.id) return null;

    return { id: component.dataset.id, part: part && component.contains(part) ? (part.dataset.part ?? null) : null };
  };

  const down = (event: PointerEvent): void => {
    const hit = event.button === 0 ? under(event.clientX, event.clientY) : null;

    press = hit ? { pointer: event.pointerId, clientX: event.clientX, clientY: event.clientY, ...hit } : null;
  };

  const up = (event: PointerEvent): void => {
    const clicked = press;

    press = null;

    if (!clicked || event.pointerId !== clicked.pointer || Math.hypot(event.clientX - clicked.clientX, event.clientY - clicked.clientY) > clickDistance) return;

    handlers.clicked(clicked.id, clicked.part);
  };

  const cancel = (): void => {
    press = null;
  };

  frame.addEventListener("pointerdown", down);
  frame.addEventListener("pointerup", up);
  frame.addEventListener("pointercancel", cancel);

  return () => {
    frame.removeEventListener("pointerdown", down);
    frame.removeEventListener("pointerup", up);
    frame.removeEventListener("pointercancel", cancel);
  };
}
