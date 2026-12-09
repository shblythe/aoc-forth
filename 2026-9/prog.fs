[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

\ Here the circuit will be an array of string tuples (carrying addr,count)
141 constant circuit-size
circuit-size array circuit

: clear-circuit
    circuit-size 0 do
        0 0 d-tuple i circuit [!]
    loop
;

\ index while loading the circuit
0 value circuit-row-index

: process-line-p1 ( buffer count -- )
    s" " s+ d-tuple circuit-row-index circuit [!]
    1 +>circuit-row-index
;

: .circuit
    cr
    circuit-size 0 do
        i circuit [@] @tuple
        dup if
            type cr
        else
            2drop
        then
    loop
;

: get-circuit-r-c ( r c -- ch )
    swap dup circuit-size > over 0< or if
        2drop
        0
    else
        circuit [@] @tuple
        ( c row-addr row-count )
        third over >= over 0< or if
            2drop drop
            0
        else
            drop
            + c@
        then
    then
;

\ assume r,c already bounds-checked
: set-circuit-r-c ( ch r c -- )
    swap circuit [@] @tuple drop
    ( ch c row-addr )
    + c!
;

: cell-obstructed ( r c -- f )
    get-circuit-r-c
    dup 0= swap '#' = or
;

: cell-connects-left ( r c -- f )
    get-circuit-r-c
    dup '7' = over 'J' = rot '-' = or or
;

: cell-connects-right ( r c -- f )
    get-circuit-r-c
    dup 'F' = over 'L' = rot '-' = or or
;

: cell-connects-up ( r c -- f )
    get-circuit-r-c
    dup 'J' = over 'L' = rot '|' = or or
;

: cell-connects-down ( r c -- f )
    get-circuit-r-c
    dup 'F' = over '7' = rot '|' = or or
;

: cell-broken ( r c -- f )
    get-circuit-r-c
    '.' =
;

: go-right ( r c -- r c+1 ) 1+ ;
: go-left ( r c -- r c-1 ) 1- ;
: go-up ( r c -- r-1 c ) swap 1- swap ;
: go-down ( r c -- r+1 c ) swap 1+ swap ;

: cell-above-connects ( r c -- f )
    go-up cell-connects-down
;

: cell-below-connects ( r c -- f )
    go-down cell-connects-up
;

: cell-left-connects ( r c -- f )
    go-left cell-connects-right
;

: cell-right-connects ( r c -- f )
    go-right cell-connects-left
;

: cell-above-obstructs ( r c -- f )
    go-up 2dup cell-obstructed -rot
    get-circuit-r-c dup 'J' = over 'L' = rot '-' = or or or
;

: cell-below-obstructs ( r c -- f )
    go-down 2dup cell-obstructed -rot
    get-circuit-r-c dup 'F' = over '7' = rot '-' = or or or
;

: cell-left-obstructs ( r c -- f )
    go-left 2dup cell-obstructed -rot
    get-circuit-r-c dup 'J' = over '7' = rot '|' = or or or
;

: cell-right-obstructs ( r c -- f )
    go-right 2dup cell-obstructed -rot
    get-circuit-r-c dup 'L' = over 'F' = rot '|' = or or or
;

\ returns 0 if no change
: replace-broken-trace ( r c -- ch )
    2dup cell-left-obstructs -rot 2dup cell-above-obstructs -rot 2swap and if
        2drop 'F'
    else 2dup cell-right-obstructs -rot 2dup cell-above-obstructs -rot 2swap and if
        2drop '7'
    else 2dup cell-left-obstructs -rot 2dup cell-below-obstructs -rot 2swap and if
        2drop 'L'
    else 2dup cell-right-obstructs -rot 2dup cell-below-obstructs -rot 2swap and if
        2drop 'J'
    else 2dup cell-above-obstructs -rot 2dup cell-below-obstructs -rot 2swap and if
        2drop '-'
    else 2dup cell-right-obstructs -rot 2dup cell-left-obstructs -rot 2swap and if
        2drop '|'
    else 2dup cell-left-connects -rot 2dup cell-right-connects -rot 2swap and if
        2drop '-'
    else 2dup cell-above-connects -rot 2dup cell-below-connects -rot 2swap and if
        2drop '|'
    else 2dup cell-above-connects -rot 2dup cell-right-connects -rot 2swap and if
        2drop 'L'
    else 2dup cell-above-connects -rot 2dup cell-left-connects -rot 2swap and if
        2drop 'J'
    else 2dup cell-below-connects -rot 2dup cell-right-connects -rot 2swap and if
        2drop 'F'
    else 2dup cell-below-connects -rot 2dup cell-left-connects -rot 2swap and if
        2drop '7'
    else
        2drop 0
    then then then then
    then then then then
    then then then then
;

: try-broken-traces ( -- f=changed )
    \ cr
    0
    circuit-size 0 do ( j=row )
        circuit-size 0 do ( i=col )
            j i cell-broken if
                j i replace-broken-trace ?dup if
                    \ j . i .
                    \ dup emit cr
                    j i set-circuit-r-c
                    drop 1
                then
            then
        loop
    loop
;

: fix-broken-traces ( -- )
    begin
        try-broken-traces
        while
    repeat
;

d-dictionary value trace-us
s" |" 2  trace-us dictionary-add ->trace-us
s" -" 3  trace-us dictionary-add ->trace-us
s" F" 5  trace-us dictionary-add ->trace-us
s" 7" 7  trace-us dictionary-add ->trace-us
s" L" 11 trace-us dictionary-add ->trace-us
s" J" 13 trace-us dictionary-add ->trace-us

s" X" drop constant trace-ch-addr

: get-trace-us ( ch -- u )
    trace-ch-addr c!
    trace-ch-addr 1 trace-us dictionary-get
;

: position-factor ( r c -- u )
    1000 * + 1+
;

: calculate-print-cost ( -- u )
    0
    circuit-size 0 do ( j = row )
        circuit-size 0 do ( i = col )
            j i 2dup get-circuit-r-c get-trace-us -rot
            position-factor
            *
            +
        loop
    loop
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    clear-circuit
    0 ->circuit-row-index
    open-input
    ['] process-line-p1 process-input
    close-input
    fix-broken-traces
    calculate-print-cost . cr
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
