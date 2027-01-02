# The target type decides how arithmetic is calculated

In GXCode, the place a result is written to decides whether a calculation runs in `Int` or `Dec`, not the operands. All values are converted to the target type before the first operation, so `dec d = 1 / 2 * 4;` gives `2`, while `int x = 1 / 2 * 4;` gives `0`. We chose this because a `dec` variable should not silently receive a truncated result.

## Considered Options

- **Operands decide**, as in C, C# and Java: `dec d = 1 / 2;` would give `0`. This is the familiar rule, but it loses the fraction although the target can hold it.

## Consequences

- The same expression can give different results in different places.
- An index and an exponent always calculate in `Int`, even inside a `Dec` calculation.
- Without a target (`out`, `shout`, a `repeat` count, comparisons), the calculation runs in `Dec` if any value is `Dec`, otherwise in `Int`. Both sides of a comparison count together, so `1 / 2 == 0.5` is true.
- A conversion such as `(7 / 2) | int` shields its content from the surrounding place, so `dec d = (7 / 2) | int;` gives `3`. Inside `| dec`, the target type is `Dec`. Inside `| int` and `| str`, there is no target.
- `Int` values above 2^53 can lose precision in a `Dec` calculation.
- An `Int` target with `Dec` values stays a compile error.
