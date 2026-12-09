[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

0 constant known
1 constant relative
2 constant between

\ Ideas on how to solve.
\ Store the location instructions as a map from location to instruction.
\ Each instruction is one of the following tuples:
\ (known, (x,y))
\ (relative, (location, (+x, +y)))
\ (between, (location1, location2))

: process-line-p1 ( buffer count -- )
    type cr
;

: process-line-p2 ( buffer count -- )
    type cr
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
;

: calculate-part2 ( buffer count -- )
    cr
    open-input
    ['] process-line-p2 process-input
    close-input
;
