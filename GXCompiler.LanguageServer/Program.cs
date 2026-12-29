using GXCompiler.LanguageServer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Server;
using Server = OmniSharp.Extensions.LanguageServer.Server.LanguageServer;

Stream input = Console.OpenStandardInput();
Stream output = Console.OpenStandardOutput();

// Standard output belongs to the protocol, so nothing else may write to it.
Console.SetOut(Console.Error);

Documents documents = new();

Server server = await Server.From(options =>
{
    options
        .WithInput(input)
        .WithOutput(output)
        .ConfigureLogging(logging => logging.AddLanguageProtocolLogging().SetMinimumLevel(LogLevel.Warning))
        .WithServices(services => services.AddSingleton(documents))
        .WithHandler<DocumentHandler>();

    new Features(documents).Register(options);
});

await server.WaitForExit;
