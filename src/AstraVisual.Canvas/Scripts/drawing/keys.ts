export interface KeyHandlers {
  // Whether the board takes keys right now, which is while it has a tool, not while it can only be looked at.
  canKey(): boolean;
  // The single keys the app picks a tool with, such as "v", which work even while the board can only be looked at.
  shortcuts(): string[];
  // Whether something is being drawn, connected, boxed or resized right now.
  busy(): boolean;
  // The ids selected right now.
  selection(): string[];
  // Called when the tool the app gave the key to is to be picked.
  shortcut(key: string): void;
  // Called when the selection is to be cleared.
  clear(): void;
  // Called when the selected components are to be deleted.
  delete(): void;
  // Called when the selected components are to be copied onto the board beside themselves.
  duplicate(): void;
  // Called when the selected components are to be kept for pasting.
  copy(): void;
  // Called when the selected components are to be kept for pasting and deleted.
  cut(): void;
  // Called when what was kept is to be pasted.
  paste(): void;
  // Called when the last change is to be undone.
  undo(): void;
  // Called when the last undone change is to be made again.
  redo(): void;
}

// A key the app gave a tool picks it, Escape clears the selection, Delete or Backspace deletes what is selected, Ctrl+D
// duplicates it, Ctrl+C, Ctrl+X and Ctrl+V copy, cut and paste it, Ctrl+Z undoes, and Ctrl+Shift+Z or Ctrl+Y redoes,
// with Cmd for Ctrl on a Mac. The keys are left alone while something on the board is being edited, or a text field
// anywhere on the page has focus, so they type there instead; the keys taken don't also reach the browser, which would
// go back a page or undo something else. Returns a function that stops listening.
export function watchKeys(frame: HTMLElement, handlers: KeyHandlers): () => void {
  const down = (event: KeyboardEvent): void => {
    const focused = document.activeElement;
    const typing = focused instanceof HTMLInputElement || focused instanceof HTMLTextAreaElement || (focused instanceof HTMLElement && focused.isContentEditable);
    const command = event.ctrlKey || event.metaKey;
    const plain = !command && !event.shiftKey;
    const key = event.key.toLowerCase();
    const selected = handlers.selection().length > 0;
    // Text selected on the page is the browser's to copy, not the board's.
    const texting = !(document.getSelection()?.isCollapsed ?? true);
    const shortcut = plain && handlers.shortcuts().includes(event.key);
    const clearing = plain && event.key === "Escape" && selected && !handlers.busy();
    const deleting = !command && (event.key === "Delete" || event.key === "Backspace") && selected;
    const duplicating = command && !event.shiftKey && key === "d" && selected;
    const copying = command && !event.shiftKey && key === "c" && selected && !texting;
    const cutting = command && !event.shiftKey && key === "x" && selected && !texting;
    const pasting = command && !event.shiftKey && key === "v";
    const undoing = command && !event.shiftKey && key === "z";
    const redoing = command && ((event.shiftKey && key === "z") || (!event.shiftKey && key === "y"));

    if (typing || event.altKey || frame.querySelector(".av-editing")) return;

    // A shortcut works without a tool too, so a person can pick one again after only looking.
    if (!shortcut && !handlers.canKey()) return;

    if (!shortcut && !clearing && !deleting && !duplicating && !copying && !cutting && !pasting && !undoing && !redoing) return;

    event.preventDefault();

    if (shortcut) handlers.shortcut(event.key);

    if (clearing) handlers.clear();

    if (deleting) handlers.delete();

    if (duplicating) handlers.duplicate();

    if (copying) handlers.copy();

    if (cutting) handlers.cut();

    if (pasting) handlers.paste();

    if (undoing) handlers.undo();

    if (redoing) handlers.redo();
  };

  document.addEventListener("keydown", down);

  return () => document.removeEventListener("keydown", down);
}
