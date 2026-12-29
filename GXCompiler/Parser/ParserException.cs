namespace GXCompiler.GXParser;

public class ParserException(string message, Position position) : CompilerException(message, position);
