import type { Box } from "./edges";

// The box, in board units, of a part a component's view marks with data-part, matching any of `parts` (a part can be
// written as its position or its name), or null when the view marks no such part. It is measured against the
// component's own box, so the board's camera transform, and any slide or drag translating the component, cancel out:
// the box is where the part sits while the component is at its own place.
export function partBox(board: Element | null | undefined, id: string | null, parts: string[] | null | undefined): Box | null {
  if (!board || id === null || !parts || parts.length === 0) return null;

  const component = board.querySelector<HTMLElement>(`.av-component[data-id="${CSS.escape(id)}"]:not(.av-label):not(.av-action)`);
  const wanted = new Set(parts);
  const part = [...(component?.querySelectorAll<Element>("[data-part]") ?? [])].find((each) => wanted.has(each.getAttribute("data-part") ?? ""));

  if (!component || !part || component.offsetWidth === 0) return null;

  const outer = component.getBoundingClientRect();
  const inner = part.getBoundingClientRect();
  const scale = outer.width / component.offsetWidth;

  if (scale === 0) return null;

  return {
    x: component.offsetLeft + (inner.left - outer.left) / scale,
    y: component.offsetTop + (inner.top - outer.top) / scale,
    width: inner.width / scale,
    height: inner.height / scale,
  };
}
