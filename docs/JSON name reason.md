# JSON name reason

With events, a board's list of steps becomes a graph of states. The JSON field is renamed from `steps` to `states`,
and `steps` is removed rather than kept as a second name for the same thing.

## Why rename

A step is a moment in a line: one after another, the reader presses Next. A state is a place the board can be in,
which events lead into and out of, and which can hold other states. Once a board can branch, loop and open a detour,
"step" describes the old model and misleads whoever reads the JSON:

- The AI writing a board learns from the guide. If the guide says "steps", it reads the board as a slideshow and
  forgets that a state can be left by a click, entered twice, or never entered at all.
- A step inside a step makes no sense as words; a state inside a state reads as a group, which is what it is.
- The C# follows the JSON: `StateSpec`, `Board.State`, `StateChanged`, `play_state`. One name from the JSON to the
  tools keeps the whole library talking about the same thing.

## Why not keep both

Reading `steps` as well as `states` costs little in code, but it costs in every other place:

- **Nobody uses the library yet.** The usual reason to keep an old name is boards in the wild that must keep loading.
  There are none outside this repository. The sample's demo board, its lesson pages and its `Data.json` are the only
  boards, and they are rewritten in the same change.
- **Two names teach two models.** The guide, the descriptors, the MCP tool descriptions and error messages would each
  have to say "states (or steps)", and an AI that sees both will mix them in one board.
- **Every tool doubles.** The writer, copier, deleter, outline, linter and checker would each have to accept both and
  decide which one to write back.
- **It never goes away.** An alias added before the first release is an alias kept forever, since removing it later
  would break the boards that by then do exist.

So `steps` is removed from the JSON entirely, not just renamed. Nothing reads it, no message mentions it, and the
guide never says it. A special message for an old `steps` field would be the alias by another name: the word would
live on in the checker, and in the guide that explains the checker's messages, for boards that do not exist.

## When this would be wrong

If boards written by people outside this repository already existed, the rename would come with a reader for the old
name and a release note. That moment has not come, so the cheapest time to choose the right word is now.
