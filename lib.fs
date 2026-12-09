: exec-time ( xt -- ud )
  utime 2>r
  execute
  utime 2r> d-
  cr
  d. ." us" cr
  ;

0 value fd-in
0 value fd-out
65535 constant max-line
create line-buffer max-line 2 + allot

: open-input ( addr u -- ) r/o open-file throw to fd-in ;
: open-output ( addr u -- ) w/o create-file throw to fd-out ;

: close-input ( -- ) fd-in close-file throw ;
: close-output ( -- ) fd-out close-file throw ;

: 0str->fstr ( addr -- addr u )
    0 ( addr n )
    begin
        over over + ( addr n addr+n )
        c@
    while
        1+ ( addr n+1 )
    repeat ;

: type-line ( buffer count -- )
    type cr ;

\ A word that will process an open input file using a specific word
\ Use, e.g.
\   ' type process-input
\ The word passed is of the form ( buffer count -- )
: process-input ( cfa -- )
    begin
        line-buffer max-line fd-in read-line throw
    while
        ( cfa bytes-read )
        over ( cfa bytes-read cfa )
        line-buffer -rot ( cfa line-buffer bytes-read cfa )
        execute
    repeat
    2drop ;

\ takes a string of form ( buffer count ) and returns a new string of the same form
\ starting at the passed pos (not really a *new* string, still uses the same storage).
: strmid ( buffer count pos -- buffer count )
    rot over + ( count pos buffer+pos )
    -rot - ( buffer+pos count-pos )
;

\ converts a string to a single unsigned number
: str>num ( buffer count -- u )
    0 0 2swap ( 0 0 buffer count )
    >number ( ud buffer count ) ( ud is two stack elements, least sig first )
    2drop drop
;

