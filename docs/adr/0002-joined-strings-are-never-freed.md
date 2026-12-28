# Joined strings are never freed

Concatenation creates strings at runtime, and a GXCode program keeps their memory until it ends. We chose this because it keeps every `Str` a plain address and length: copying one into a variable, an array element or an output variable needs no extra work.

## Considered Options

- **Reference counting** would free unused strings, but every place that stores or drops a `Str` would need extra code.

## Consequences

- A program that keeps building new strings keeps growing. If Linux refuses more memory, the program stops with `Error: out of memory` and exit code 1. Linux may also kill the program before that, which GXCode cannot catch.
- Strings must never be changed in place, because several variables can share the same memory.
- If the left side of a concatenation is the newest string in memory, the right side is added directly behind it instead of copying both. This keeps `s += "x"` in a loop cheap. Variables holding the old value are unaffected, because their length stays the same.
- Adding memory management later means revisiting every place that stores a `Str`.
