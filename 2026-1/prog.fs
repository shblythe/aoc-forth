s" ../lib.fs" included

: array
    create cells allot
    does> ( n -- addr ) swap cells + ;

: zero-array ( n-addr n -- )
    cells 0 fill ;

: inc-array-el ( n-addr -- )
    dup @ 1+ swap !
;

\ get ptr to array el
: array-el ( n 0-addr -- addr )
    swap cells +
;

: index-of-max-el ( 0-addr size -- n1 )
    0 -rot ( 0 0-addr size )
    0 -rot ( 0 0 0-addr size )
    0 do
        ( max-index max-val 0-addr )
        dup i swap ( max-index max-val 0-addr i 0-addr )
        array-el @ dup ( max-index max-val 0-addr curr-val curr-val )
        fourth ( max-index max-val 0-addr curr-val curr-val max-val )
        > if
            ( max-index max-val 0-addr curr-val )
            rot drop swap ( max-index curr-val 0-addr )
            rot drop i -rot ( i curr-val 0-addr )
        else
            drop ( max-index max-val 0-addr )
        then
    loop
    2drop ( max-index )
;

: index-of-min-n0-el ( 0-addr size -- n1 )
    0 -rot ( 0 0-addr size )
    0 -rot ( 0 0 0-addr size )
    0 do
        ( min-index min-val 0-addr )
        dup i swap ( min-index min-val 0-addr i 0-addr )
        array-el @ dup ( min-index min-val 0-addr curr-val curr-val )
        fourth ( min-index min-val 0-addr curr-val curr-val min-val )
        dup 0= ( min-index min-val 0-addr curr-val curr-val min-val min-val==0 )
        -rot < ( min-index min-val 0-addr curr-val min-val==0 curr-val<min-val )
        or ( min-index min-val 0-addr curr-val [min-val==0 || curr-val<min-val] )
        over 0<> and if \ (min-val==0 || curr-val<min-val) && curr-val!=0
            ( min-index min-val 0-addr curr-val )
            rot drop swap ( min-index curr-val 0-addr )
            rot drop i -rot ( i curr-val 0-addr )
        else
            drop ( min-index min-val 0-addr )
        then
    loop
    2drop ( min-index )
;

\ Find the top n1 elements in an array
\ This is destructive - it finds the top 3 indices by setting each to 0 as it finds it
: rank-array ( n1 0-addr size - u1 u2 .. un )
    rot 0 do
        ( 0-addr size )
        2dup index-of-max-el ( 0-addr size un )
        dup fourth array-el 0 swap ! ( zero the element )
        -rot ( un 0-addr size )
    loop
    2drop ( u1 u2 .. un )
;

\ Find the bottom n1 non-zero elements in array
\ Destructive, as above
: bottom-n0-rank-array ( n1 0-addr size - u1 u2 .. un )
    rot 0 do
        ( 0-addr size )
        2dup index-of-min-n0-el ( 0-addr size un )
        dup fourth array-el 0 swap !
        -rot
    loop
    2drop
;

1000 array p1

: process-line ( buffer count -- )
    str>num p1 inc-array-el
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    0 p1 1000 zero-array
    cr
    open-input
    ['] process-line process-input
    3 0 p1 1000 rank-array
    * * .
    close-input
;

: calculate-part2 ( buffer count -- )
    0 p1 1000 zero-array
    cr
    open-input
    ['] process-line process-input
    3 0 p1 1000 bottom-n0-rank-array
    * * .
    close-input
;
