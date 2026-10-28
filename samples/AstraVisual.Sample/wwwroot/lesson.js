// Turns the left and right arrow keys into the lesson's Previous and Next, unless something that takes typing has the
// focus. Returns an object whose dispose unhooks the keys again.
export function watch(lesson) {
  const handler = (event) => {
    const target = event.target;
    const typing = target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement || target?.isContentEditable;

    if (typing || event.altKey || event.ctrlKey || event.metaKey) return;
    if (event.key === "ArrowRight") lesson.invokeMethodAsync("Next");
    if (event.key === "ArrowLeft") lesson.invokeMethodAsync("Previous");
  };

  document.addEventListener("keydown", handler);

  return {
    dispose() {
      document.removeEventListener("keydown", handler);
    },
  };
}