: num>str ( u > b c )
    ['] u. >string-execute 1- ( get rid of trailing space )
;

\ find index of next occurrence of ch in b-c
\ return -1 if no match
: strchr-index ( b c ch -- n )
    over ( b c ch c )
    swap >r -rot r> ( c b c ch )
    scan
    dup 0= if
        ( c b1 c1 )
        2drop drop -1
    else
        ( c b1 c1 )
        swap drop ( c c1 )
        -
    then
;

\ reads the next number from a string, returns the number, and the remainder of the string
: read-next-number ( b c - b1 c1 n )
    dup 0= if
        0
    else
        0 -rot 0 -rot >number
        rot drop ( convert to single )
        rot
    then
;

\ scan the string until the first digit is found, return the remainder of the string
\ decimal only!
\ if no digits found, return empty string
: skip-non-digits ( b c - b1 c1 )
    dup if
        dup -rot ( c b c ) ( if none found, use full string length as pos )
        dup 0 do
            ( c b c )
            over i + c@ ( c b c ch )
            dup '0' >= ( c b c ch ch>='0' )
            swap '9' <= ( c b c ch>='0' ch<='9' )
            and if
                rot drop i -rot ( replace initial count )
                leave
            then
        loop
        ( c2 b c )
        -rot over + ( c c2 b+c2 )
        -rot - ( b+c2 c-c2 )
    then
;

: str> ( b1 c1 b2 c2 -- f )
    2over 2over str= >r
    str< r> or 0=
;

: -array
    dup here !
    1+ cells allot
;

\ e.g. 1000 array p1
\ first element is the array size
\ returns the pointer to the size
: array
    create
    -array
;

: d-array ( n -- addr )
    here >r
    -array
    r>
;

\ e.g. 0 p1 zero-array
: zero-array ( addr -- )
    dup 1+ swap @ cells 0 fill ;

\ get ptr to array el
\ e.g. 1 p1 []
: [] ( n addr -- addr )
    swap 1+ cells +
;

\ inc array el
\ e.g. 1 p1 inc-array-el
: [+] ( n addr -- )
    [] dup @ 1+ swap !
;

\ get array el value
: [@] ( n addr -- val )
    [] @
;

\ store array el value
: [!] ( val n addr -- )
    [] !
;

: array-bounds ( addr -- addr-low addr-high ) ( inclusive! )
    dup @ 1- cells ( addr-array size-1 ) ( to make inclusive )
    swap cell + swap ( addr-table size-1 ) ( skip size )
    over + ( addr-low addr-high )
;

\ first element is num rows, second is num cols
\ e.g. rows cols array p1
: 2array
    create
    over here ! ( store rows )
    dup here cell + ! ( store cols )
    * 2 + cells allot ;

: zero-2array ( addr -- )
    dup 2 + swap dup @ 1+ @ * cells 0 fill ;

\ addressable element is at r*num_cols+c (+2)
: 2[] ( r c addr -- addr )
    dup >r cell + @ ( r c num_cols ) ( r: addr )
    rot * + ( r*num_cols+c )
    2 + cells r> ( el-index addr )
    + ;

: 2[+] ( r c addr -- )
    2[] dup @ 1+ swap !
;

: 2[@] ( r c addr -- val )
    2[] @
;

: 2[!] ( val r c addr -- )
    2[] !
;

: 3dup ( n1 n2 n3 --- n1 n2 n3 n1 n2 n3 ) third third third ;
: 4dup ( n1 n2 n3 n4 --- n1 n2 n3 n4 n1 n2 n3 n4 ) fourth fourth fourth fourth ;

\ swap values at two cell addresses
: swapcells ( addr1 addr2 -- )
    over @ ( addr1 addr2 val1 )
    over @ ( addr1 addr2 val1 val2 )
    swap rot ( addr1 val2 val1 addr2 )
    ! ( addr1 val2 )
    swap !
;

: -qchoosepivot ( addr-low addr-high -- addr-pivot )
    swap cell / swap cell / ( first convert to cells )
    + 2/
    cell * ( then back )
;

\ search from left and find first item larger than pivot
\ if none, return high index
: -qfinditemfromleft ( addr-low addr-high addr-pivot -- addr-left )
    @ ( addr-low addr-high pivotval )
    begin
        third @ ( addr-low addr-high pivotval low-val )
        fourth ( addr-low addr-high pivotval low-val addr-low )
        fourth ( addr-low addr-high pivotval low-val addr-low addr-high )
        <= -rot ( addr-low addr-high addr-low<addr-high pivotval low-val )
        over < rot ( addr-low addr-high pivotval low-val<pivotval addr-low<=addr-high )
        and while
            ( addr-low addr-high pivotval )
            rot cell + -rot ( inc. addr-low )
    repeat
    2drop ( addr-low = addr-left )
;

: -qfinditemfromright ( addr-low addr-high addr-pivot -- addr-right )
    @ ( addr-low addr-high pivotval )
    begin
        over @ ( addr-low addr-high pivotval high-val )
        fourth ( addr-low addr-high pivotval high-val addr-low )
        fourth ( addr-low addr-high pivotval high-val addr-low addr-high )
        <= -rot ( addr-low addr-high addr-low<=addr-high pivotval high-val )
        over > rot ( addr-low addr-high pivotval high-val>pivot-val addr-low<addr-high )
        and while
            ( addr-low addr-high pivotval )
            swap cell - swap ( dec. addr-high )
    repeat
    rot 2drop ( addr-high = addr-right )
;

: -qpartition ( addr-low addr-high -- addr-pivot )
    2dup -qchoosepivot ( addr-low addr-high addr-pivot )
    over over swapcells ( move the pivot to the end, out of the way )
    drop dup ( update the pivot address to point to end )
    ( copy addr low/high so we keep original bounds, but high should be 1 below now, because we moved pivot )
    >r cell - 2dup r> ( orig-addr-low orig-addr-high addr-low addr-high addr-pivot )
    begin
        third ( orig-addr-low orig-addr-high addr-low addr-high addr-pivot addr-low )
        4 pick third ( ... addr-low orig-addr-high addr-pivot )
        -qfinditemfromleft ( orig-addr-low orig-addr-high addr-low addr-high pivot-addr left-addr )
        >r  ( orig-addr-low orig-addr-high addr-low addr-high pivot-addr ) ( r: left-addr )
        4 pick third third ( orig-addr-low orig-addr-high addr-low addr-high pivot-addr orig-addr-low addr-high pivot-addr )
        -qfinditemfromright r> ( orig-addr-low orig-addr-low addr-low addr-high pivot-addr right-addr left-addr )
        2dup > while
            2dup swapcells ( swap the two numbers which are in the wrong partitions )
            >r >r ( addr-low addr-high pivot-addr ) ( r: left-addr right-addr )
            swap drop r> cell - swap ( addr-low right-addr pivot-addr ) ( r: left-addr )
            rot drop r> cell + -rot ( left-addr right-addr pivot-addr )
    repeat
    ( addr-low addr-high pivot-addr right-addr left-addr )
    dup >r
    rot swapcells ( swap left and pivot )
    drop 2drop 2drop
    r> ( pivot-addr [was left-addr] )
;

: quicksort ( addr-low addr-high )
    2dup swap - cell / 0 > if ( we're done if the partition is only <2 items )
        2dup -qpartition ( addr-low addr-high addr-pivot )
        rot over cell - ( addr-high addr-pivot addr-low addr-pivot-1 )
        recurse ( addr-high addr-pivot )
        cell + swap ( addr-pivot+1 addr-high )
        recurse
    else
        2drop
    then
;

: array-sort ( addr -- )
    array-bounds quicksort
;

1 array qtest-array
: qtest
    2 0 qtest-array [!]
    \ 6 1 qtest-array [!]
    \ 5 2 qtest-array [!]
    \ 3 3 qtest-array [!]
    \ 8 4 qtest-array [!]
    \ 7 5 qtest-array [!]
    \ 1 6 qtest-array [!]
    \ 0 7 qtest-array [!]
    cr
    \ qtest-array array-bounds 3 qtest-array [] -qfinditemfromleft @ .
    \ qtest-array array-bounds 3 qtest-array [] -qfinditemfromright @ .
    qtest-array array-sort
    8 0 do
        i qtest-array [@] .
    loop
;

: array-sum-uniq ( addr -- sum )
    array-bounds ( low-addr high-addr )
    2dup quicksort
    0 -rot
    0 -rot
    cell + swap do
        ( sum last-read )
        i @ over <> if
            i @ swap drop ( sum new-last-read )
            swap over + swap
        then
    cell +loop
    drop
;

: .cells ( low-addr high-addr -- )
    cell + swap ?do
        i @ .
    cell +loop
    cr
;

: .array ( addr )
    array-bounds
    .cells
;

\
\ * Naive set implementation
\

\ e.g. set s1
\ first element is the current size
\ second is a pointer to the allocated memory
: set ( -- set )
    create
    0 , 0 ,
;

\ dynamically allocate a set in the vocab space
: d-set ( -- set )
    here
    0 , 0 ,
;

: set-clear ( set -- )
    dup @ if
        0 over ! ( clear length )
        cell + dup @ free drop ( deallocate memory )
        0 swap ! ( clear pointer )
    else
        drop
    then
;

: set-bounds ( set -- low-addr high-addr )
    dup @ ( set size )
    swap cell + @ ( size addr )
    swap ( low-addr size )
    over + cell - ( low-addr high-addr )
;

: set-size ( set -- )
    @ cell /
;

: -set-add ( item set -- )
    dup -rot ( save set pointer for sorting later )
    dup @ ( item set curr-size )
    cell + ( item set new-curr-size )
    2dup swap !
    over cell + @ ( item set new-curr-size set-addr )
    over resize ( item set new-curr-size new-set-addr wior )
    if
        s" set can't resize" exception throw
    then
    ( item set new-curr-size new-set-addr )
    swap over ( item set new-set-addr new-curr-size new-set-addr )
    + cell - >r ( item set new-set-addr ) ( s: item-dst-addr )
    swap cell + ! ( store new addr ) ( item )
    r> !
    set-bounds quicksort
;

: set-contains ( item set -- f )
    0 -rot ( result item set )
    set-bounds cell + swap ?do
        ( result item )
        i @ over = if
            swap drop -1 swap
            leave
        then
        i @ over > if
            leave
        then
    cell +loop
    drop
;

: set-add ( item set -- )
    2dup set-contains 0= if
        -set-add
    else
        2drop
    then
;

: set-sum ( set -- sum )
    set-bounds ( addr-low addr-high )
    0 -rot ( sum addr-low addr-high )
    cell + swap ?do
        ( sum )
        i @ +
    cell +loop
;

\ make set2 the union of set1 and set2
: set-union ( set1 set2 -- )
    swap set-bounds cell + swap ?do
        i @ over set-add
    cell +loop
    drop
;

\ copy set1 to set2
: set-copy ( set1 set2 -- )
    dup set-clear
    set-union
;

\ make set3 the set consisting of all the members of set2 which don't appear in set1
: set-disjoint ( set1 set2 set3 -- )
    dup set-clear
    -rot ( set3 set1 set2 )
    set-bounds cell + swap ?do
        ( set3 set1 )
        i @ over set-contains 0= if
            over i @ swap set-add
        then
    cell +loop
    2drop
;

: .set ( set -- )
    set-bounds
    .cells
;

\
\ * Tuple implementation
\
begin-structure s-tuple ( -- u )
    field: tuple-a ( tuple -- u1 )
    field: tuple-b ( tuple -- u2 )
end-structure

: tuple
    create
    s-tuple allot
;

: d-tuple ( a b -- addr )
    here
    s-tuple allot
    ( a b here )
    dup >r
    rot over ( b here a here )
    tuple-a !
    tuple-b !
    r>
;

: .tuple ( -- addr )
    ." ( " dup tuple-a @ . ." , " tuple-b @ . ." )" cr
;

: @tuple ( addr -- a b )
    dup tuple-a @ swap tuple-b @
;


\
\ * Naive dictionary implementation
\ * Uses tuples to match string to address
\
\ Implemented as a linked list of pointers to tuple
\ tuple(
\   tuple(
\       tuple (addr-key, count-key),
\       addr-value
\   ),
\   next
\ )


: -dict-node ( key-b key-c value -- addr )
    -rot s" " s+ ( allocate new string for key )
    d-tuple ( create tuple of string )
    swap d-tuple ( create tuple of key,value )
    0 d-tuple ( create tuple of node,next )
;

: d-dictionary ( -- addr )
    0 ( 0 addr indicates an empty dictionary )
;

: -dict-node-key ( addr -- addr )
    tuple-a @ tuple-a @
;

: -dict-node-key-str ( addr -- buff count )
    -dict-node-key @tuple
;

: -dict-node-value ( addr1 -- addr2 )
    tuple-a @ tuple-b @
;

: -dict-node-next ( addr1 -- addr2 )
    tuple-b @
;

: -dict-node-set-next ( addr-next addr-node -- )
    tuple-b !
;

: -dict-node-set-value ( value addr-node -- )
    tuple-a @ tuple-b !
;

: .dict-node ( addr-node -- )
    dup -dict-node-key-str type ."  -> " -dict-node-value . cr
;

: .dict ( dict -- )
    begin
        ?dup
        while ( dict != 0 )
            dup .dict-node
            -dict-node-next
    repeat
;

\ searches the dictionary for the key, if found f=true and
\ addr-tuple points to the tuple(key,value) else
\ f=false, and addr-entry contains the last entry *before* where
\ this one would sit, or 0 if it should sit first in the list.

\ 1. set prev-key to 0
\ 2. 
: -dictionary-find ( addr-srch-key dict -- addr-entry f )
    0 -rot ( prev-node addr-srch-key dict )
    begin
        dup 0<> if ( prev-node addr-srch-key dict )
            over @tuple ( prev-node addr-srch-key dict srch-b srch-c )
            third -dict-node-key-str ( prev-node addr-key dict srch-b srch-c dict-b dict-c )
            str>
        else
            0
        then
        while
            rot drop dup -rot ( set prev-node to current )
            -dict-node-next
    repeat
    ( prev-node addr-srch-key dict )
    dup 0= if
        drop drop 0
    else
        over @tuple third -dict-node-key-str str= if
            rot drop swap drop -1
        else
            drop drop 0
        then
    then
;

: dictionary-find ( srch-key srch-count dict -- addr-entry f )
    -rot d-tuple swap -dictionary-find
;

: dictionary-get ( srch-key srch-count dict -- addr-entry f )
    dictionary-find
    if
        -dict-node-value
    else
        drop 0
    then
;

\ Adds a node to the dictionary, or updates an existing node
\ returns the address of the dictionary (it may move if our new node becomes the first!)
: dictionary-add ( addr-key count-key value dict -- dict )
    >r -dict-node r> ( node dict )
    over -dict-node-key ( node dict node-key )
    over -dictionary-find ( node dict found-node f=found )
    if
        ( node found )
        ( node dict found-node )
        rot -dict-node-value ( dict found-node new-value )
        swap -dict-node-set-value
        ( dict )
    else
        ( node not found )
        ?dup 0= if
            ( insert at start )
            ( node dict )
            over ( node dict node )
            -dict-node-set-next
            ( node ) ( new head )
        else
            ( insert after found node )
            ( node dict found-node )
            rot ( dict found-node node )
            over -dict-node-next ( dict found-node node next-node )
            over -dict-node-set-next ( dict found-node node )
            swap -dict-node-set-next ( dict )
        then
    then
;

