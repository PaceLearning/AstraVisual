namespace AstraVisual;

/// <summary>
/// Something a step action does to the components it points at while its state is playing, such as making them stand out.
/// An effect is plain data. The library ships some, like <see cref="Emphasize"/>, and an app adds its own by deriving
/// from this record and registering it with <c>AddEffect</c>. A component takes an effect only when its view implements
/// <see cref="IReactsToEffect{TEffect}"/> for it.
/// </summary>
public abstract record Effect;
