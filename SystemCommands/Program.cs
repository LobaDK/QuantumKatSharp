using Discord.Interactions;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.PluginSDK.Core;
using QuantumKat.PluginSDK.Core.Interfaces;
using SystemCommands.CommandInitiators.SlashCommands;
using SystemCommands.Commands;
using SystemCommands.Interfaces;

namespace SystemCommands;

public sealed class Program : IPlugin
{
    public string Name => "SystemCommands";
    public string Description => "Provides system and latency slash commands.";
    public string Version => "0.0.2";
    public string Author => "LobaDK";
    public Dictionary<string, List<string>> PluginDependencies => [];

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IPingCommand, PingCommand>();
    }

    public void Initialize(PluginBootstrapContext context)
    {
        var interactionService =
            context.CoreServices.GetRequiredService<InteractionService>();

        interactionService.AddModuleAsync<PingSlashCommand>(
            context.CoreServices).GetAwaiter().GetResult();
    }
}
