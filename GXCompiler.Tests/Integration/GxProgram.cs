using System.Diagnostics;

namespace GXCompiler.Tests.Integration;

internal record RunResult(string Output, string Error, int ExitCode);

/// <summary>Compiles, assembles, links and runs a GXCode program. Needs Linux x86-64, nasm and ld.</summary>
internal static class GxProgram
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Runs statements placed inside an entrypoint, using run.sh in a temporary
    /// directory of its own, so tests never overwrite each other's files.
    /// memoryLimitKiB limits the data memory of every process that run.sh starts.
    /// </summary>
    public static Task<RunResult> Run(string body, int? memoryLimitKiB = null) =>
        RunSource(Gx.InEntrypoint(body), memoryLimitKiB);

    /// <summary>Like Run, but with a whole program.</summary>
    public static async Task<RunResult> RunSource(string source, int? memoryLimitKiB = null)
    {
        string asm = Gx.CompileProgram(source);
        DirectoryInfo dir = Directory.CreateTempSubdirectory("gx-test-");

        try
        {
            File.WriteAllText(Path.Combine(dir.FullName, "output.asm"), asm);
            File.Copy(
                Path.Combine(AppContext.BaseDirectory, "runtime.asm"),
                Path.Combine(dir.FullName, "runtime.asm"));

            using Process process = Process.Start(new ProcessStartInfo("bash")
            {
                ArgumentList =
                {
                    "-c",
                    $"ulimit -d {memoryLimitKiB?.ToString() ?? "unlimited"} && exec bash \"$0\"",
                    Path.Combine(AppContext.BaseDirectory, "run.sh")
                },
                WorkingDirectory = dir.FullName,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            })!;

            using CancellationTokenSource cancel = new(Timeout);

            try
            {
                Task<string> output = process.StandardOutput.ReadToEndAsync(cancel.Token);
                Task<string> error = process.StandardError.ReadToEndAsync(cancel.Token);
                await process.WaitForExitAsync(cancel.Token);
                return new RunResult(await output, await error, process.ExitCode);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw new TimeoutException($"GXCode program did not finish within {Timeout.TotalSeconds} s.");
            }
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    /// <summary>Runs statements and expects success with exactly these output lines.</summary>
    public static async Task AssertPrints(string body, params string[] lines)
    {
        RunResult result = await Run(body);
        string expected = string.Concat(lines.Select(line => line + "\n"));
        Assert.Equal(new RunResult(expected, "", 0), result);
    }
}
