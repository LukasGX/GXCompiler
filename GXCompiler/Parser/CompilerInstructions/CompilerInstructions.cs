using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using System.Xml;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    private DirectiveNode ParseDirective()
    {
        Advance();

        Token vtk = Expect(TokenType.Ns);
        Token btk = Expect(TokenType.Identifier);

        return new DirectiveNode(
            vtk.Value,
            btk.Value
        ) { Range = vtk.Range, ValueRange = btk.Range };
    }
}