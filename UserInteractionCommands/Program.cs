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

    private PetCommandSettings _settings;

    public void Initialize(PluginBootstrapContext context)
    {
        _settings = (PetCommandSettings)new PetCommandSettings().GetDefaultSettings();
    }

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton(_settings);
    }
}
