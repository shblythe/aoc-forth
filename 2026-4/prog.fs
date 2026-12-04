s" ../lib.fs" included

\ workspace of current instruction set
25000 array instrs
\ number of instructions in current set
0 value instrc

: instr@ ( instr-offset -- )
    instrc mod instrs [@]
;

: instr! ( instr instr-offset -- )
    instrc mod instrs [!]
;

: set-instrs ( buffer count -- )
    dup ->instrc
    0 do
        dup i + c@ i instr!
    loop
    drop
;

0 value validate-count

\ validate current instruction against a char
\ If they're equal, or char is '?', then they're valid.
\ Otherwise invalid.
\ If instr is '?' but char isn't, then they're valid, but
\ but we have to update the instr to be this char for rest
\ of test
: validate-instr ( instr-index char -- f )
    over instr@ ( instr-index char instr )
    over over = ( instr-index char instr instr==char )
    third '?' = ( instr-index char instr instr==char char=='?' )
    or if
        2drop drop
        -1
    else
        '?' = ( instr-index char instr=='?' )
        if
            swap instr!
            -1
        else
            2drop 0
        then
    then
    1 +>validate-count
;

\ validate current instruction set against the string
: validate-instrs ( buffer count -- f )
    -1 -rot ( -1 buffer count )
    0 do
        ( -1 buffer )
        dup i + c@ ( -1 buffer curr-char )
        i ( -1 buffer curr-char curr-instr-index )
        swap validate-instr 0= if
            ( -1 buffer )
            swap drop 0 swap ( 0 buffer )
            leave
        then
    loop
    drop
;

: remove-preceding-wilds ( buffer count -- buffer count )
    dup 1 > if
        over c@ '?' = if
            1- swap
            1+ swap
            recurse
        then
    then
;

: calc-instructions ( buffer count -- )
    remove-preceding-wilds
    dup 1+ 1 do
        over i set-instrs
        2dup validate-instrs if
            i leave
        then
    loop
    -rot 2drop
;

0 value total-instructions

: process-line-p1 ( buffer count -- )
    calc-instructions
    +>total-instructions
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    0 ->validate-count
    0 ->total-instructions
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
    total-instructions .
    validate-count .
;

\ workspace to store concatenated string
create barcode 25000 allot
0 value barcode-index

: process-line-p2 ( buffer count -- )
    swap over ( count src count )
    barcode barcode-index + ( count src count dst )
    swap cmove ( count )
    +>barcode-index
;

: calculate-part2 ( buffer count -- )
    0 ->barcode-index
    0 ->validate-count
    cr
    open-input
    ['] process-line-p2 process-input
    close-input
    barcode barcode-index
    calc-instructions .
    validate-count .
;
