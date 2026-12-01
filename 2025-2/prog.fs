s" ../lib.fs" included

variable $line
value sum

: process-range ( buffer count -- )
    '-' $split ( b1 c1 b2 c2 )
    str>num 1+ ( b1 c1 u2+1 ) ( add 1 so do loop is inclusive )
    -rot str>num ( u2 u1 )
    do
        i num>str
        dup 2 mod 0= if ( length is even )
            2dup 2/ ( now have a string which is the first half of string as well )
            string-suffix? if   ( first half = second half )
                i +>sum
            then
        else
            2drop
        then
    loop
;

: process-line-p1 ( buffer count -- )
    cr
    $line $!
    $line ',' ['] process-range $iter
    $line $free
;

: process-line-p2 ( buffer count -- )
    type cr
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    0 ->sum
    open-input
    ['] process-line-p1 process-input
    close-input
    sum .
;

: calculate-part2 ( buffer count -- )
    cr
    open-input
    ['] process-line-p2 process-input
    close-input
;
