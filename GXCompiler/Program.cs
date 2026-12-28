using GXCompiler.GXCodeGenerator;
using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

public static class Program {
	public static int Main(string[] args) {
		try {
			Compile();
			return 0;
		}
		catch (LexerException e)
		{
			PrintError($"Error from lexing: {e.Message}.");
		}
		catch (ParserException e)
		{
			PrintError($"Error from parsing: {e.Message}.");
		}
		catch (ValidatorException e) {
			PrintError($"Error{(e.Errors.Count > 1 ? "s" : "")} from validating:");
			PrintErrors(e.Errors);
		}
		catch (CodeGeneratorException e) {
			PrintError($"Error from code generating: {e.Message}.");
		}

		return 1;
	}

	private static void PrintErrors(IEnumerable<Exception> errors) {
		Console.ForegroundColor = ConsoleColor.Red;
		foreach (Exception e in errors)
			Console.Error.WriteLine("\t" + e.Message);
		Console.ResetColor();
	}

	private static void PrintError(string msg)
	{
		Console.ForegroundColor = ConsoleColor.Red;
			Console.Error.WriteLine(msg);
		Console.ResetColor();
	}

	private static void Compile() {
        string content = File.ReadAllText("program.gxc");

		Lexer lexer = new();

		List<Token> tokens = lexer.Lex(content);
		
		Parser parser = new(tokens);

		AstNode rootNode = parser.Parse();
		rootNode.Display();

		Validator validator = new();
		validator.Val(rootNode);

		CodeGenerator codeGenerator = new();
		File.WriteAllText("output.asm", codeGenerator.Gen(rootNode));
	}
}
