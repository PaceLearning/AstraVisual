export interface KeyHandlers {
  // Whether the board takes keys right now, which is while it has a tool, not while it can only be looked at.
  canKey(): boolean;
  // The ids selected right now.
  selection(): string[];
  // Called when the selected components are to be deleted.
  delete(): void;
  // Called when the last change is to be undone.
  undo(): void;
  // Called when the last undone change is to be made again.
  redo(): void;
}

// Delete or Backspace deletes what is selected, Ctrl+Z undoes, and Ctrl+Shift+Z or Ctrl+Y redoes, with Cmd for Ctrl on a
// Mac. The keys are left alone while something on the board is being edited, or a text field anywhere on the page has
// focus, so they type there instead; the keys taken don't also reach the browser, which would go back a page or undo
// something else. Returns a function that stops listening.
export function watchKeys(frame: HTMLElement, handlers: KeyHandlers): () => void {
  const down = (event: KeyboardEvent): void => {
    const focused = document.activeElement;
    const typing = focused instanceof HTMLInputElement || focused instanceof HTMLTextAreaElement || (focused instanceof HTMLElement && focused.isContentEditable);
    const command = event.ctrlKey || event.metaKey;
    const key = event.key.toLowerCase();
    const deleting = !command && (event.key === "Delete" || event.key === "Backspace") && handlers.selection().length > 0;
    const undoing = command && !event.shiftKey && key === "z";
    const redoing = command && ((event.shiftKey && key === "z") || (!event.shiftKey && key === "y"));

    if (!handlers.canKey() || typing || event.altKey || frame.querySelector(".av-editing")) return;

    if (!deleting && !undoing && !redoing) return;

    event.preventDefault();

    if (deleting) handlers.delete();

    if (undoing) handlers.undo();

    if (redoing) handlers.redo();
  };

  document.addEventListener("keydown", down);

  return () => document.removeEventListener("keydown", down);
}
