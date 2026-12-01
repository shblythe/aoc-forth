s" ../lib.fs" included

50 value dial-pos
0 value zero-count

: update-dial-pos ( clicks -- )
    dial-pos + 100 mod ->dial-pos ;

\ clicks is positive for right, negative for left
: twist-dial ( clicks -- )
    update-dial-pos
    dial-pos 0= if
        1 +>zero-count
    then
;

\ dir-right is bool, 0 if left
\ returns true if we crossed zero in our movement or, as long as we moved, if
\ we landed on zero.
: cross-or-on-zero? ( start end dir-right -- f )
    -rot ( dir-right start end )
    over over = if ( we haven't moved )
        2drop drop 0
    else
        dup 0= if ( we landed on 0 )
            2drop drop -1
        else
            over 0= if ( we started on 0 )
                2drop drop 0
            else
                ( dir-right start end )
                \ if we're going right and end<start or going left and end>start
                < ( dir-right end>start )
                over over 0= and ( dir-right end>start dir-right&&end<start )
                -rot ( dir-right&&end<start dir-right end>start )
                swap 0= and ( dir-right&&end<start end>start&&dir-left )
                or
            then
        then
    then
;

: times-crossed-zero ( start clicks -- u )
    2dup + 100 mod ( start clicks end )
    swap ( start end clicks )
    dup 0> swap ( start end dir-right clicks )
    abs 100 / ( start end dir-right full-rotations )
    >r cross-or-on-zero? if 1 else 0 then r> ( cross-zero-non-full cross-zero-full )
    +
;

: twist-dial-p2 ( clicks -- )
    dial-pos over ( clicks old-pos clicks )
    times-crossed-zero +>zero-count ( clicks )
    update-dial-pos
;

: determine-clicks ( buffer count -- clicks )
    over c@ 'L' = if
        -1
    else
        1
    then
    -rot ( sign buffer count )
    1 strmid str>num *
;

: process-twist-instruction ( buffer count -- )
    determine-clicks twist-dial ;

: process-twist-instruction-p2 ( buffer count -- )
    determine-clicks twist-dial-p2 ;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    open-input
    50 ->dial-pos
    0 ->zero-count
    ['] process-twist-instruction process-input
    close-input
    zero-count .
;

: calculate-part2 ( buffer count -- )
    cr
    open-input
    50 ->dial-pos
    0 ->zero-count
    ['] process-twist-instruction-p2 process-input
    close-input
    zero-count .
;


