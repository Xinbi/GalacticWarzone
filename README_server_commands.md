# Galactic Warzone Server Commands

The Galactic Warzone server now exposes a command-based interface. Commands are resolved via dependency injection, so adding a new verb is as simple as creating a class that implements `ICommand` inside `GalacticWarzone.Server/Commands`.

## Usage

Run commands with `dotnet run`, passing the desired verb after the `--` separator:

```bash
dotnet run --project GalacticWarzone.Server -- --help
```

Generate a new galaxy with a fixed seed:

```bash
dotnet run --project GalacticWarzone.Server -- generate-galaxy --seed=1234
```

Inspect the market for a specific port:

```bash
dotnet run --project GalacticWarzone.Server -- list-market --port=alpha_prime
```

Buying and selling commodities require a player record (stored in `players.json` by default):

```bash
dotnet run --project GalacticWarzone.Server -- buy --player=Demo --port=alpha_prime --item=ore --qty=5

dotnet run --project GalacticWarzone.Server -- sell --player=Demo --port=alpha_prime --item=ore --qty=2
```

Use `save-game` to persist the current player roster after making manual edits:

```bash
dotnet run --project GalacticWarzone.Server -- save-game
```
