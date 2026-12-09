# QuantumKat

QuantumKat is a Discord bot hosted by the `QuantumKat` project and extended with the plugin assemblies in `plugins`.

## Configuration

Configuration is loaded from a `.env` file next to the executable. Start by copying the root template:

```powershell
Copy-Item .env.example .env
```

Set `DISCORD_TOKEN` in `.env` to the bot token from the Discord Developer Portal. Do not commit `.env` or share its contents. The root `.gitignore` excludes it.

Available settings:

| Variable | Required | Default | Description |
| --- | --- | --- | --- |
| `DISCORD_TOKEN` | Yes | — | Discord bot token used to log in |
| `QUANTUMKAT_PLUGIN_PATH` | No | `plugins` | Plugin DLL directory; relative paths resolve from the application output directory |

Use double underscores (`__`) for nested configuration keys and indexed list entries. The equivalent environment variables from the process take precedence over values in `.env`.

## Build and run

Create `.env` from the example, then build and launch the solution:

```powershell
dotnet build .\QuantumKat.sln
dotnet run --project .\QuantumKat\QuantumKat.csproj
```

The project copies `.env` to the build output when it exists. For a published deployment, place `.env` next to the executable. In production, prefer injecting environment variables through the hosting platform's secret manager instead of deploying a `.env` file.
