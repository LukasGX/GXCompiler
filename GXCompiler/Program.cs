using GXCompiler.GXCodeGenerator;

namespace GXCompiler;

public static class Program {
	private const string SourceFile = "program.gxc";

	public static int Main(string[] args) {
		string source = File.ReadAllText(SourceFile);

		CheckResult result = Checker.Check(source);

		if (!result.HasSyntaxErrors)
			result.Program.Display();

		foreach (SourceError error in result.Errors)
			PrintError(source, error);

		if (result.Errors.Count > 0)
			return 1;

		try {
			File.WriteAllText("output.asm", new CodeGenerator().Gen(result.Program));
			return 0;
		}
		catch (CodeGeneratorException e) {
			PrintError(source, new SourceError(e.Message, e.Range));
			return 1;
		}
	}

	private static void PrintError(string source, SourceError error) {
		Console.ForegroundColor = ConsoleColor.Red;
		Console.Error.WriteLine(ErrorFormat.Format(SourceFile, source, error.Message, error.Range));
		Console.ResetColor();
	}
}
