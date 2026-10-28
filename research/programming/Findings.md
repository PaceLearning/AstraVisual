# Programming on AstraVisual boards: findings

## How programming is taught on a board

Programming is taught by tracing. A learner does not understand a loop by reading it; they understand it by watching
the line pointer move, the variables change and the output grow, one tick at a time, until they can predict the next
tick themselves. Almost every concept from "what is a program" to "why is this O(n log n)" comes down to the same
picture: some code on the left, some state on the right, and a reveal that advances both together.

The library's model fits this well, with one rule the author must follow. Effects are per step and are cleared when
the step changes, and a view with no effect shows its spec. So a trace is a sequence of snapshots: the component's
spec is the state before the program runs, and every step carries the whole state it wants shown (every variable,
every pointer, every frame). A step never says "add one to i"; it says "i is 3 now". This is a feature for teaching:
a learner can jump to any step and the board is right, and the author cannot get out of sync. It costs some
repetition in the JSON, which the pieces requested below are designed to keep short (one action carries the whole
snapshot for one component).

A view keeps living across steps (the board only changes its parameters), so a view can remember what it last showed
and animate from there to the new snapshot: a pointer slides from index 4 to index 7, a changed variable flashes,
a new frame slides onto the stack. The author writes snapshots; the learner sees motion.

Existing pieces that already carry most of the load:

- `code` with `pick` is the line pointer. Picking one line is "we are here"; picking two is "this condition and the
  branch it took".
- `array` with `pick` tints cells. Its indexes are shown from 0, which is what code uses.
- `window` of kind terminal is the output. `type` types it out.
- `popup`, `caption`, `banner`, `point`, `number` are the teacher's voice beside a component.
- `highlight`, `glow`, `mark`, `strike`, `shake` carry judgement: right, wrong, gone, rejected.
- `diamond` is a condition, `card` is a box of anything, `arrow` is flow, `stack` is a pile, `table` is a lookup,
  `bars` is a chart of sizes, `counter` with `count` is a tally of operations.
- `camera` does the narrowing: frame the code and the array during the loop, then pull back to the whole picture.

What is missing is state that a step can set: variables with values, pointers over an array, a call stack with
frames, nodes with links, a terminal that grows. Those are the requests in `Requests.md`.

## The zero to hero path in twelve stages

### Stage 1: What a program is

Concept: a program is a list of instructions a machine follows in order, reading input and writing output. The
learner must see that order matters, that the machine does exactly what is written, and that nothing happens until
the line is reached.

Picture: a short program on the left (three or four lines), a terminal on the right, a line pointer walking down
the code while the terminal grows one line per step. A `person` typing input and an `arrow` from the terminal back
into the code for the input line.

Existing pieces: `code` with `pick` (the line pointer), `window` terminal with `type`, `person`, `arrow`, `popup`.

New pieces: `print` on the terminal, so the output grows line by line instead of being typed from scratch each
step. Without it every step must be a whole new window body typed out again.

### Stage 2: Variables and memory

Concept: a variable is a named box in memory holding one value; assignment puts a value in, reassignment replaces
it; reading copies it out. The learner must see that `x = x + 1` reads then writes, and that the old value is gone.

Picture: code with `x = 5`, `y = x`, `x = x + 1`; a table of named boxes beside it whose values change as the line
pointer moves, the changed box flashing; under that, the same boxes as a row of memory cells with addresses, so the
learner sees that the name is a label on a cell.

Existing pieces: `code` with `pick`, `array` as memory cells (items are the values, the label says "memory"),
`popup` for the teaching point ("the right side is computed first, then stored").

New pieces: `vars` (a table of name, value and type) and `set` (a step action carrying new values that both `vars`
and `array` react to, flashing what changed).

### Stage 3: Types and expressions

Concept: every value has a type, operators mean different things on different types, expressions are evaluated
inside out. The learner must see `"3" + "4"` give `"34"` and `3 + 4` give `7`, and see `2 * (3 + 4)` reduce in two
steps.

Picture: a `table` of types with examples; a `vars` table where the type column changes with the value; an
expression reduced one step at a time as a `vars` row called "expr" set per step, or as several `text` components
shown by `appear` in turn.

Existing pieces: `table`, `text` with `appear`, `callout` of kind warning for the classic trap, `mark` cross on the
wrong one.

New pieces: `vars` with its type column and `set`.

### Stage 4: Branches and loops

