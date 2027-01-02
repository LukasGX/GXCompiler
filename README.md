<div align="center">

<img src="gxcode-logo.png" alt="GXCode logo" width="128">

# GXCompiler

GXCompiler translates GXCode, a small statically typed language, into x86-64 assembly for Linux.

[![Tests](https://github.com/LukasGX/GXCompiler/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/LukasGX/GXCompiler/actions/workflows/tests.yml)

</div>

This is a hobby project in active development, so the language is still incomplete and can change.

## Example

```
entrypoint() {
    // Sum the even numbers and mark each one with a star
    int[] numbers = [1, 2, 3, 4, 6, 10];
    int sum = 0;
    str found = "";

    iterate (numbers | n) {
        if (n / 2 * 2 != n) { continue; }

        sum += n;
        found += "*";
    }

    out "Even numbers: " + found;
    out sum;

    dec average = sum / 4;
    shout average;
}
```

Output:

```
Even numbers: ****
22
[!] 5.5
```

### Good to know

- The place a result is written to decides how it is calculated: `dec d = 1 / 2;` gives `0.5`, while `int x = 1 / 2;` gives `0` ([ADR 0001](docs/adr/0001-target-type-decides-arithmetic.md)).
- `const int DAY = 60 * 60 * 24;` declares a constant, inside or outside of `entrypoint`. The compiler calculates its value and every other expression without variables, so an error in one, such as a division by zero, is a compile error ([ADR 0003](docs/adr/0003-constant-expressions-are-calculated-at-compile-time.md)).
- If you do not name an output variable, `repeat (3) { ... }` provides the current count as `i`, starting at 0, and `iterate (numbers) { ... }` provides the current element as `e`.
- `value | type` converts a value: `2.9 | int` cuts off the fraction and gives `2`, and `"Sum: " + sum | str` joins a number to a string. The conversion applies only to the value directly before it, so a calculation needs parentheses, such as `(a + b) | int`.
- `^` means power, not XOR: `2 ^ 3` is `8`.
- A `case` does not need a `break`. Inside a `switch`, `break` and `continue` apply to the surrounding loop.
- Number overflow, division by zero and an out-of-range array index stop the program with an error message and exit code 1.
- The memory of joined strings is not freed until the program ends ([ADR 0002](docs/adr/0002-joined-strings-are-never-freed.md)).

## Getting started

You need:

- Linux on x86-64
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- `nasm` and `ld` (part of GNU binutils)

Clone the repository:

```bash
git clone https://github.com/LukasGX/GXCompiler.git
cd GXCompiler
```

Write your code into `program.gxc`, then compile and run it:

```bash
dotnet run --project GXCompiler.csproj && bash run.sh
```

The compiler reads `program.gxc` from the current directory, prints the syntax tree and writes `output.asm`. `run.sh` assembles it, links it with `runtime.asm` and starts the resulting `program`.

The VS Code extension in [GXCompiler.VSCode](GXCompiler.VSCode) adds syntax highlighting, marks errors and completes code while you type, shows types, and helps you find and rename variables.

## Planned features

These features are not supported yet, but will be implemented eventually:

- Methods
- Classes
- Programs with multiple files
- Error handling
- Assigning array elements
- Array and string length
- User input
- Converting strings to numbers
- A command line interface

## Development

The compiler works in four stages:

| Stage          | Folder                                               | Task                               |
| -------------- | ---------------------------------------------------- | ---------------------------------- |
| Lexer          | [GXCompiler/Lexer](GXCompiler/Lexer)                 | Splits the source code into tokens |
| Parser         | [GXCompiler/Parser](GXCompiler/Parser)               | Builds the syntax tree             |
| Validator      | [GXCompiler/Validator](GXCompiler/Validator)         | Checks types, variables and scopes, calculates constant expressions |
| Code generator | [GXCompiler/CodeGenerator](GXCompiler/CodeGenerator) | Writes the assembly code           |

Two more projects provide the editor support:

- [GXCompiler.LanguageServer](GXCompiler.LanguageServer) runs the first three stages on open files, reports the errors to the editor, suggests completions and answers its questions about variables.
- [GXCompiler.VSCode](GXCompiler.VSCode) is the VS Code extension. It contains the syntax highlighting and starts the language server.

[runtime.asm](runtime.asm) contains the routines that compiled programs call, such as printing and joining strings. Important design decisions are recorded in [docs/adr](docs/adr).

Run all tests with:

```bash
dotnet test GXCompiler.slnx
```

The integration tests compile and run real programs, so they need `nasm` and `ld` too.

An earlier interpreter for GXCode lives in [LukasGX/GXCode](https://github.com/LukasGX/GXCode). Its syntax differs in places.

## Contributing

Contributions are welcome. Open a pull request and explain what it does.

## License

GXCompiler is licensed under the [GNU General Public License v3.0](LICENSE).
