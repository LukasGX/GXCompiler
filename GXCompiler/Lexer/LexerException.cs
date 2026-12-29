namespace GXCompiler.GXLexer;

public class LexerException(string message, Position position) : CompilerException(message, position);
