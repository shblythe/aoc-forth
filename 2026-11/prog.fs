[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

\ Moves along a string to the next word, spaces delimit
: skip-word ( buffer count -- b1 c1 )
    \ ." skip-word" .s cr
    begin
        over c@ 32 <> over 0> and
        while
            1- swap 1+ swap
    repeat
    begin
        over c@ 32 = over 0> and
        while
            1- swap 1+ swap
    repeat
;

\ Finds the length of the current word, to next space or end of string
: len-word ( buffer count -- u )
    0 -rot
    begin
        over c@ 32 <> over 0> and
        while
            rot 1+ -rot
            swap 1+ swap
            1-
    repeat
    2drop
;

: get-operator ( buffer count -- b1 c1 )
    skip-word
    skip-word
    skip-word
    drop 1
;

: get-operand ( buffer count -- b1 c1 )
    skip-word skip-word
    over c@ 'a' = if
        skip-word
        skip-word
    then
    2dup len-word swap drop
;

: get-condition-operator ( buffer count -- b1 c1 )
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    dup 0<> if
        drop 1
    then
;

: get-condition-operand ( buffer count -- b1 c1 )
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    skip-word
    2dup len-word swap drop
;

: get-expression ( buffer count -- )
    2dup get-condition-operator dup if
        ." dup "
        2over get-condition-operand type
        space
        type
        space
    else
        ." 1 "
        2drop
    then
    ." dup 0= abs swap abs third "
    2dup get-operand type
    space
    ." swap "
    space
    get-operator type
    space
    ." * -rot * +"
;

2026 value id

: process-line-p1 ( buffer count -- )
    ['] get-expression $tmp
    \ 2dup type cr
    id -rot
    evaluate
    ->id
    \ id . cr
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    2026 ->id
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
    id . cr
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