Concept: control flow. A branch chooses one of two paths from a condition; a loop repeats a body while a condition
holds, and the trace is the same lines again with different state. The learner must see the condition evaluated
with real values, the jump taken, and the loop counter climb until the condition fails.

Picture: code on the left with a `while` loop; a `vars` table on the right; a `diamond` holding the condition with a
`popup` saying "3 < 5, true" each time it is checked; a `counter` of iterations. Each step picks the current line and
sets the variables. The last steps show the condition false and the pointer leaving the loop.

Existing pieces: `code` with `pick` (pick two lines to show the condition and the branch it took), `diamond`,
`counter` with `count`, `popup`, `glow` green on the diamond when true and red when false.

New pieces: `vars` and `set`. This is the stage where the step count explodes (every line of every iteration), see
`Limitations.md` on sequencing within a step.

### Stage 5: Functions and the call stack

Concept: a function is a named piece of code with its own variables; calling it pushes a frame with the arguments,
returning pops it and hands a value back to the caller. The learner must see that locals live in the frame, that two
calls of the same function have two frames, and that the caller's variables are untouched.

Picture: two code boxes (the caller and the function), a call stack drawn as a pile of frames growing upward, each
frame with its function name and its locals, and the caller's `vars`. Steps: pick the call line, push the frame with
the arguments, pick lines inside the function while the frame's locals change, pop the frame showing the returned
value sliding back into the caller's variable.

Existing pieces: `code` with `pick`, `arrow` from the call to the function. `stack` is close but its layers are
fixed text and it cannot grow.

New pieces: `calls` (a call stack whose frames and their locals a step sets with its `frames` action), `vars`, `set`.

### Stage 6: Recursion

Concept: a function that calls itself; each call has its own frame; the stack grows until a base case, then unwinds
and each frame finishes its work with the value it got back. The learner must see the stack at its deepest, then the
returns coming back one by one.

Picture: `factorial(4)` on the left; `calls` showing four frames with n = 4, 3, 2, 1; then the frames popping with
"returns 1", "returns 2", "returns 6", "returns 24". A second picture for fibonacci as a tree of calls shows the
repeated work.

Existing pieces: `code` with `pick`, `counter` counting calls.

New pieces: `calls` with `frames` (each frame may carry a "returns" value shown before it leaves), `tree` with `pick`
to light up the repeated subtrees.

### Stage 7: Arrays, strings, stacks, queues, linked lists

Concept: the basic containers and the cost of their operations. Array: contiguous cells reached by index, insertion
in the middle shifts everything. String: an array of characters. Stack: push and pop at one end. Queue: enqueue at
one end, dequeue at the other, pointers head and tail. Linked list: nodes with a value and a next pointer, insertion
is relinking, finding is walking.

Picture: an `array` with `pointer` names over it (i, head, tail); a `set` moving values when something shifts; a
`chain` of nodes with next arrows and a null end, with a `pointer` named cur walking along it; a `stack` for the LIFO
idea.

Existing pieces: `array` with `pick`, `stack` with `pick`, `arrow`, `tag` for "null".

New pieces: `pointer`, `set` on arrays, `chain`. Insertion into a linked list needs a node to be hidden until its
step and the next arrows to change where they point; `hide` is requested for the first, the second is in
`Limitations.md`.

### Stage 8: Hash maps, trees, graphs

Concept: a hash map turns a key into a bucket index, so lookup is one step; collisions share a bucket. A tree is nodes
with children, a binary search tree keeps smaller on the left; a graph is nodes with edges in any shape, and visiting
it needs a "seen" set.

Picture: a hash map as a `table` of buckets (index, keys) with an `arrow` from a key card through a "hash" `diamond`
to its row, `pick` on the row. A `tree` whose nodes light up in visit order. A graph as `circle` components and `line`
components, with `highlight` on the edges walked and a `vars` table for the seen set and the queue.

Existing pieces: `table` with `pick`, `diamond`, `arrow`, `circle`, `line`, `highlight`, `array` as the queue.

New pieces: `tree` (nodes with children drawn top down, reacting to `pick` in visit order, `pointer` and `set`),
`vars`, `set`, `pointer`.

### Stage 9: Algorithms traced on data: searching, sorting, traversals

Concept: an algorithm is a procedure traced on data, and the trace is the proof it works. Linear search, binary
search, bubble and selection sort, insertion sort, depth first and breadth first traversal.

