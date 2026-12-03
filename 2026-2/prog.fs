s" ../lib.fs" included

0 value distance
0 value pos

0 constant r
1 constant o
2 constant y
3 constant g
4 constant b
5 constant v

\ Travel to a new position
\ Increases distance and updates pos
: travel ( newpos -- )
    dup pos = if
        6 +>distance
    then
    dup pos > if
        dup pos - +>distance
    then
    dup pos < if
        dup pos - 6 + +>distance
    then
    ->pos
;

\ Each character represents a new journey
\ evaluate runs e.g. "r" to produce the constant value 0
: process-char-p1 ( addr -- )
    1 evaluate
    travel
;

: process-line-p1 ( buffer count -- )
    0 do
        i over + process-char-p1
    loop
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    0 ->distance
    0 ->pos
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
    distance .
;

6 array counts

: process-char-p2 ( buffer -- )
    1 evaluate
    counts [+]
;

\ count how many there are of each character
: process-line-p2 ( buffer count -- )
    0 do
        i over + process-char-p2
    loop
;

\ this is the order which will provide the greatest distance
6 array order
r 0 order [!]
v 1 order [!]
b 2 order [!]
g 3 order [!]
y 4 order [!]
o 5 order [!]

: process-rearranged ( -- )
    \ for each node colour in order
    6 0 do
        \ if there any nodes of this colour
        i order [@] counts [@] dup 0<> if
            \ first make the journey from the current pos to the first one
            i order [@] travel
            \ then make the rest of the journeys to nodes of this colour
            1- 6 * +>distance
        then
    loop
;

: calculate-part2 ( buffer count -- )
    counts zero-array
    0 ->distance
    0 ->pos
    cr
    open-input
    ['] process-line-p2 process-input
    process-rearranged
    close-input
    distance .
;
