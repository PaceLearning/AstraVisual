# Programming, round two: findings

## The concept: recursion, the stack and the tree

The second lesson is stage 6 of the path in `../Findings.md`: recursion, traced on `fib(4)`. The learner watches the
call stack grow down the left side of the problem, hit the base case, unwind, grow again, and finish; beside it, a
tree of every call made so far grows node by node. The lesson's one idea is that these are the same picture seen two
ways: the stack at any moment is the path from the root of the call tree to the call that is running, and the tree is
the history of everything the stack has held.

Why this concept:

- It is the stage where a board beats a whiteboard most. Recursion is the classic topic learners say they "follow but
  cannot predict", and the cure is seeing several frames of one function at once, each with its own `n`, each paused
  on its own line. A static drawing cannot show the pause and the resume; a step by step board can.
- It uses the round one pieces that the binary search lesson showed only briefly. That lesson had one `search` frame
  on `calls` and picked three nodes of `tree` in its last step. Here `calls` with `frames` and `tree` carry the whole
  lesson, together with `hide`, `array` with `set` for the memo table, `counter` with `count` and `window` with `print`.
- Fibonacci rather than factorial, because factorial's calls form a line (its tree is a chain and teaches nothing the
  stack does not), while fibonacci's calls branch: the stack shrinks and grows again, and `fib(2)` is worked out
  twice, which sets up memoization and the step from "it works" to "it is slow".
- `fib(4)` fits the pieces exactly: 9 calls (the tree takes at most 15 nodes and 4 levels; this one has 9 nodes and 4
  levels) and at most 5 frames on the stack counting `main` (the stack takes 8).

## How round one leads into it

The binary search lesson ended with three ideas this lesson builds on:

- A call pushes a frame holding the function's locals, and the frame leaves when it returns (the `search` frame of
  steps 2 to 9, tagged "returns 5" before it left). Here one function is called nine times and up to four of its
  frames are on the stack at once.
- The line pointer (`pick` on `code`) is where the program is. Here there are several places at once: one running
  line, and a paused line for every waiting frame.
- A tree picked in visit order reads as an order of events. Here the pick order is the call order.

The last steps also pick up binary search's closing point, that the number of operations is what matters: binary
search did ten items in three rounds, while naive fibonacci does `fib(30)` in about 2.7 million calls.

## Pieces used

Reused from round one and before: `text`, `code` with `pick`, `calls` with `frames`, `tree` with `pick` and `pointer`,
`counter` with `count`, `window` (terminal) with `print`, `array` with `set` and `pick`, `note`, `callout`, `hide`,
`highlight`, `popup`, `caption`.

New, from `Requests.md`: `reveal` (only some parts of a tree are there yet), `tint` (parts coloured by state: waiting,
returned, wasted) and `badge` (a returned value written on a node). Changes to `calls` from the same file: a frame's
`line` (where it is paused) and `key` (which call it is), and the returned value dropping into the caller when a frame
leaves.

Not used, and why: `vars` (the locals live in the frames, which is the point of the lesson; a separate locals table
would suggest there is only one `n`), `chain`, `move` (a value travelling from a frame to its caller happens inside
`calls`, and `move` cannot reach a part inside a component), `pointer` on an array.

## The board

Canvas 1300 by 760. Positions are top left corners in board units. Every box keeps 40 units from its neighbours and
from the canvas edge, the gap `find_space` uses, and there is no line component, so the linter has only overlaps and
the canvas to check. Two areas are left empty on purpose for the step views (see "Where the words go").

