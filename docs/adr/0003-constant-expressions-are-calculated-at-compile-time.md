# Constant expressions are calculated at compile time

The compiler calculates every constant expression itself, not only where a value must be known, such as in a constant declaration. An error in one, such as `out 1 / (1 - 1);`, therefore stops compilation. We chose this because one rule applies everywhere, and mistakes are found before the program runs.

## Considered Options

- **Calculate only the values of constants** and leave all other expressions to the runtime. Existing programs would behave exactly as before, but the same mistake would be a compile error in one place and a runtime error in another.

## Consequences

- An error counts even in code that is never reached, including the right side of `&&` and `||`. A guard such as `COUNT != 0 && 100 / COUNT > 5` does not compile if `COUNT` is a constant with the value 0.
- The compiler must calculate exactly like the runtime, including the target type (see ADR 0001), overflow and `Dec` rounding. A change to one must also be made to the other.
- Only parts that are constant expressions themselves are calculated. `n + 1 + 2` means `(n + 1) + 2` and is not changed to `n + 3`, because that could change overflow and rounding.
- Variables never count as known, even if they never change.
- Code behind a condition that is always false stays in the output.
