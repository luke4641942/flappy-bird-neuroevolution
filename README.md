# Neural Networks (C#)

A small .NET workspace for learning neural networks. The app code and its automated tests are kept in separate projects.

## Requirements

- .NET 10 SDK
- Visual Studio Code with the recommended C# Dev Kit extension

The .NET 10 SDK is installed for this user in `~/.dotnet`. Add it to the current shell's path with:

```sh
export PATH="$HOME/.dotnet:$PATH"
```

To make that setting persistent in the default macOS shell, add the same line to `~/.zprofile`, then restart VS Code. Alternatively, install the SDK system-wide with Homebrew:

```sh
brew install --cask dotnet-sdk
```

## Run and test

Run the starter app:

```sh
dotnet run --project src/NeuralNetworks
```

Run the tests:

```sh
dotnet test tests/NeuralNetworks.Tests
```

In VS Code, use **Terminal > Run Task... > dotnet test** to run the test suite.

## Project layout

- `src/NeuralNetworks` — console app and neural-network code
- `tests/NeuralNetworks.Tests` — automated unit tests
