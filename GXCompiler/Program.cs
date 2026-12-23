using GXCompiler.GXCodeGenerator;
using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

public static class Program {
	public static void Main(string[] args) {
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