| id | type | at | size | fields |
| --- | --- | --- | --- | --- |
| title | text | 40, 30 | 440 x 50 | text `Recursion: fib(4), the stack and the tree`, scale large |
| fib | code | 40, 120 | 400 x 220 | title `fib.py`, language `python`, the code below |
| stack | calls | 40, 380 | 400 x 270 | label `call stack`, colour teal, frames `[ { "name": "main" } ]` |
| calltree | tree | 500, 120 | 480 x 300 | label `calls made`, colour violet, the tree below |
| rule | note | 500, 460 | 200 x 110 | text `fib(0) = 0, fib(1) = 1, fib(n) = fib(n-1) + fib(n-2)`, colour yellow |
| count | counter | 740, 460 | 160 x 110 | value 0, label `calls`, colour violet |
| out | window | 940, 460 | 320 x 110 | kind terminal, title `python`, body `python fib.py` |
| memo | array | 500, 610 | 360 x 110 | items `["", "", "", "", ""]`, label `memo[n]`, colour green |
| why | callout | 900, 610 | 360 x 110 | kind warning, text `Each n calls two smaller ones, so the calls nearly double with n: fib(30) makes about 2.7 million. The stack never holds more than 31 frames.` |

Rows: the code and the stack make the left column (x 40 to 440); the tree has the top of the right side (x 500 to
980); the note, the counter and the terminal make a row at y 460 to 570; the memo and the callout a row at y 610 to 720.

The stack's height: 24 for the label, 36 for `main` and 52 for each of four `fib` frames with locals is 268, which is
the deepest the stack gets (main, fib 4, fib 3, fib 2, fib 1).

The code (8 lines at about 22 units each, plus the title):

```
def fib(n):
    if n < 2:
        return n
    a = fib(n - 1)
    b = fib(n - 2)
    return a + b

print(fib(4))
```

Line numbers: 1 def, 2 the base case test, 3 return n, 4 the first call, 5 the second call, 6 return a + b, 7 blank,
8 the call from main.

The tree, each node written as the call it stands for:

```json
{ "value": "f(4)", "children": [
  { "value": "f(3)", "children": [
    { "value": "f(2)", "children": [ { "value": "f(1)" }, { "value": "f(0)" } ] },
    { "value": "f(1)" } ] },
  { "value": "f(2)", "children": [ { "value": "f(1)" }, { "value": "f(0)" } ] } ] }
```

Level order positions (what `pick`, `pointer`, `reveal`, `tint` and `badge` count by), with the call order and what
each call returns:

| position | call | call order | returns |
| --- | --- | --- | --- |
| 1 | f(4) | 1 | 3 |
| 2 | f(3) | 2 | 2 |
| 3 | f(2), the second one | 7 | 1 |
| 4 | f(2), the first one | 3 | 1 |
| 5 | f(1) under f(3) | 6 | 1 |
| 6 | f(1) under the second f(2) | 8 | 1 |
| 7 | f(0) under the second f(2) | 9 | 0 |
| 8 | f(1) under the first f(2) | 4 | 1 |
| 9 | f(0) under the first f(2) | 5 | 0 |

So the calls happen in the position order 1, 2, 4, 8, 9, 5, 3, 6, 7. That list, cut to the calls made so far, is what
`pick` on the tree is given, so each node's pick badge reads as its place in the call order.

### Where the words go

Step views have fixed sides: a popup goes 16 units right of its anchor, level with its top, up to 240 by 100; a
caption goes 16 units below its anchor, level with its left, up to 280 by 80. The board keeps two places free for them:

- Right of the tree: x 996 to 1260, y 120 to 420. Every popup in the lesson is `popup at calltree`, one per step, so it
  sits at x 996 to 1236, y 120 to 220.
- Under the stack: x 40 to 440, y 666 to 746. Every caption is `caption at stack`.

No step puts a popup on `fib` (it would land on the tree), on `out` (it would leave the canvas), or a caption on
`calltree` (it would land on the note and the counter). The linter does not see step views, so this was checked by
hand; see `Limitations.md`.

## The steps

Effects are per step, so every step restates its whole state. Shorthand used below, each item one action:

- `frames`: the whole stack, bottom first. `fib n=4 a=2 @5 [f4]` is the frame
  `{ "name": "fib", "key": "f4", "line": 5, "vars": [ { "name": "n", "value": "4" }, { "name": "a", "value": "2" } ] }`,
  and `-> 1` adds `"returns": "1"`. `line` and `key` are the requested changes to `calls`. `main @8` is `main` paused
  on line 8.