Picture: code on the left, an `array` with two or three named pointers, the `vars` table, a tally of comparisons.
A sorting step sets the array's cells to their new order while the two swapped cells flash. A traversal picks tree
nodes in order with the visit number shown on each.

Existing pieces: `code` with `pick`, `array` with `pick`, `counter` with `count`, `bars` with `pick` for a sort on
heights.

New pieces: `pointer`, `set` on arrays, `tree`, `print` on the terminal for what the algorithm outputs. This is the
richest stage and the one chosen for the mockup below.

### Stage 10: Complexity

Concept: count the operations as a function of the input size; constant, logarithmic, linear, quadratic. The learner
must see that the count grows differently, not just be told the names.

Picture: the same search traced on 10 then 100 then 1000 items with the `counter` of comparisons stopping at 4, 7, 10
for binary search and 10, 100, 1000 for linear; a `bars` chart of operations by size; a `table` of n against each
growth; a `text` with the formulas written plainly.

Existing pieces: `counter` with `count`, `bars` with `pick`, `table` with `pick`, `text`, `callout`.

New pieces: none strictly. `vars` helps for the n and count pair.

### Stage 11: Objects, references and values

Concept: a value type is copied on assignment; a reference type is shared, so a change through one name shows through
the other. Mutability. This is where `b = a; b.append(1)` surprises the learner.

Picture: two `vars` rows a and b; for a value type, two separate boxes with the same number; for a reference type,
both names holding an arrow to the same `card` or `array` on the heap, and a `set` on that one array changing what
both names see. Objects as `card` pieces with their fields as a `vars` table beside them.

Existing pieces: `card`, `array`, `arrow`, `frame` labelled "the heap" around the objects, `strike` on the stale
copy.

New pieces: `vars`, `set`. The references drawn as arrows cannot be retargeted per step (`Limitations.md`), so a
rebinding needs two arrows with the old one struck, or the new one revealed with `hide` lifted.

### Stage 12: The world around the program: concurrency, the web, git, debugging

Concept: more than one thing happening at once (two threads interleaving on a shared counter, the lost update); a
browser sending a request and a server answering (method, path, status, body); git as a chain of commits with
branches that fork and merge; debugging as the same trace the learner has been doing, now done with a breakpoint and
a watch window.

Picture: two code boxes side by side as two threads with one shared `vars` table, steps alternating which thread's
line is picked; the demo board's browser, server and database with a `window` showing the request and the response
text; commits as a `chain` of nodes with branch names as `pointer`s; the debugger picture is a code box with a
picked line, a `vars` watch and a `calls` stack, which the learner now recognises.

Existing pieces: `card`, `arrow`, `window`, `code` with `pick`, `icon`.

New pieces: `vars`, `calls`, `chain` with `pointer` (branches are pointers to commits, which is the one picture that
makes git click).

## Pieces by stage

| Piece | Kind | Stages |
| --- | --- | --- |
| vars | component | 2, 3, 4, 5, 6, 8, 9, 10, 11, 12 |
| set | step action | 2, 3, 4, 7, 8, 9, 11, 12 |
| pointer | step action | 7, 8, 9, 12 |
| calls | component with its frames action | 5, 6, 12 |
| chain | component | 7, 12 |
| print | step action | 1, 9 |
| tree | component | 6, 8, 9 |
| hide | step action | 7, 11 |

## The mockup lesson: binary search, traced

One concept: binary search on a sorted array, traced for one target. It is from stage 9 and it exercises the core
tracing pieces: a line pointer over code, named pointers over an array, variables that change, output that appears.
Eight steps.

### The board

Canvas 1400 by 760. Positions are top left corners in board units.

| id | type | at | size | fields |
| --- | --- | --- | --- | --- |
| search | code | 60, 60 | 440 x 300 | title `search.py`, language `python`, the code below |
| a | array | 560, 110 | 600 x 110 | items `["2","5","8","12","16","23","38","56","72","91"]`, label `a, sorted`, colour blue |
| state | vars | 560, 300 | 300 x 170 | items lo, hi, mid, target with values `""`, `""`, `""`, `23`, colour orange |
| out | window | 900, 300 | 300 x 170 | kind terminal, title `python`, body `search(a, 23)` |
| why | callout | 560, 520 | 640 x 90 | kind tip, text `Every round throws away half of what is left, so ten items take at most four rounds.` |
| goal | note | 1200, 110 | 160 x 120 | text `Find 23 and return its index.`, colour yellow |

