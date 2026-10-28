using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The pictures an icon can show, each a simple line drawing.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<IconKind>))]
public enum IconKind
{
    /// <summary>A rack server.</summary>
    Server,

    /// <summary>A cloud.</summary>
    Cloud,

    /// <summary>A laptop.</summary>
    Laptop,

    /// <summary>A phone.</summary>
    Phone,

    /// <summary>A globe, for the internet or the world.</summary>
    Globe,

    /// <summary>A padlock.</summary>
    Lock,

    /// <summary>A key.</summary>
    Key,

    /// <summary>A gear, for settings or work being done.</summary>
    Gear,

    /// <summary>An envelope.</summary>
    Mail,

    /// <summary>One person.</summary>
    User,

    /// <summary>A few people.</summary>
    Users,

    /// <summary>A sheet of paper.</summary>
    File,

    /// <summary>A folder.</summary>
    Folder,

    /// <summary>A clock.</summary>
    Clock,

    /// <summary>A lightning bolt, for speed or power.</summary>
    Bolt,

    /// <summary>A heart.</summary>
    Heart,

    /// <summary>A star.</summary>
    Star,

    /// <summary>A tick.</summary>
    Check,

    /// <summary>A cross.</summary>
    Cross,

    /// <summary>A warning triangle.</summary>
    Warning,

    /// <summary>A question mark.</summary>
    Question,

    /// <summary>A light bulb, for an idea.</summary>
    Bulb,

    /// <summary>A magnifying glass.</summary>
    Search,

    /// <summary>A shield, for safety.</summary>
    Shield,

    /// <summary>A rocket, for launching or going fast.</summary>
    Rocket,

    /// <summary>A shopping cart.</summary>
    Cart,

    /// <summary>A coin, for money.</summary>
    Coin,

    /// <summary>A speech bubble.</summary>
    Chat,

    /// <summary>A bell, for a notification.</summary>
    Bell,

    /// <summary>Angle brackets, for code.</summary>
    Code,

    /// <summary>A home.</summary>
    Home,

    /// <summary>A flame.</summary>
    Fire,
}
