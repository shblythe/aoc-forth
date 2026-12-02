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

\ e.g. 1000 array p1
: array
    create cells allot
    does> ( n -- addr ) swap cells + ;

\ e.g. 0 p1 zero-array
: zero-array ( n-addr n -- )
    cells 0 fill ;

\ e.g. 1 p1 inc-array-el
: inc-array-el ( n-addr -- )
    dup @ 1+ swap !
;

\ get ptr to array el
\ e.g. 1 0 p1 array-el
: array-el ( n 0-addr -- addr )
    swap cells +
;

