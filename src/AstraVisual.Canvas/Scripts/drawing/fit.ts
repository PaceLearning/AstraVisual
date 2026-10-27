// Calls `refit` whenever the frame the board sits in changes size. Returns a function that stops listening.
export function watchFit(frame: HTMLElement, refit: () => void): () => void {
  const observer = new ResizeObserver(refit);

  observer.observe(frame);

  return () => observer.disconnect();
}
