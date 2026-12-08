using System.Reflection;
using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.PluginSDK.Core.Interfaces;

namespace QuantumKat.Services;

public class InteractionHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IConfiguration _configuration;
    private readonly IPluginManager _pluginManager;

    public InteractionHandler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _client = serviceProvider.GetRequiredService<DiscordSocketClient>();
        _interactionService = serviceProvider.GetRequiredService<InteractionService>();
        _configuration = serviceProvider.GetRequiredService<IConfiguration>();
        _pluginManager = serviceProvider.GetRequiredService<IPluginManager>();
    }

    public void Initialize()
    {
        _interactionService.Log += LogAsync;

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