- `pick fib [..]` is the running line; `tint fib [..] orange ring` marks the lines where waiting frames are paused.
- `reveal calltree [..]` lists the calls made so far; `pick calltree [..]` lists the same, in call order.
- `tint calltree`: `orange ring` for calls waiting on the stack, `green fill` for calls that returned, `red faint`
  for repeated work. The running call has no tint: it keeps the pick's violet fill and carries the pointer.
- `badge calltree` writes the returned values, as `position: text`, in green.
- `pointer calltree now@p` marks the running call.
- `hide memo, why` until their steps (both are drawn without an outline, so `hide` hides them cleanly).

Step 5 written out in full, as an example of what every step looks like in JSON:

```json
{ "title": "Back into the caller", "camera": ["fib", "stack", "calltree"],
  "notes": "The 1 from fib(1) lands in a. fib(2) goes on at line 5 and calls fib(0), which returns 0 at once.",
  "actions": [
    { "do": "pick", "component": "fib", "positions": [2, 3] },
    { "do": "tint", "component": "fib", "positions": [4, 5], "colour": "orange", "look": "ring" },
    { "do": "frames", "component": "stack", "frames": [
      { "name": "main", "line": 8 },
      { "name": "fib", "key": "f4", "line": 4, "vars": [ { "name": "n", "value": "4" } ] },
      { "name": "fib", "key": "f3", "line": 4, "vars": [ { "name": "n", "value": "3" } ] },
      { "name": "fib", "key": "f2a", "line": 5, "vars": [ { "name": "n", "value": "2" }, { "name": "a", "value": "1" } ] },
      { "name": "fib", "key": "f0a", "vars": [ { "name": "n", "value": "0" } ], "returns": "0" } ] },
    { "do": "reveal", "component": "calltree", "positions": [1, 2, 4, 8, 9] },
    { "do": "pick", "component": "calltree", "positions": [1, 2, 4, 8, 9] },
    { "do": "tint", "component": "calltree", "positions": [1, 2, 4], "colour": "orange", "look": "ring" },
    { "do": "tint", "component": "calltree", "positions": [8, 9], "colour": "green", "look": "fill" },
    { "do": "badge", "component": "calltree", "colour": "green", "badges": [ { "part": 8, "text": "1" }, { "part": 9, "text": "0" } ] },
    { "do": "pointer", "component": "calltree", "pointers": [ { "name": "now", "index": 9 } ] },
    { "do": "count", "component": "count", "value": 5 },
    { "do": "hide", "components": ["memo", "why"] },
    { "do": "caption", "at": "stack", "text": "fib(2) picked up where it stopped: the 1 landed in a, and line 5 called fib(0)." } ] }
```

That is 14 actions for one tick of the trace, which is the strongest argument in `Limitations.md`.

### 1. One function that calls itself

Camera: fib, stack, calltree, rule.

Actions: pick fib [8]; frames `main @8`; reveal calltree []; count 0; hide memo, why; popup at calltree: "fib(4) is
defined with fib(3) and fib(2), and those with smaller ones. Before we run it: how many calls do you think it takes?"

State: the tree shows only its label, the counter 0, the stack main paused on line 8.

Teaching point: the code is the note's definition written in Python. The question makes the learner commit to a guess
that step 10 answers.

### 2. A call makes a frame

Camera: fib, stack, calltree.

Actions: pick fib [1, 2]; frames `main @8`, `fib n=4 [f4]`; reveal calltree [1]; pick calltree [1]; pointer calltree
now@1; count 1; hide memo, why; caption at stack: "Calling fib(4) pushes a frame. This n = 4 lives in that frame and
nowhere else."

Teaching point: a call is a new frame with its own copy of the parameter; main waits on line 8.

### 3. Down the left side

Camera: fib, stack, calltree.

