namespace GXCompiler.GXParser;

public class ParserException(string message, Range range) : CompilerException(message, range);
