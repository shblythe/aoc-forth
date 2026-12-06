[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included
decimal

: str-append ( b1 c1 b2 c2 -- b c )
    2swap ( b2 c2 b1 c1 )
    dup 1 = third c@ '0' = and if
        2drop ( b2 c2 )
    else
        2swap s+
    then
;

: str-mult ( b c u -- b c )
    -rot str>num * num>str
;

: str-div ( b c u -- b c )
    -rot str>num swap / num>str
;

( actually creates a new string with the replacements )
( otherwise s" 0" gets replaced with s" 2", for example, everywhere! )
: str-replace ( b c c1 c2 -- b c )
    2swap ( c1 c2 b c )
    dup >r ( c1 c2 b c ) ( r: c )
    0 do
        ( c1 c2 b )
        dup i + c@ ( c1 c2 b ch )
        fourth = if
            ( c1 c2 b )
            over ( c1 c2 b c2 )
            over i + c!
        then
    loop
    ( c1 c2 b ) ( r: c )
    rot drop
    swap drop
    r>
;

: [9] ( buffer count -- buffer count )
    s" 9" str-append
;

: [8] ( buffer count -- buffer count )
    s" 8" str-append
;

: [*9] ( buffer count -- buffer count )
    9 str-mult
;

: [*7] ( buffer count -- buffer count )
    7 str-mult
;

: [*5] ( buffer count -- buffer count )
    5 str-mult
;

: [/2] ( buffer count -- buffer count )
    2 str-div
;

: [1->9] ( buffer count -- buffer count )
    '1' '9' str-replace
;

: [0->2] '0' '2' str-replace ;

: [oct] ( buffer count -- buffer count )
    str>num 8 base ! num>str decimal
;

: [bksp] ( buffer count -- buffer count )
    dup 2 < if
        2drop s" 0"
    else
        1-
    then
;

6 constant num-buttons-eg
num-buttons-eg array buttons-eg
' [9] 0 buttons-eg [!]
' [*9] 1 buttons-eg [!]
' [/2] 2 buttons-eg [!]
' [1->9] 3 buttons-eg [!]
' [oct] 4 buttons-eg [!]
' [bksp] 5 buttons-eg [!]

num-buttons-eg num-buttons-eg num-buttons-eg * * array results-eg

9 constant num-buttons
num-buttons array buttons
' [oct] 0 buttons [!]
' [bksp] 1 buttons [!]
' [0->2] 2 buttons [!]
' [*7] 3 buttons [!]
' [9] 4 buttons [!]
' [/2] 5 buttons [!]
' [8] 6 buttons [!]
' [1->9] 7 buttons [!]
' [*5] 8 buttons [!]

num-buttons num-buttons num-buttons * * array results



0 value result-index

: calc-results-p1 ( button-count button-array result-array )
    0 ->result-index
    third 0 do
        over i swap [@] ( button-count button-array result-array instr-3 )
        fourth 0 do
            third i swap [@] ( button-count button-array result-array instr-3 instr-2 )
            4 pick 0 do
                fourth i swap [@] ( button-count button-array result-array instr-3 instr-2 instr-1 )
                s" 0"
                rot execute ( ... instr-3 instr-2 b c )
                third execute
                fourth execute
                str>num ( button-count button-array result-array instr-3 instr-2 u1 )
                fourth result-index swap [!]
                1 +>result-index
            loop
            drop
        loop
        drop
    loop
    2drop drop
;

: calculate-part1-eg
    num-buttons-eg buttons-eg results-eg calc-results-p1
    results-eg array-sum-uniq .
;

: calculate-part1
    num-buttons buttons results calc-results-p1
    results array-sum-uniq .
;

set results-p2

0 value p2-buttons
0 value p2-num-buttons

: calc-results-p2 ( b c -- )
    p2-num-buttons 0 do
        ( b c )
        2dup ( b c b c )
        i p2-buttons [@] execute ( b c b1 c1 )
        dup 4 <= if
            2dup str>num
            dup results-p2 set-contains 0= if
                ( b c b1 c1 u1 )
                ." adding num: " dup . cr
                results-p2 set-add
                ( b c b1 c1 )
                recurse
            else
                drop 2drop
            then
        else
            2drop
        then
    loop
    2drop
;

: calculate-part2-eg
    results-p2 set-clear
    \ num-buttons-eg ->p2-num-buttons
    3 ->p2-num-buttons
    buttons-eg ->p2-buttons
    s" 0" calc-results-p2
    results-p2 .set
    results-p2 @ cell / .
    results-p2 set-sum .
;
