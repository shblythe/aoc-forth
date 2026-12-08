[IFDEF] mycode
    mycode
[THEN]
marker mycode
clearstack

s" ../lib.fs" included

: copy-string ( b c -- b1 c1 )
    s" " s+
;

: reverse-copy-string ( b c -- b1 c1 )
    2dup copy-string ( b c b1 c )
    drop rot ( c b1 b )
    third 0 do
        i over + c@ ( c b1 b ith-ch )
        fourth fourth + i - 1- ( c b1 b ith-ch c+b1-i-1 )
        c!
    loop
    drop swap
;

: extend-seed ( b c min-length -- b1 c1 )
    -rot 1 ( min-length b c N )
    begin
        fourth third swap < ( c < min-length )
        while
            ( min-length b c N )
            third over + 1- ( min-length b c N b+N-1 )
            over ( min-length b c N b+N N )
            reverse-copy-string ( min-length b c N b1 c1 )
            rot >r ( min-length b c b1 c1 ) ( r: N )
            fourth >r over >r ( r: N b b1 )
            s+
            r> free drop r> free drop
            r> ( min-length b c N )
            1+ ( min-length b c N+1 )
    repeat
    drop rot drop
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    cr
    open-input
    line-buffer max-line fd-in read-line throw drop
    line-buffer swap
    32 $split 2swap 2drop ( seed-b seed-c )
    copy-string ( allocate new string )
    line-buffer max-line fd-in read-line throw drop
    line-buffer swap
    32 $split 2swap 2drop
    32 $split 2swap 2drop
    str>num ( seed-b seed-c pw-start )
    line-buffer max-line fd-in read-line throw drop
    line-buffer swap
    32 $split 2swap 2drop
    32 $split 2swap 2drop
    str>num ( seed-b seed-c pw-start pw-len )
    2swap 2over + ( pw-start pw-len seed-b seed-c seed-len )
    extend-seed ( pw-start pw-len seed-b seed-c )
    drop rot + 1- swap ( pw-len seed-b+pw-start-1 )
    type-line
    close-input
;

: calculate-part2 ( buffer count -- )
    cr
    open-input
    close-input
;
