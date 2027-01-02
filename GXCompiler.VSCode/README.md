# GXCode for Visual Studio Code

Language support for GXCode (`.gxc`) files.

## Features

- **Error marking** while you type, with the same messages as the compiler. After a syntax error, the rest of the code is still checked.
- **Autocomplete** for keywords and for the variables and constants that exist at the cursor. Only what is allowed there is suggested. Statements with a body, such as `repeat`, are inserted as a whole block, and `Tab` jumps to the next gap.
- **Hover** over a variable to see its type, and the number of elements of an array. A constant also shows its calculated value.
- **Go to Definition** and **Find All References** for variables and constants, and highlighting of the same variable at the cursor.
- **Rename** variables and constants. Names that are not allowed or already in use are refused. An output variable without a name, such as `i` in `repeat (3) { ... }`, gets its new name in the loop.
- **Outline** of the namespace, the entrypoint, and all variables and constants.
- **Syntax highlighting** for keywords, types, classes, functions, strings, numbers, operators, comments, and the `#ns` and `using` directives. Unknown escape sequences in strings are marked as invalid.
- **Comment toggling** for line comments (`// ...`) and block comments (`/// ... ///`).
- **Bracket matching** for `{}`, `[]` and `()`.
- **Auto-closing** of `{}`, `[]` and `""`.
- **Folding** of block comments whose `///` markers are on their own lines.

The extension covers editing only. To run GXCode programs, you need [GXCompiler](https://github.com/LukasGX/GXCompiler).

Variables and constants can only be renamed if the code has no syntax errors. If a closing brace is missing, the error is marked at the end of the file.

## Usage

Open any file with the `.gxc` extension. If a file is not detected automatically, run **Change Language Mode** from the Command Palette and choose **GXCode**.

Requires Visual Studio Code 1.116.0 or newer.

Everything that needs to understand the code, from error marking to the outline, also needs [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) or newer. If the extension does not find it, set the path of the `dotnet` program in the setting `gxcode.dotnetPath`. Everything else works without .NET.

## Development

You need the .NET 10 SDK and [Node.js](https://nodejs.org) 22 or newer.

1. Clone [GXCompiler](https://github.com/LukasGX/GXCompiler) and open its folder `GXCompiler.VSCode` in VS Code.
2. Run `npm install`.
3. Press `F5`. This builds the extension and the language server, and opens a window with the extension loaded.
4. Open a `.gxc` file in that window. After changing the grammar or language configuration, reload the window to see the result.

`npm run package` creates the installable `.vsix` file.

The grammar is in `syntaxes/gxc.tmLanguage.json`, and the comment, bracket and folding rules are in `language-configuration.json`. `src/extension.ts` starts the language server, whose code is in `GXCompiler.LanguageServer`.

## Issues

Report bugs and missing syntax on [GitHub](https://github.com/LukasGX/GXCompiler/issues).

## License

[GNU General Public License v3.0](https://github.com/LukasGX/GXCompiler/blob/main/LICENSE). The source code, including the language server, is in the [GXCompiler repository](https://github.com/LukasGX/GXCompiler).
