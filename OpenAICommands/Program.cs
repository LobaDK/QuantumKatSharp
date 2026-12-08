using Discord;
using Microsoft.Extensions.DependencyInjection;
using OpenAICommands.Services;
using QuantumKat.PluginSDK.Core;
using QuantumKat.PluginSDK.Core.Interfaces;
using QuantumKat.PluginSDK.Discord.Extensions;

namespace OpenAICommands;

public sealed class Program : IPlugin
{
    public string Name => "OpenAICommands";
    public string Description => "Handles conversational QuantumKat message triggers.";
    public string Version => "0.0.2";
    public string Author => "LobaDK";
    public Dictionary<string, List<string>> PluginDependencies => [];

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<OpenAIPluginMessageHandler>();
    }

    public void Initialize(PluginBootstrapContext context)
    {
        var handler =
            context.CoreServices.GetRequiredService<OpenAIPluginMessageHandler>();

        context.EventRegistry?.SubscribeToMessage(
            "openai-message-handler",
            message =>
            {
                return Task.FromResult(
                    message.IsUserMessage(out _) &&
                    !message.IsFromBot());
            },
            handler.HandleMessageAsync);
    }
}
