// Teaches Blazor the browser's animationend event, with the name of the animation that ended, so a view can tell the
// board which effect finished playing. Runs before Blazor starts, since the page's script tag asks it not to start by
// itself.
Blazor.registerCustomEventType("animationend", {
  browserEventName: "animationend",
  createEventArgs: (event) => ({ animationName: event.animationName }),
});

Blazor.start();
