using System.Text.Json.Serialization;
namespace UserInteractionCommands.Settings.Model;

public record class PetCommandSettings
{
    public IEnumerable<string> QuantumLocationsPlural { get; set; } =
        ["dimensions", "universes", "realities", "timelines"];

    public IEnumerable<string> QuantumLocationsSingular { get; set; } =
        ["dimension", "universe", "reality", "timeline"];

    public IEnumerable<string> PetLoopChoices { get; set; } =
        ["pet", "pat", "petting", "patting"];

    public static List<string> PromptForQuantumLocationsPlural()
    {
        List<string> locations = [];
        string? input = null;

        Console.WriteLine("Do you want to use the default plural quantum locations? (Y/n) ['dimensions', 'universes', 'realities', 'timelines']");
        ConsoleKeyInfo response = Console.ReadKey();
        if (response.Key == ConsoleKey.Y || response.Key == ConsoleKey.Enter)
        {
            return ["dimensions", "universes", "realities", "timelines"];
        }

        while (input != "")
        {
            Console.WriteLine("Please provide a location for the pet to possibly originate from in plural. Press Enter without typing anything to stop adding locations: ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                locations.Add(input);
            }
        }

        return locations;
    }

    public static List<string> PromptForQuantumLocationsSingular()
    {
        List<string> locations = [];
        string? input = null;

        Console.WriteLine("Do you want to use the default singular quantum locations? (Y/n) ['dimension', 'universe', 'reality', 'timeline']");
        ConsoleKeyInfo response = Console.ReadKey();
        if (response.Key == ConsoleKey.Y || response.Key == ConsoleKey.Enter)
        {
            return ["dimension", "universe", "reality", "timeline"];
        }

        while (input != "")
        {
            Console.WriteLine("Please provide a location for the pet to possibly originate from in singular. Press Enter without typing anything to stop adding locations: ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                locations.Add(input);
            }
        }

        return locations;
    }

    public static List<string> PromptForPetLoopChoices()
    {
        List<string> locations = [];
        string? input = null;

        Console.WriteLine("Do you want to use the default pet loop choices? (Y/n) ['pet', 'pat', 'petting', 'patting']");
        ConsoleKeyInfo response = Console.ReadKey();
        if (response.Key == ConsoleKey.Y || response.Key == ConsoleKey.Enter)
        {
            return ["pet", "pat", "petting", "patting"];
        }

        while (input != "")
        {
            Console.WriteLine("Please provide the possible pet choices when the bot enters a petloop. Press Enter without typing anything to stop adding locations: ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                locations.Add(input);
            }
        }

        return locations;
    }

}
