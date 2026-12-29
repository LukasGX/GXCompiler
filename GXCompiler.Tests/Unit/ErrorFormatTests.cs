namespace GXCompiler.Tests.Unit;

public class ErrorFormatTests
{
    private static Range At(int line, int column, int length) => new(new Position(line, column), length);

    [Fact]
    public void Marker_stops_at_the_end_of_the_first_line()
    {
        Assert.Equal(
            "a.gxc:1:5: error: Wrong.\n    out \"a\n        ^~",
            ErrorFormat.Format("a.gxc", "out \"a\r\nb\";", "Wrong.", new Range(new Position(1, 5), new Position(2, 3))));
    }

    [Fact]
    public void Error_with_a_range_shows_the_source_line()
    {
        Assert.Equal(
            "a.gxc:2:9: error: Wrong.\n    int i = \"abc\";\n            ^~~~~",
            ErrorFormat.Format("a.gxc", "entrypoint() {\r\nint i = \"abc\";\r\n}", "Wrong.", At(2, 9, 5)));
    }

    [Fact]
    public void Tabs_before_the_marker_are_kept()
    {
        Assert.Equal(
            "a.gxc:1:6: error: Wrong.\n    \tout x;\n    \t    ^",
            ErrorFormat.Format("a.gxc", "\tout x;", "Wrong.", At(1, 6, 1)));
    }

    [Theory]
    [InlineData("out", 4, "    out\n       ^")]
    [InlineData("out\n", 4, "    out\n       ^")]
    public void Position_directly_after_the_line(string source, int column, string excerpt)
    {
        Assert.Equal(
            $"a.gxc:1:{column}: error: Wrong.\n{excerpt}",
            ErrorFormat.Format("a.gxc", source, "Wrong.", At(1, column, 0)));
    }

    [Fact]
    public void Position_at_the_end_of_the_file()
    {
        Assert.Equal(
            "a.gxc:2:1: error: Wrong.\n    \n    ^",
            ErrorFormat.Format("a.gxc", "out\n", "Wrong.", At(2, 1, 0)));
    }

    [Fact]
    public void Error_without_a_range_only_names_the_file()
    {
        Assert.Equal("a.gxc: error: Wrong.", ErrorFormat.Format("a.gxc", "", "Wrong.", null));
    }
}
