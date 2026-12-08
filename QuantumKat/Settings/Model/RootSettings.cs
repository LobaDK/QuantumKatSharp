using System.Collections;

namespace QuantumKat.Settings.Model;

public record class RootSettings
{
    public AppSettings App { get; set; } = new();
    public DiscordSettings Discord { get; set; } = new();
    public IDictionary Plugins { get; set; } = new Dictionary<object, object>();
}