The code:

```
def search(a, target):
    lo, hi = 0, len(a) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if a[mid] == target:
            return mid
        if a[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1
```

Line numbers: 1 def, 2 lo hi, 3 while, 4 mid, 5 if equal, 6 return mid, 7 if less, 8 lo up, 9 else, 10 hi down,
11 return -1.

Pointers use the array's own indexes, counting from 0 like the numbers under the cells. `pick` on the array counts
from 1 like every pick, so cell index 4 is pick position 5.

### The steps

Every step restates the pointers and the variables it wants shown, because effects do not carry over. A step that
omits `pointer` shows no pointers; a step that omits `set` shows the spec's values.

1. The problem. Camera: search, a, goal. Actions: highlight a; pick search [1]; popup at a: "The array is sorted.
   That is the whole trick: if the middle is too small, nothing to its left can be the answer either." Teaching
   point: the precondition, said before any code runs.

2. Set the bounds. Camera: search, a, state. Actions: pick search [2]; pointer a with lo at 0 and hi at 9; set state
   lo 0, hi 9, target 23; caption at state: "lo and hi bracket the cells that could still hold 23: all of them, for
   now." Teaching point: variables are a snapshot of where the search is.

3. Pick the middle. Camera: search, a, state. Actions: pick search [3, 4]; pointer a with lo 0, mid 4, hi 9; set state
   lo 0, hi 9, mid 4, target 23; pick a [5]; popup at state: "(0 + 9) // 2 is 4. Integer division drops the half."
   Teaching point: the condition on line 3 was true (0 <= 9), so the body runs; mid is computed from lo and hi.

4. Compare. Camera: search, a, state. Actions: pick search [5, 7]; pointer a with lo 0, mid 4, hi 9; set state lo 0,
   hi 9, mid 4, target 23; pick a [5]; caption at a: "a[4] is 16. Not 23, and smaller. So 23 cannot be at mid or
   anywhere left of it." Teaching point: one comparison tells us about five cells at once.

5. Move lo up. Camera: search, a, state. Actions: pick search [8]; pointer a with lo 5, hi 9; set state lo 5, hi 9,
   mid 4, target 23; pick a [1, 2, 3, 4, 5]; popup at a: "lo jumps to mid + 1. The left half is gone; the tinted
   cells will never be looked at again." Teaching point: the pointer moves, the variable table shows the same change.

6. Second round. Camera: search, a, state. Actions: pick search [4, 7, 10]; pointer a with lo 5, mid 7, hi 6; set
   state lo 5, hi 6, mid 7, target 23; pick a [8]; popup at state: "mid is (5 + 9) // 2, so 7. a[7] is 56, too big,
   so hi becomes mid - 1, which is 6." Teaching point: the same lines run again with new values; that is what a loop
   is. Two cells are left.

7. Found. Camera: search, a, state. Actions: pick search [4, 5, 6]; pointer a with lo 5, mid 5, hi 6; set state lo 5,
   hi 6, mid 5, target 23; pick a [6]; glow a green; mark state check; caption at a: "mid is (5 + 6) // 2, so 5, and
   a[5] is 23. Return 5." Teaching point: the loop ends by returning from inside it, not by the condition failing.

8. The answer and the count. Camera: search, out, why. Actions: print out with lines ["5"]; highlight why; pick search
   [6]; popup at out: "Three rounds for ten items. A straight scan would have taken six, and for a million items,
   binary search needs about twenty rounds." Teaching point: the first taste of complexity, which stage 10 picks up.

### Why this storyboard works within the library

- Every step is a complete snapshot: `pointer` gives all pointers, `set` gives all four variables. The view can
  animate the change from the last step (lo sliding from 0 to 5, the lo row flashing) because it remembers what it
  last showed, but the JSON never depends on the previous step.
- The line pointer is `pick`, which exists. Picking two or three lines reads as "the condition and the branch it took".
- The array's `pick` and the callouts carry the comparison; nothing has to move on the canvas.
- The camera narrows to code, array and variables for the trace and pulls back for the lesson.
- The step views are placed on fixed sides: popups go right of the array (there is room from x 1160 to the edge),
  captions go under the array (the vars table starts at y 300, which leaves 80 units) and under the vars table. If
  a popup at `state` collides with `out`, move `out` to y 520 and `why` to y 640.