Actions: pick fib [2]; tint fib [4] orange ring; frames `main @8`, `fib n=4 @4 [f4]`, `fib n=3 @4 [f3]`,
`fib n=2 @4 [f2a]`, `fib n=1 [f1a]`; reveal calltree [1, 2, 4, 8]; pick calltree [1, 2, 4, 8]; tint calltree [1, 2, 4]
orange ring; pointer calltree now@8; count 4; hide memo, why; popup at calltree: "Four calls of one function, four
frames, four different n. The stack is the path from the top of this tree to the call that is running."; caption at
stack: "Each waiting frame is paused on line 4, in the middle of working out a."

Teaching point: the central picture of the lesson, stack equals path. Each frame's line tag and the orange line 4 say
where it will carry on.

### 4. The base case

Camera: fib, stack, calltree.

Actions: pick fib [2, 3]; tint fib [4] orange ring; frames `main @8`, `fib n=4 @4 [f4]`, `fib n=3 @4 [f3]`,
`fib n=2 @4 [f2a]`, `fib n=1 [f1a] -> 1`; reveal calltree [1, 2, 4, 8]; pick calltree [1, 2, 4, 8]; tint calltree
[1, 2, 4] orange ring; badge calltree 8: "1"; pointer calltree now@8; count 4; hide memo, why; popup at calltree:
"1 < 2, so fib(1) returns 1 without calling anything. Without this test the stack would grow until the program
crashed."

Teaching point: the base case is what stops the descent. The stack is at its deepest here, five frames.

### 5. Back into the caller

Camera: fib, stack, calltree. Written out in full above.

Actions: pick fib [2, 3]; tint fib [4, 5] orange ring; frames `main @8`, `fib n=4 @4 [f4]`, `fib n=3 @4 [f3]`,
`fib n=2 a=1 @5 [f2a]`, `fib n=0 [f0a] -> 0`; reveal calltree [1, 2, 4, 8, 9]; pick calltree [1, 2, 4, 8, 9]; tint
calltree [1, 2, 4] orange ring and [8, 9] green fill; badge calltree 8: "1", 9: "0"; pointer calltree now@9; count 5;
hide memo, why; caption at stack: "fib(2) picked up where it stopped: the 1 landed in a, and line 5 called fib(0)."

Teaching point: a caller resumes at its own line with its own locals, and the returned value lands in its variable.
The fib(1) frame leaving and the fib(0) frame arriving at the same height is why frames need a `key`: by name alone the
stack sees the same `fib` frame and nothing moves.

### 6. A frame finishes

Camera: fib, stack, calltree.

Actions: pick fib [6]; tint fib [4] orange ring; frames `main @8`, `fib n=4 @4 [f4]`, `fib n=3 @4 [f3]`,
`fib n=2 a=1 b=0 [f2a] -> 1`; reveal calltree [1, 2, 4, 8, 9]; pick calltree [1, 2, 4, 8, 9]; tint calltree [1, 2]
orange ring and [4, 8, 9] green fill; badge calltree 8: "1", 9: "0", 4: "1"; pointer calltree now@4; count 5; hide
memo, why; popup at calltree: "fib(2) can only return a + b once both of its calls have come back. Then its frame
leaves and the stack shrinks."

Teaching point: the adding happens on the way back up; a frame's own sum is the last thing it does.

### 7. Up and down again

Camera: fib, stack, calltree.

Actions: pick fib [6]; tint fib [4] orange ring; frames `main @8`, `fib n=4 @4 [f4]`, `fib n=3 a=1 b=1 [f3] -> 2`;
reveal calltree [1, 2, 4, 8, 9, 5]; pick calltree [1, 2, 4, 8, 9, 5]; tint calltree [1] orange ring and
[2, 4, 5, 8, 9] green fill; badge calltree 8: "1", 9: "0", 4: "1", 5: "1", 2: "2"; pointer calltree now@2; count 6;
hide memo, why; caption at stack: "fib(3) got 1 from fib(2), then called fib(1) on line 5 and got 1 more. It returns 2."

