namespace AstraVisual.Sample;

/// <summary>
/// The board the sample app opens with: how a web app finds its data, with a cache in front of the database, notes, a pen
/// mark and states to present it.
/// </summary>
public static class DemoBoard
{
    /// <summary>The demo board as JSON, the way the AI writes a board.</summary>
    public const string Json = """
        {
          "title": "Where the app looks",
          "canvas": { "width": 1300, "height": 560 },
          "components": [
            { "type": "card", "id": "browser", "at": { "x": 60, "y": 40 }, "label": "Browser", "detail": "Chrome on a laptop" },
            { "type": "card", "id": "app", "at": { "x": 60, "y": 300 }, "label": "App server", "detail": "Node.js on port 3000" },
            { "type": "card", "id": "cache", "at": { "x": 520, "y": 300 }, "label": "Cache", "detail": "Redis, in memory", "colour": "blue" },
            { "type": "card", "id": "database", "at": { "x": 980, "y": 295 }, "size": { "width": 240, "height": 130 }, "label": "Database", "detail": "Postgres, on disk", "colour": "violet" },
            { "type": "arrow", "id": "requests", "from": "browser", "to": "app", "label": "requests" },
            { "type": "arrow", "id": "asks", "from": "app", "to": "cache", "label": "asks" },
            { "type": "arrow", "id": "miss", "from": "cache", "to": "database", "label": "on a miss", "colour": "red" },
            { "type": "arrow", "id": "fills", "from": "database", "to": "cache", "via": { "x": 850, "y": 500 }, "label": "fills", "colour": "green" },
            { "type": "note", "id": "try", "at": { "x": 340, "y": 36 }, "size": { "width": 230, "height": 130 }, "text": "Try it: double click a card to rename it, or pick the pen and circle something." },
            { "type": "note", "id": "fast", "at": { "x": 1010, "y": 60 }, "size": { "width": 200, "height": 130 }, "text": "A hit is about 100 times faster than a trip to disk.", "colour": "pink" },
            { "type": "stroke", "id": "circle", "colour": "red", "points": [{"x":748.0,"y":314.0},{"x":754.6,"y":324.9},{"x":760.7,"y":335.7},{"x":767.3,"y":346.8},{"x":772.9,"y":358.5},{"x":774.8,"y":370.9},{"x":770.8,"y":383.0},{"x":761.6,"y":394.0},{"x":749.4,"y":403.8},{"x":736.1,"y":412.9},{"x":722.0,"y":421.4},{"x":706.0,"y":428.9},{"x":687.6,"y":434.0},{"x":667.6,"y":436.2},{"x":647.6,"y":436.3},{"x":628.4,"y":435.9},{"x":609.2,"y":435.9},{"x":589.5,"y":435.8},{"x":569.3,"y":434.1},{"x":550.2,"y":429.6},{"x":533.5,"y":422.6},{"x":518.9,"y":413.9},{"x":505.4,"y":404.7},{"x":492.7,"y":394.9},{"x":482.3,"y":384.0},{"x":476.5,"y":371.9},{"x":476.5,"y":359.2},{"x":481.3,"y":346.9},{"x":487.8,"y":335.4},{"x":494.1,"y":324.2},{"x":500.3,"y":313.0},{"x":508.6,"y":302.0},{"x":520.5,"y":292.2},{"x":535.7,"y":283.9},{"x":552.6,"y":277.1},{"x":570.1,"y":270.6},{"x":588.4,"y":264.3},{"x":608.3,"y":259.1},{"x":629.8,"y":256.5},{"x":651.6,"y":257.6},{"x":672.1,"y":261.9},{"x":690.8,"y":267.7},{"x":708.5,"y":273.8},{"x":725.7,"y":280.2},{"x":741.6,"y":287.6},{"x":754.7,"y":296.7},{"x":764.1,"y":307.1},{"x":770.7,"y":318.0},{"x":776.8,"y":328.8}] }
          ],
          "states": [
            { "title": "A request comes in", "camera": ["browser", "app"], "actions": [ { "do": "highlight", "components": ["app"] }, { "do": "popup", "at": "app", "text": "Every page load asks the app for data." } ] },
            { "title": "Ask the cache first", "camera": ["app", "cache"], "notes": "Memory answers in under a millisecond.", "actions": [ { "do": "highlight", "components": ["cache"] }, { "do": "popup", "at": "cache", "text": "Memory answers in under a millisecond." } ] },
            { "title": "On a miss, go to disk", "camera": ["cache", "database"], "actions": [ { "do": "highlight", "components": ["miss", "database"] }, { "do": "popup", "at": "database", "text": "Disk takes around ten milliseconds." } ] },
            { "title": "Keep a copy", "camera": ["cache", "database"], "actions": [ { "do": "highlight", "components": ["fills", "cache"] } ] },
            { "title": "The whole picture" }
          ]
        }
        """;
}
