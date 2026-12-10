[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

100 constant map-size
map-size array map

5 constant num-maps
num-maps array maps
map-size d-array 0 maps [!]
map-size d-array 1 maps [!]
map-size d-array 2 maps [!]
map-size d-array 3 maps [!]
map-size d-array 4 maps [!]

: map-n ( n -- addr )
    maps [@]
;

: clear-map ( addr )
    map-size 0 do
        0 0 d-tuple i third
        [!]
    loop
    drop
;

: clear-maps
    num-maps 0 do
        i map-n clear-map
    loop
;

\ indices while loading the map
0 value map-row-index
0 value map-index

\ if we get a blank line, it's the next map
: process-line-p1 ( buffer count -- )
    dup 0= if
        1 +>map-index
        0 ->map-row-index
        2drop
    else
        s" " s+ d-tuple map-row-index map-index map-n [!]
        1 +>map-row-index
    then
;

: .map ( addr -- )
    cr
    map-size 0 do
        i over [@] @tuple
        dup if
            type cr
        else
            2drop
        then
    loop
    drop
;

: map-lines ( addr -- )
    0 swap
    map-size 0 do
        i over [@] @tuple
        if
            drop
            swap 1+ swap
        else
            drop
        then
    loop
    drop
;

: get-map-r-c ( r c map -- ch )
    -rot
    swap dup map-size > over 0< or if
        2drop drop
        0
    else
        rot [@] @tuple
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
: set-map-r-c ( ch r c map -- )
    rot swap [@] @tuple drop
    ( ch c row-addr )
    + c!
;

: is-path? ( r c map -- f )
    get-map-r-c '.' =
;

: is-robot? ( r c map -- f )
    get-map-r-c '@' =
;

: is-exit? ( r c map -- f )
    get-map-r-c '#' <>
;

: is-safety? ( r c map -- f )
    get-map-r-c 'S' =
;

: set-blocked ( r c map -- )
    >r '#' -rot r> set-map-r-c
;

: go-right ( r c map -- r c+1 map ) swap 1+ swap ;
: go-left ( r c map -- r c-1 map ) swap 1- swap ;
: go-up ( r c -- r-1 c ) rot 1- -rot ;
: go-down ( r c -- r+1 c ) rot 1+ -rot ;

: is-path-above? ( r c map -- f )
    go-up is-path?
;

: is-path-below? ( r c map -- f )
    go-down is-path?
;

: is-path-left? ( r c map -- f )
    go-left is-path?
;

: is-path-right? ( r c map -- f )
    go-right is-path?
;

: is-exit-above? ( r c map -- f )
    go-up is-exit?
;

: is-exit-below? ( r c map -- f )
    go-down is-exit?
;

: is-exit-left? ( r c map -- f )
    go-left is-exit?
;

: is-exit-right? ( r c map -- f )
    go-right is-exit?
;

: count-exits ( r c map -- u )
    >r ( r c ) ( r: map )
    0 -rot
    2dup r@ is-exit-above? if rot 1+ -rot then
    2dup r@ is-exit-below? if rot 1+ -rot then
    2dup r@ is-exit-left? if rot 1+ -rot then
    2dup r@ is-exit-right? if rot 1+ -rot then
    2drop
    r> drop
;

: take-only-exit ( r c map -- )
    3dup is-exit-above? if go-up
    else 3dup is-exit-below? if go-down
    else 3dup is-exit-left? if go-left
    else 3dup is-exit-right? if go-right
    then then then then
;

: is-dead-end? ( r c map -- f )
    3dup is-path? if ( r c map )
        count-exits 1 =
    else
        2drop drop 0
    then
;

: block-dead-end ( r c map -- )
    \ -rot ." dead end at " over . dup . cr rot
    3dup set-blocked
    take-only-exit
    3dup is-dead-end? if
        recurse
    else
        2drop drop
    then
;

: block-dead-ends ( map -- )
    map-size 0 do ( j=row )
        map-size 0 do ( i=row )
            dup j i rot is-dead-end? if
                dup j i rot block-dead-end
            then
        loop
    loop
    drop
;

: take-only-exit-and-block-behind ( r c map -- r c map )
    3dup set-blocked take-only-exit
;

: travel-to-safety ( r c map -- n=moves )
    >r 0 -rot r> ( moves r c map )
    begin
        3dup is-safety?
        0=
        while
            take-only-exit-and-block-behind
            >r rot 1+ -rot r>
    repeat
    2drop drop
;

: process-robots ( map -- n = total moves )
    0 swap ( moves map )
    map-size 0 do ( j=row )
        map-size 0 do ( j=col )
            dup j i rot is-robot? if
                dup j i rot travel-to-safety
                rot + swap
            then
        loop
    loop
    drop
;

1 value moves-product

: process-map ( map -- )
    dup block-dead-ends
    process-robots moves-product * ->moves-product
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    clear-maps
    0 ->map-index
    0 ->map-row-index
    1 ->moves-product
    open-input
    ['] process-line-p1 process-input
    close-input
    num-maps 0 do
        i map-n dup map-lines if
            process-map
        else
            drop
        then
    loop
    ." product " moves-product .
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
