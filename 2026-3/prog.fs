s" ../lib.fs" included

141 constant rows
141 constant cols

rows cols 2array map

0 value row
0 value squares

: process-line ( buffer count -- )
    0 do
        ( buffer )
        dup i + c@ ( buffer curr-char )
        '#' = if
            1 row i map 2[!]
        then
    loop
    drop
    1 +>row
;

: process-map-p1 ( -- )
    rows 0 do
        cols 0 do
            j i map 2[@] if ( if we found a tree )
                cols i 1+ ?do ( search rest of row )
                    k i map 2[@] if ( if we found another tree )
                        ( k=row j=lcol i=rcol )
                        i j - ( side-length )
                        k + ( bottom-row )
                        dup rows < if
                            dup j map 2[@] ( bottom-row bl-val )
                            swap i map 2[@] ( bl-val br-val )
                            and if
                                1 +>squares
                            then
                        else
                            drop
                        then
                    then
                loop
            then
        loop
    loop
;

: is-row-inbounds ( row -- f )
    dup 0 >= swap rows < and
;

: is-col-inbounds ( col -- f )
    dup 0 >= swap cols < and
;

\ row and column pos for 4 possible square vertices
0 value v1r
0 value v1c
0 value v2r
0 value v2c
0 value v3r
0 value v3c
0 value v4r
0 value v4c
\ row and column difference for v1->v2
0 value v21rd
0 value v21cd

: process-map-p2 ( -- )
    rows 0 do
        i ->v1r
        cols 0 do
            i ->v1c
            v1r v1c map 2[@] if ( if we found a tree )
                ( call this v1, take this as a left-hand vertex so at least 1 point will be to the right )
                ( look from the top row, and cols to right of this one, for an adjacent corner )
                rows 0 do
                    i ->v2r
                    cols v1c 1+ ?do
                        i ->v2c
                        v2r v2c map 2[@] if ( if we found another tree, v2 )
                            v2r v1r - ->v21rd
                            v2c v1c - ->v21cd
                            ( calculate position of v3 )
                            v2r v21cd + ->v3r
                            v2c v21rd - ->v3c
                            v3r is-row-inbounds v3c is-col-inbounds and if ( v3 inbounds )
                                v3r v3c map 2[@] if ( and has a tree )
                                    v1r v21cd + ->v4r
                                    v1c v21rd - ->v4c
                                    v4r is-row-inbounds v4c is-col-inbounds and if ( v4 inbounds )
                                        v4r v4c map 2[@] if ( and has a tree )
                                            1 +>squares
                                        then
                                    then
                                then
                            then
                        then
                    loop
                loop
                ( we should now have found all trees associated with this vertex, so delete it )
                0 v1r v1c map 2[!]
            then
        loop
    loop
;

\ Takes a filename, calculates the answer to part 1 and displays it
: calculate-part1 ( buffer count -- )
    0 ->row
    0 ->squares
    open-input
    ['] process-line process-input
    process-map-p1
    close-input
    squares .
;

: calculate-part2 ( buffer count -- )
    0 ->row
    0 ->squares
    open-input
    ['] process-line process-input
    process-map-p2
    close-input
    squares .
;
