namespace GXCompiler.GXLexer;

public class LexerException(string message, Range range) : CompilerException(message, range);