Teaching point: the stack's depth rises and falls many times; it is not one trip down and one trip up. This step folds
two ticks (the call at position 5 and fib(3)'s return) into one, see `Limitations.md`.

### 8. The same work again

Camera: fib, stack, calltree.

Actions: pick fib [2]; tint fib [4, 5] orange ring; frames `main @8`, `fib n=4 a=2 @5 [f4]`, `fib n=2 @4 [f2b]`,
`fib n=1 [f1c]`; reveal calltree [1, 2, 4, 8, 9, 5, 3, 6]; pick calltree [1, 2, 4, 8, 9, 5, 3, 6]; tint calltree
[1, 3] orange ring and [2, 4, 5, 8, 9] green fill; badge calltree 8: "1", 9: "0", 4: "1", 5: "1", 2: "2"; pointer
calltree now@6; count 8; hide memo, why; popup at calltree: "fib(2) again. Its answer was worked out three steps ago,
but this frame cannot know that, so it starts from scratch."

Teaching point: repeated subproblems, seen as two identical subtrees, one finished and green, one being redone.

### 9. fib(4) is 3

Camera: fib, stack, calltree.

Actions: pick fib [6]; frames `main @8`, `fib n=4 a=2 b=1 [f4] -> 3`; reveal calltree [1, 2, 3, 4, 5, 6, 7, 8, 9];
pick calltree [1, 2, 4, 8, 9, 5, 3, 6, 7]; tint calltree [1, 2, 3, 4, 5, 6, 7, 8, 9] green fill; badge calltree
8: "1", 9: "0", 4: "1", 5: "1", 2: "2", 6: "1", 7: "0", 3: "1", 1: "3"; pointer calltree now@1; count 9; hide memo,
why; caption at stack: "The answer is built from the bottom up: every 1 at a leaf is added on the way back."

Teaching point: the badges read upward show the answer being assembled; the last fib frame leaves with 3.

### 10. Printed, and counted

Camera: calltree, count, out, why.

Actions: frames `main`; pick fib [8]; print out ["3"]; reveal calltree [1, 2, 3, 4, 5, 6, 7, 8, 9]; pick calltree
[1, 2, 4, 8, 9, 5, 3, 6, 7]; tint calltree [1, 2, 4, 5, 8, 9] green fill and [3, 6, 7] red faint; badge calltree as in
step 9; count 9; highlight count; hide memo; popup at calltree: "9 calls for fib(4), and 3 of them only redo fib(2).
Was your guess close?"

State: `why` shows for the first time (no `hide` on it).

Teaching point: the cost. Calls nearly double with each n while the stack stays shallow: time grows, memory hardly
does. This is binary search's operation count from round one, now going the wrong way.

### 11. Remember the answers

Camera: calltree, memo, why.

Actions: set memo 0: "0", 1: "1", 2: "1", 3: "2", 4: "3"; pick memo [3]; reveal calltree [1, 2, 3, 4, 5, 8, 9]; tint
calltree [1, 2, 4, 5, 8, 9] green fill and [3] blue ring; badge calltree 8: "1", 9: "0", 4: "1", 5: "1", 2: "2",
3: "1", 1: "3"; count 7; popup at calltree: "Keep each answer in memo[n] the first time it is found. The second fib(2)
becomes a lookup, its two calls never happen, and fib(n) needs about 2n calls instead of millions."

State: `memo` shows for the first time; the tree without positions 6 and 7 is the call tree with memoization.

Teaching point: memoization as "the tree you just saw, pruned", which leads into the next lesson (dynamic
programming) without new code on the board.

## Why this storyboard works within the library

- Every step is a full snapshot: the frames, the reveal, the picks, the tints, the badges, the pointer, the count and
  the hides are all restated, so jumping to any step shows the right board.
- The stack and the tree tell one story in two shapes, and the colours tie them: orange is a waiting call (an orange
  ringed node, an orange line 4 or 5 in the code, a frame with a line tag), green is a returned one.
- `calls` animates the push and the pop from the last shown stack, and with `key` it can tell a fresh fib(0) from the
  fib(1) that just left.
- The camera stays on the code, the stack and the tree for the trace, and moves to the tree, the counter and the output
  for the lesson.
- Every popup goes in the lane right of the tree and every caption under the stack, the only two places where the
  fixed sides land on empty board.
