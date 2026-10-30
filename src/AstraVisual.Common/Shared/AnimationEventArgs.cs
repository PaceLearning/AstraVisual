using Microsoft.AspNetCore.Components;

namespace AstraVisual.Common;

/// <summary>
/// What the browser says when a CSS animation ends, so a view can tell which effect finished playing. Blazor doesn't
/// know the animation events itself, so <c>events.js</c> registers this one with it as <c>onanimationend</c>.
/// </summary>
public sealed class AnimationEventArgs : EventArgs
{
    /// <summary>The name of the animation that ended, as the stylesheet's <c>@keyframes</c> names it, such as <c>shake</c>.</summary>
    public string AnimationName { get; set; } = "";
}

/// <summary>
/// Tells the Razor compiler that <c>@onanimationend</c> hands a view an <see cref="AnimationEventArgs"/>. The compiler
/// only looks for custom events on a class named EventHandlers; under any other name it writes
/// <c>@onanimationend</c> out as a plain attribute and the view never hears the event.
/// </summary>
[EventHandler("onanimationend", typeof(AnimationEventArgs), enableStopPropagation: true, enablePreventDefault: true)]
public static class EventHandlers
{
}
