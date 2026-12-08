using System.Reflection;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuantumKat.PluginSDK.Core;
using QuantumKat.PluginSDK.Core.Interfaces;
using UserInteractionCommands.Settings.Model;

namespace UserInteractionCommands;

public class Program : IPlugin
{
    public string Author { get; } = "LobaDK";
    public string Description { get; } = "Provides user interaction commands, such as petting a user with a random amount of pets.";
    public string Name { get; } = "UserInteractionCommands";
    public string Version { get; } = "0.0.1";
    public Dictionary<string, List<string>> PluginDependencies => [];

    private PetCommandSettings _settings = new();

    public void Initialize(PluginBootstrapContext context)
    {
        _settings = context.CoreServices.GetRequiredService<PetCommandSettings>();

        var configured = context.Configuration
            .GetSection("Plugins:UserInteractionCommands")
            .Get<PetCommandSettings>();
        if (configured is not null)
        {
            _settings.QuantumLocationsPlural = configured.QuantumLocationsPlural;
            _settings.QuantumLocationsSingular = configured.QuantumLocationsSingular;
            _settings.PetLoopChoices = configured.PetLoopChoices;
        }

        var interactionService =
            context.CoreServices.GetRequiredService<InteractionService>();
        interactionService.AddModuleAsync<UserInteractions>(
            context.CoreServices).GetAwaiter().GetResult();
    }

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<PetCommandSettings>();
    }
}
