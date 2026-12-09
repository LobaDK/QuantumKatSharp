using System.Reflection;
using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QuantumKat.PluginSDK.Core.Interfaces;

namespace QuantumKat.Services;

public class InteractionHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IConfiguration _configuration;
    private readonly IPluginManager _pluginManager;
    private readonly ILogger<InteractionHandler> _logger;

    public InteractionHandler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _client = serviceProvider.GetRequiredService<DiscordSocketClient>();
        _interactionService = serviceProvider.GetRequiredService<InteractionService>();
        _configuration = serviceProvider.GetRequiredService<IConfiguration>();
        _pluginManager = serviceProvider.GetRequiredService<IPluginManager>();
        _logger = serviceProvider.GetRequiredService<ILogger<InteractionHandler>>();
    }

    public void Initialize()
    {
        _interactionService.Log += LogAsync;

        _client.InteractionCreated += HandleInteraction;
        _client.MessageReceived += _pluginManager.DispatchMessageAsync;
        _logger.LogInformation("Discord interaction and plugin message handlers registered.");
    }

    private Task LogAsync(LogMessage logMessage)
    {
        switch (logMessage.Severity)
        {
            case LogSeverity.Critical:
            case LogSeverity.Error:
                _logger.LogError(logMessage.Exception, "Discord interaction service {Source}: {Message}",
                    logMessage.Source, logMessage.Message);
                break;
            case LogSeverity.Warning:
                _logger.LogWarning(logMessage.Exception, "Discord interaction service {Source}: {Message}",
                    logMessage.Source, logMessage.Message);
                break;
            case LogSeverity.Info:
                _logger.LogInformation("Discord interaction service {Source}: {Message}",
                    logMessage.Source, logMessage.Message);
                break;
            case LogSeverity.Verbose:
            case LogSeverity.Debug:
                _logger.LogDebug("Discord interaction service {Source}: {Message}",
                    logMessage.Source, logMessage.Message);
                break;
            default:
                _logger.LogInformation("Discord interaction service {Source}: {Message}",
                    logMessage.Source, logMessage.Message);
                break;
        }

        return Task.CompletedTask;
    }

    private async Task HandleInteraction(SocketInteraction socketInteraction)
    {
        try
        {
            SocketInteractionContext context = new(_client, socketInteraction);
            _logger.LogDebug("Executing Discord interaction {InteractionId} ({InteractionType}).",
                socketInteraction.Id, socketInteraction.Type);
            await _interactionService.ExecuteCommandAsync(context, _serviceProvider);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to execute Discord interaction {InteractionId}.", socketInteraction.Id);
            if (socketInteraction.Type is InteractionType.ApplicationCommand)
                await socketInteraction.GetOriginalResponseAsync().ContinueWith(async (msg) => await msg.Result.DeleteAsync());
        }
    }
}
