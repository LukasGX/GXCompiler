using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Security;
using System.Xml;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser
{
    /// <summary>Returns null if the directive cannot be read.</summary>
    private DirectiveNode? ParseDirective()
    {
        Advance();

        Note(Place.DirectiveType);
        Token vtk = Expect(TokenType.Ns);
        Token btk = Expect(TokenType.Identifier);

        if (hasError)
        {
            while (Current.TokenType != TokenType.EOF && !IsFirstInLine())
                Advance();

            return null;
        }

        return new DirectiveNode(
            vtk.Value,
            btk.Value
        ) { Range = vtk.Range, ValueRange = btk.Range };
    }
}