[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

\ Implement the grid as an array of sets
\ mapping node -> { connected nodes }
\ We'll use 2026 as max index for input - that's the max in the input
2027 constant grid-size
\ 10 constant grid-size

grid-size array grid
: init-grid
    grid-size 0 do
        d-set i grid [!]
    loop
;
init-grid

: clear-grid ( -- )
    grid-size 0 do
        i grid [@] set-clear
    loop
;

: list-grid
    cr
    grid-size 0 do
        i grid [@]
        dup set-size if
            i . ."  -> " .set
        else
            drop
        then
    loop
;

set all-points
set visited-points
set starting-points
set next-starting-points
set neighbouring-points
set final-set

: process-line-p1 ( buffer count -- )
    read-next-number dup all-points set-add
    -rot ( src b c ) ( get the source node )
    begin
        skip-non-digits
        dup while ( any string left? )
            read-next-number dup all-points set-add
            ( src b c dst )
            fourth ( src b c dst src )
            2dup grid [@] set-add
            swap grid [@] set-add
    repeat
    2drop drop
;

\ corners are the nodes in the grid which have exactly two neighbours
: add-corners-to-set ( set -- )
    grid-size 0 do
        i grid [@] set-size 2 = if
            i over set-add
        then
    loop
    drop
;

\ given set1, a set of nodes, fill set2, the set of neighbours of those nodes
: find-neighbours ( set1 set2 -- )
    dup set-clear
    swap set-bounds cell + swap do
        ( set2 )
        i @ grid [@] set-bounds cell + swap do
            i @ over set-add
        cell +loop
    cell +loop
    drop
;

\ Takes a filename, calculates the answer to part 1 and displays it
\ The logic here is that if the grid is a square, we can start in the corners
\ and work our way in via the neighbours, and when we've visited every node
\ except 1, that node must be in the centre.
: calculate-part1 ( buffer count -- )
    clear-grid
    all-points set-clear
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
    visited-points set-clear
    starting-points set-clear
    starting-points add-corners-to-set
    begin
        all-points set-size visited-points set-size - 1 >
        while
            starting-points neighbouring-points find-neighbours
            visited-points neighbouring-points next-starting-points set-disjoint
            starting-points visited-points set-union
            next-starting-points starting-points set-copy
    repeat
    visited-points all-points final-set set-disjoint
    ." Centre node: " final-set .set
;

: process-line-p2 ( buffer count -- )
    type cr
;

: calculate-part2 ( buffer count -- )
    cr
    open-input
    ['] process-line-p2 process-input
    close-input
;
