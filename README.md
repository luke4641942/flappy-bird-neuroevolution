# Neural Networks (C#)

A small C# and .NET workspace for learning neural networks. The app code and its automated tests are kept in separate projects. All code will be manually written to learn core neural network theory and test my understanding in this sandbox (except initial set up). Will also give me a chance to brush up on C# at the same time.

# Learning Tasks 
- [x] Set up workspace and repo
- [x] Watch chapters 1-4 of 3Blue1Brown Deep Learning Chapters on YouTube
- [x] Build backprop engine
- [ ] Test and prove engine
- [ ] Build visual

- [ ] ## Firstpass through a single neuron
![Computation graph of a neuron](docs/images/neuron_firstpass.png)
- [ ] ## Firstpass through a single neuron
![Computation graph of a neuron with gradients](docs/images/neuron_backprop.png)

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
    
