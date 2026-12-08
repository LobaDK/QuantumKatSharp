using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.Utitlity;
using QuantumKat.Services;
using Discord.Commands;
using Microsoft.Extensions.Configuration;
using QuantumKat.Settings.Model;
using QuantumKat.PluginSDK.Discord.Extensions;
using QuantumKat.PluginSDK.Core.Extensions;
using QuantumKat.PluginSDK.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace QuantumKat;

class Program
{
    public static async Task Main(string[] args)
    {
        string pluginPath = Environment.GetEnvironmentVariable("QUANTUMKAT_PLUGIN_PATH")
            ?? Path.Combine(AppContext.BaseDirectory, "plugins");

        if (!Directory.Exists(pluginPath))
            Directory.CreateDirectory(pluginPath);

        IConfiguration configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["App:PluginPath"] = pluginPath
            })
            .Build();

        DiscordSocketConfig socketConfig = new() {
            GatewayIntents = GatewayIntents.Guilds
            | GatewayIntents.GuildMembers
            | GatewayIntents.GuildMessageReactions
            | GatewayIntents.GuildMessages
            | GatewayIntents.GuildMessageTyping
            | GatewayIntents.DirectMessageReactions
            | GatewayIntents.DirectMessages
            | GatewayIntents.DirectMessageTyping
            | GatewayIntents.MessageContent
        };

        DiscordSocketClient client = new(socketConfig);

        client.Log += LogAsync;

        InteractionServiceConfig interactionServiceConfig = new() {
            UseCompiledLambda = true
        };

        InteractionService interactionService = new(client, interactionServiceConfig);
        ILogger logger = new LoggerFactory().CreateLogger("QuantumKat");

        IServiceCollection serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(configuration);
        serviceCollection.AddSingleton(client);
        serviceCollection.AddSingleton(interactionService);
        serviceCollection.AddSingleton<InteractionHandler>();
        serviceCollection.AddSingleton<CommandService>();
        string[] pluginPaths = [.. Directory.GetFiles(pluginPath, "*.dll")];

        IServiceProvider services = serviceCollection
            .AddPluginSDK(configuration, logger, pluginPaths)
            .Build();

        services.GetRequiredService<InteractionHandler>().Initialize();
        IUserExtensions.Initialize(client);
        IPluginManager pluginManager = services.GetRequiredService<IPluginManager>();

        string bot_mode = Environment.GetEnvironmentVariable("TOKEN_TYPE") ?? "main";
        await client.LoginAsync(TokenType.Bot, await new TokenLoader(bot_mode).LoadWith1Password());
        await client.StartAsync();
        await pluginManager.StartAllPluginsAsync(CancellationToken.None);
        await Task.Delay(Timeout.Infinite);
    }

    private static Task LogAsync(LogMessage message)
    {
        Console.WriteLine(message.ToString());
        return Task.CompletedTask;
    }
}