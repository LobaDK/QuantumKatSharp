using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.Services;
using Microsoft.Extensions.Configuration;
using QuantumKat.PluginSDK.Discord.Extensions;
using QuantumKat.PluginSDK.Core.Extensions;
using QuantumKat.PluginSDK.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Serilog;

namespace QuantumKat;

class Program
{
    public static async Task Main(string[] args)
    {
        string envFilePath = Path.Combine(AppContext.BaseDirectory, ".env");
        DotNetEnv.Env.NoClobber().Load(envFilePath);

        IConfiguration configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        string pluginPath = Path.GetFullPath(
            configuration["QUANTUMKAT_PLUGIN_PATH"] ?? "plugins",
            AppContext.BaseDirectory);
        if (!Directory.Exists(pluginPath))
            Directory.CreateDirectory(pluginPath);

        string token = configuration["DISCORD_TOKEN"]
            ?? throw new InvalidOperationException(
                "DISCORD_TOKEN is missing from .env or the process environment.");

        string logDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logDirectory);
        using Serilog.Core.Logger serilogLogger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                Path.Combine(logDirectory, "quantumkat-.log"),
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 14,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
        using ILoggerFactory loggerFactory = LoggerFactory.Create(logging =>
        {
            logging.ClearProviders();
            logging.SetMinimumLevel(LogLevel.Debug);
            logging.AddSerilog(serilogLogger, dispose: false);
        });
        Microsoft.Extensions.Logging.ILogger logger = loggerFactory.CreateLogger("QuantumKat");
        logger.LogInformation("Starting QuantumKat bot.");

        DiscordSocketConfig socketConfig = new() {
            LogLevel = LogSeverity.Debug,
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
        client.Log += message => LogAsync(logger, message);

        InteractionServiceConfig interactionServiceConfig = new() {
            UseCompiledLambda = true,
            LogLevel = LogSeverity.Debug
        };

        InteractionService interactionService = new(client, interactionServiceConfig);

        IServiceCollection serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.SetMinimumLevel(LogLevel.Debug);
            logging.AddSerilog(serilogLogger, dispose: false);
        });
        serviceCollection.AddSingleton(configuration);
        serviceCollection.AddSingleton(client);
        serviceCollection.AddSingleton(interactionService);
        serviceCollection.AddSingleton<InteractionHandler>();
        string[] nestedPluginPaths = [.. Directory.GetFiles(pluginPath, "*.deps.json", SearchOption.AllDirectories)
            .Where(depsPath => !string.Equals(
                Path.GetDirectoryName(depsPath),
                pluginPath,
                StringComparison.OrdinalIgnoreCase))
            .Select(depsPath => Path.Combine(
                Path.GetDirectoryName(depsPath) ?? pluginPath,
                $"{Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(depsPath))}.dll"))
            .Where(File.Exists)];
        HashSet<string> nestedPluginNames = [.. nestedPluginPaths
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()];
        string[] pluginPaths = [
            .. nestedPluginPaths,
            .. Directory.GetFiles(pluginPath, "*.dll")
                .Where(path => !nestedPluginNames.Contains(Path.GetFileNameWithoutExtension(path)))
        ];
        logger.LogInformation("Found {PluginAssemblyCount} plugin assemblies in {PluginPath}.", pluginPaths.Length, pluginPath);

        IServiceProvider services = serviceCollection
            .AddPluginSDK(configuration, logger, pluginPaths)
            .Build();

        services.GetRequiredService<InteractionHandler>().Initialize();
        IUserExtensions.Initialize(client);
        IPluginManager pluginManager = services.GetRequiredService<IPluginManager>();

        logger.LogInformation("Connecting Discord client.");
        await client.LoginAsync(TokenType.Bot, token);
        await client.StartAsync();
        logger.LogInformation("Discord client connected; starting plugin background tasks.");
        await pluginManager.StartAllPluginsAsync(CancellationToken.None);
        await Task.Delay(Timeout.Infinite);
    }

    private static Task LogAsync(Microsoft.Extensions.Logging.ILogger logger, LogMessage message)
    {
        switch (message.Severity)
        {
            case LogSeverity.Critical:
            case LogSeverity.Error:
                logger.LogError(message.Exception, "Discord {Source}: {Message}", message.Source, message.Message);
                break;
            case LogSeverity.Warning:
                logger.LogWarning(message.Exception, "Discord {Source}: {Message}", message.Source, message.Message);
                break;
            case LogSeverity.Info:
                logger.LogInformation("Discord {Source}: {Message}", message.Source, message.Message);
                break;
            case LogSeverity.Verbose:
            case LogSeverity.Debug:
                logger.LogDebug("Discord {Source}: {Message}", message.Source, message.Message);
                break;
            default:
                logger.LogInformation("Discord {Source}: {Message}", message.Source, message.Message);
                break;
        }

        return Task.CompletedTask;
    }
}