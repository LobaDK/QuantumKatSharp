using System.Reflection;
using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.Settings.Model;
using QuantumKat.PluginSDK.Core;

namespace QuantumKat.Services;

public class InteractionHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IConfiguration _configuration;
    private readonly RootSettings _settings = new();
    private readonly PluginManager _pluginManager;

    public InteractionHandler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _client = serviceProvider.GetRequiredService<DiscordSocketClient>();
        _interactionService = serviceProvider.GetRequiredService<InteractionService>();
        _configuration = serviceProvider.GetRequiredService<IConfiguration>();
        _pluginManager = serviceProvider.GetRequiredService<PluginManager>();
        ConfigurationBinder.Bind(_configuration, _settings);
    }

    public void Initialize()
    {
        _client.Ready += () => _pluginManager.SyncDiscordCommands([.. _settings.Discord.GuildsToSyncTo]);
        _interactionService.Log += LogAsync;

        List<string> pluginPaths = [.. Directory.GetFiles(_settings.App.PluginPath, "*.dll")];

        _pluginManager.LoadPlugins(pluginPaths);
        _pluginManager.RegisterAllPluginServices();
        _pluginManager.LoadDiscordCommands();

        _client.InteractionCreated += HandleInteraction;
        _client.MessageReceived += _pluginManager.DispatchMessageAsync;
    }

    private Task LogAsync(LogMessage logMessage)
    {
        Console.WriteLine(logMessage);
        return Task.CompletedTask;
    }

    private async Task HandleInteraction(SocketInteraction socketInteraction)
    {
        try
        {
            SocketInteractionContext context = new(_client, socketInteraction);
            await _interactionService.ExecuteCommandAsync(context, _serviceProvider);
        }
        catch
        {
            if (socketInteraction.Type is InteractionType.ApplicationCommand)
                await socketInteraction.GetOriginalResponseAsync().ContinueWith(async (msg) => await msg.Result.DeleteAsync());
        }
    }
}
