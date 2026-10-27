export interface EditHandlers {
  // Whether the board's tool selects right now, which is when components can be edited.
  canEdit(): boolean;
  // Called with the id of the component to edit, or null to stop editing.
  edit(id: string | null): void;
}

// Two presses on the same thing count as a double click when they are this close in time, in milliseconds, and in
// screen pixels.
const doubleTime = 400;
const doubleDistance = 6;

// With the select tool, double-clicking a component, a line's label or a line's middle handle edits it; pressing
// anywhere else on the board stops. Before stopping, whatever input has focus is blurred, so the view gets to keep what
// was typed. The double click is found from the presses themselves rather than the browser's dblclick, since the first
// click can put a handle under the pointer, and the browser then doesn't count the two clicks as one double click.
// Has to start listening before the select tool and lines, so it sees each press first. Returns a function that stops
// listening.
export function watchEdit(frame: HTMLElement, handlers: EditHandlers): () => void {
  let last: { id: string; time: number; clientX: number; clientY: number } | null = null;

  const idAt = (event: PointerEvent): string | null => {
    const under = document.elementFromPoint(event.clientX, event.clientY);
    const handle = under?.closest<HTMLElement>(".av-handle[data-line]");
    const element = under?.closest<HTMLElement>(".av-component[data-id]:not(.av-action)");

    return under && frame.contains(under) ? (handle?.dataset.line ?? element?.dataset.id ?? null) : null;
  };

  const down = (event: PointerEvent): void => {
    const editing = frame.querySelector<HTMLElement>(".av-editing");
    const inside = editing?.contains(event.target as Node) ?? false;
    const focused = document.activeElement;
    const id = idAt(event);
    const again = last !== null && id === last.id && event.timeStamp - last.time <= doubleTime && Math.hypot(event.clientX - last.clientX, event.clientY - last.clientY) <= doubleDistance;

    // A press inside what is being edited is for typing.
    if (inside) return;

    if (editing && focused instanceof HTMLElement && editing.contains(focused)) focused.blur();

    if (editing) handlers.edit(null);

    // A button in a view, like a note's close button, takes its own presses, so two of them never edit.
    if ((event.target as Element | null)?.closest(".av-component button")) {
      last = null;
      return;
    }

    last = id ? { id, time: event.timeStamp, clientX: event.clientX, clientY: event.clientY } : null;

    if (!handlers.canEdit() || !again || !id) return;

    // The second press of a double click edits, and isn't also a drag.
    last = null;
    event.stopImmediatePropagation();
    event.preventDefault();
    handlers.edit(id);
  };

  frame.addEventListener("pointerdown", down);

  return () => frame.removeEventListener("pointerdown", down);
}
