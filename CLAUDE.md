# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build

Open `MonopolyDeal.sln` in Visual Studio 2019+. All third-party dependencies are pre-compiled DLLs in the `Libraries/` folder — no package restore needed.

To build the installer, the [WiX Toolset](https://wixtoolset.org/releases/) must be installed separately.

To build from the command line:
```
msbuild MonopolyDeal.sln /p:Configuration=Debug
```

## Tests

Tests use MSTest (Visual Studio Test Framework). Run them via the Visual Studio Test Explorer or:
```
vstest.console.exe GameClient.Tests\bin\Debug\GameClient.Tests.dll
```

The test project (`GameClient.Tests`) currently only covers `EventLog`. Tests are in `GameClient.Tests/EventLogTests.cs`.

## Architecture

This is a **WPF (.NET Framework 4.5) client/server multiplayer card game** built on the [Lidgren Networking](https://github.com/lidgren/lidgren-network-gen3) library.

### Projects

- **GameObjects** — Shared data model (no UI dependencies). Contains `Card`, `Player`, `Deck`, `Turn`, `ActionData`, and enums (`CardType`, `PropertyType`, `ActionId`, `Datatype`). The `Deck` is generated from a `tvProfile` config file.
- **GameServer** — Console app. `ServerManager.cs` is the entire server: a polling loop over `NetServer` that receives `Datatype`-tagged messages, updates its own state, and fans out to all clients.
- **GameClient** — WPF app. `GameWindow.xaml.cs` is the main game screen; `LaunchScreen.xaml.cs` / `RoomWindow.xaml.cs` handle lobby flow.
- **AdditionalWindows** — WPF dialogs used by GameClient: `RentWindow`, `PropertyTheftWindow`, `PlayerSelectionDialog`, `MessageDialog`.
- **Utilities** — Shared helpers used by both GameClient and GameServer. `ServerUtilities.cs` handles all binary serialization/deserialization of messages over Lidgren. `ClientUtilities.cs` contains monopoly logic (rent tables, monopoly detection, win condition).
- **GameClient.Tests** — MSTest unit tests for GameClient.
- **MonopolyDealInstaller** — WiX installer project.

### Networking protocol

All messages are hand-serialized binary using Lidgren's `NetOutgoingMessage`/`NetIncomingMessage`. The `Datatype` enum (in `GameObjects/Datatype.cs`) tags every message. `ServerUtilities.SendMessage` / `ServerUtilities.ReceiveMessage` are the single entry points for all network I/O — both the server and client use the same serialization code.

**Never add a new message type without updating `Datatype`, `SendMessage`, and `ReceiveMessage` together.**

### Game state

The server is authoritative. `Player.CardsInPlay` is a `List<List<Card>>` where index 0 is always the money pile; indices 1+ are property groups. A `Card` can have its `Type` mutated at runtime when played as money or property (wild cards), so `Deck.CreateDeckFromDiscardPile` resets `Type` from the canonical `allCards` dictionary.

Win condition: 3 complete monopolies (`ClientUtilities.DetermineIfPlayerHasWon`).

### Key constants

- Default server port: `14242` (`ServerUtilities.PORT_NUMBER`)
- `ActionId` enum integer values are stored in the config file — **do not reorder them**.
- `MonopolyData` and `RentData` in `ClientUtilities` are hardcoded dictionaries mapping `PropertyType` to monopoly size and rent schedule.

### Event log

`EventLog` (`GameClient/EventLog.xaml.cs`) parses serialized event strings where card references are encoded as `[cardID]` integer tokens and renders them as inline colored badges. `IEventLog` is the interface used for testability.
