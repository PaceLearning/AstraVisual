// Calls `repaint` whenever what the canvas looks like on screen changes: the system switching between light and dark,
// the page flipping data-theme on <html>, or the pixel density changing on browser zoom or a move to another monitor.
// Returns a function that stops listening.
export function watchDisplay(repaint: () => void): () => void {
  const scheme = matchMedia("(prefers-color-scheme: dark)");
  const theme = new MutationObserver(repaint);
  let density = matchMedia(`(resolution: ${devicePixelRatio}dppx)`);

  // A resolution query only matches the density it was made for, so after a change it is made again for the new one.
  const onDensity = (): void => {
    density.removeEventListener("change", onDensity);
    density = matchMedia(`(resolution: ${devicePixelRatio}dppx)`);
    density.addEventListener("change", onDensity);
    repaint();
  };

  scheme.addEventListener("change", repaint);
  density.addEventListener("change", onDensity);
  theme.observe(document.documentElement, { attributes: true, attributeFilter: ["data-theme"] });

  return () => {
    scheme.removeEventListener("change", repaint);
    density.removeEventListener("change", onDensity);
    theme.disconnect();
  };
}
