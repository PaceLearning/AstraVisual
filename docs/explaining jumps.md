# Explaining jumps

**Decided: choice one, show the lesson as written.** Events are there for a tiny question inside a lesson, a quick
"which block does the app ask first?" that the board reacts to, not for full quizzes that track a reader's answers.
A jump shows the lesson as its author wrote it, and nothing about a reader's answers is kept.

Most of the time a reader moves through a board with Next and Back. A jump is anything that drops them straight into
a state without playing the states before it:

- picking a state from the Studio's state list,
- the AI calling `play_state` to show the reader one state,
- reloading the page while on a state.

The board then has to decide what the reader sees. That sounds simple, but with events it is not, and this page
explains why and sets out the two choices.

## What the reader sees depends on what happened before

Take a quiz. In state `q1` the reader answers wrong, and the board reacts: it shakes the answer and puts a red cross
on it, and the author asked for the cross to stay. In `q2`, the cross from `q1` is still there, reminding the reader
of their mistake.

When the reader plays through, that is exactly what they see. Now someone jumps straight to `q2`. Should the red cross
be there?

## Choice one: show the lesson as written

A jump plays the board as if the reader had pressed Next all the way, without answering anything. Whatever the board
does on its own (cameras, popups, effects that every state shows) is there. Whatever came from the reader's answers
is not: no red cross on `q2`, because in this replay nobody answered `q1`.

- Everyone who jumps to `q2` sees the same thing, the reader, the teacher checking the board, and the AI.
- It is easy to predict and to explain: a jump shows the lesson, not a particular reader's journey through it.
- A board author who wants something on `q2` no matter what puts it on `q2` itself.
- The reader loses their own history when they jump or reload: the cross they earned is gone.

## Choice two: remember what this reader did

The board remembers each reader's answers. A jump to a state they have already been through replays their own
answers on the way, so the red cross comes back. A jump to a state they have never reached falls back to choice one.

- The board stays true to the reader: reloading the page does not wipe their progress.
- Two people jumping to the same state can see different things, which makes it harder for a teacher or the AI to
  say what `q2` looks like.
- The board needs somewhere to keep each reader's answers. The library itself would not store them; the app would,
  the way it already keeps boards.

## What changes between them

Only reactions to the reader change. Everything the author put on the states themselves shows the same either way.
So the question is how much a reader's own answers should follow them around when they skip about.

## Why choice one

The questions a board asks are small: a nudge to think before the next state shows the answer. Losing a reaction to
one when the reader jumps or reloads costs nothing that matters, while choice two would make the board responsible for
a reader's history, which is what a quiz needs and a lesson does not. Choice one is predictable, stores nothing, and
covers the teacher and the AI, who jump the most.
