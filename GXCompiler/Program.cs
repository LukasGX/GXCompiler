using GXCompiler.GXCodeGenerator;
using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

public static class Program {
	private const string SourceFile = "program.gxc";

	public static int Main(string[] args) {
		string source = File.ReadAllText(SourceFile);

		try {
			Compile(source);
			return 0;
		}
		catch (ValidatorException e) {
			foreach (ValidatorSubException error in e.Errors)
				PrintError(source, error.Message, error.Position);
		}
		catch (CompilerException e) {
			PrintError(source, e.Message, e.Position);
		}

		return 1;
	}

	private static void PrintError(string source, string message, Position? position) {
		Console.ForegroundColor = ConsoleColor.Red;
		Console.Error.WriteLine(ErrorFormat.Format(SourceFile, source, message, position));
		Console.ResetColor();
	}

	private static void Compile(string source) {
		Lexer lexer = new();

		List<Token> tokens = lexer.Lex(source);
		
		Parser parser = new(tokens);

		AstNode rootNode = parser.Parse();
		rootNode.Display();

		Validator validator = new();
		validator.Val(rootNode);

		CodeGenerator codeGenerator = new();
		File.WriteAllText("output.asm", codeGenerator.Gen(rootNode));
	}
}
