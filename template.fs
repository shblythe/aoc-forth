[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

: process-line-p1 ( buffer count -- )
    type cr
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    open-input
    ['] process-line-p1 process-input
    close-input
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
