# FirstMatch vs EveryMatch

**Decided: EveryMatch.** Every handler that fits an event runs its `do`; of those with a `go`, the nearest one moves
the board.

When an event is raised, several handlers may fit it. A board has to decide which of them run. There are two ways,
and AstraVisual takes the second.
## The example

A state asks a question, and the reader answers "Ask again later":
```json
"on": [
  { 
    "event": "answered", 
    "from": "q", 
    "match": { "is": "Ask again later" }, 
    "do": [ 
        { 
          "do": "shake", 
          "components": ["cache"] 
        } 
      ] 
  },
  { 
    "event": "answered", 
    "from": "q", 
    "do": [ 
      { 
        "do": "count", 
        "component": "tries", 
        "value": 1 
      } 
    ] 
  },
  { 
    "event": "answered", 
    "from": "q", 
    "match": { "is": "Ask the database" }, "go": "load" 
  } 
]
```

and the board itself listens for every answer, to show a small tick in the corner:

```json
"on": [ 
  { 
    "event": "answered", 
    "do": [ 
      { "do": "mark", "components": ["progress"], "kind": "check" } 
    ] 
  } 
]
```

## FirstMatch

Handlers are tried in order, from the current state out to the board, and the first that fits is the only one that
runs. It is a `switch`.

For "Ask again later", the shake runs, and nothing else: the count never happens, and the tick in the corner never
shows, because the state's own handler was found first and the search stopped there.

- **Good:** exactly one thing happens per event, so it is easy to say what an event does by reading down a list.
  Order is the whole rule.
- **Bad:** reactions cannot be written apart. To shake and count on one answer, both actions must go in one handler,
  and a handler that wants to hear every answer (the count, the tick) is silenced by any more specific handler before
  it. A board level listener can only work when no state handles the event, which makes it nearly useless for
  progress, sounds or logging.
- **Bad:** reordering two handlers changes what the board does, which an AI editing one handler at a time through the
  MCP tools can get wrong without noticing.

## EveryMatch

Every handler that fits runs, wherever it is written. The event is fire and forget: whoever raised it does not know
who listens, and every listener hears it.

For "Ask again later", the shake runs, the count runs and the tick shows. For "Ask the database", the count runs, the
tick shows, and the board goes to `load`.

- **Good:** each reaction is its own handler, added and removed on its own. A board level listener hears everything,
  so progress marks, a host's logging and app state work on every state without each state repeating them.
- **Good:** order in a list does not change which reactions happen, only the order they start in.
- **Cost:** the board can only go one place. When more than one fitting handler has a `go`, the nearest one wins
  (the current state's, then each parent's, then the board's, and within one list the first written), and the
  linter warns that two `go`s can fit the same event so the author makes the choice plain.
- **Cost:** a handler with no match hears every answer, including those a more specific handler also hears. The
  author writes a match on the general handler when it should not overlap (`"isNot": "Ask again later"`).

## Two handlers with the same match, and one with none

The reader answers "Ask again later", and the state has these three handlers, in this order:

1. `answered` from `q`, match `is: "Ask again later"`, do shake
2. `answered` from `q`, match `is: "Ask again later"`, do pulse
3. `answered` from `q`, no match, do count

| | FirstMatch | EveryMatch |
|---|---|---|
| 1, shake | Runs. | Runs. |
| 2, pulse, the same match | Never runs: handler 1 always fits first, so handler 2 is overshadowed. | Runs. |
| 3, no match | Runs only for answers no earlier handler caught, so never for "Ask again later". | Runs for every answer. |
| The board's tick | Runs only when no handler in the state fit. | Runs. |

Under EveryMatch nothing is overshadowed. A handler with no match hears every `answered` event from `q`. The one
thing that can lose is a second `go`: if handlers 1 and 2 both had one, both shake and pulse would still run, but
only handler 1's `go` would move the board, and the linter would warn about the pair.

## Why EveryMatch

Events are meant to become a large part of AstraVisual, with pieces raising them and apps and hosts listening. That
only works if listening is safe: adding a listener must not silence another one. EveryMatch keeps every reaction
independent, which suits an AI that edits a board a piece at a time, and the one place it can surprise (two moves at
once) is narrow enough for the linter to catch.