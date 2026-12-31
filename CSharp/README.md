# Scripture Generator — C# Edition

A Windows desktop application for discovering uplifting, teaching, and prayer-related Bible scriptures. This edition rebuilds the original Python Scripture Generator in C# with Windows Forms, a layered architecture, and offline neural text-to-speech.

## Features

- 90 scriptures organized into three categories: Uplifting, Teaching, and Prayer.
- Random scripture selection, including the verse reference, scripture text, and a short explanation.
- Individual read-aloud buttons for all three text sections.
- Offline neural speech synthesis using KittenTTS Nano INT8 through Sherpa-ONNX.
- Different voices and speaking speeds for scripture, meaning, and verse reference.
- Asynchronous speech generation and playback to keep the interface responsive.
- Dynamic label and button positioning, a themed interface, and custom Windows 11 window colors.

## Technology

- C# and .NET 11
- Windows Forms
- Sherpa-ONNX 1.13.8
- KittenTTS Nano v0.8 INT8

Speech synthesis runs locally on the CPU after the model is loaded. No Python runtime or online TTS service is required.

## Project structure

| Component | Responsibility |
| --- | --- |
| `Models/Scripture.cs` | Represents an individual scripture and its meaning. |
| `Repositories/ScriptureRepository.cs` | Stores and retrieves the categorized collection. |
| `Services/ScriptureService.cs` | Handles random scripture selection. |
| `Services/SpeechService.cs` | Loads the TTS model once and manages speech generation and playback. |
| `Assets/TTS/` | Contains the local KittenTTS model and supporting assets. |
| `Form1.cs` | Handles user interaction, presentation, and dynamic layout. |
| `Program.cs` | Initializes the application and its dependencies. |

## Installation

### System requirements

- 64-bit Windows
- Windows 11 recommended
- No separate .NET or Python installation required for the self-contained release

### Download and install

1. Navigate to the Releases section of this repository.
2. Download the latest C# Windows x64 release ZIP.
3. Extract the ZIP file to a folder of your choice.
4. Open the extracted folder.
5. Run `ScriptureGenerator.exe`.

The self-contained release includes the required .NET runtime, speech engine, and KittenTTS model files.

Keep all extracted files together. Moving the executable away from its supporting files may prevent the application from functioning correctly.

An internet connection is not required to use the application after downloading it.

### Uninstall

Close the application and delete the extracted Scripture Generator folder.

## Build and run

### Requirements

- Windows (Windows 11 recommended for the custom title bar and border colors)
- .NET 11 SDK
- The KittenTTS model files under `Assets/TTS/kitten-nano-en-v0_8-int8/`

Open the C# project in Visual Studio, restore the NuGet packages, and run it. Alternatively, from the directory containing `ScriptureGenerator.csproj`:

```powershell
dotnet restore
dotnet run
```

If the model files are missing, download and extract the [Sherpa-ONNX KittenTTS Nano INT8 model archive](https://github.com/k2-fsa/sherpa-onnx/releases/download/tts-models/kitten-nano-en-v0_8-int8.tar.bz2) into `Assets/TTS/`, keeping its directory structure intact.

## Usage

1. Select a scripture category.
2. Click **Select** to display a random scripture, its meaning, and its verse reference.
3. Click a speaker icon to listen to that section.

Speech is generated offline. A new request made while another is playing may be ignored to prevent overlapping audio.

## Package for distribution

Create a self-contained Windows x64 release:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

The published application is typically located at:

```text
bin/Release/net11.0-windows/win-x64/publish/
```

Distribute the entire publish directory together, including the native speech runtime and TTS assets. Users can extract the archive and run the executable without installing a separate .NET runtime.

## Development

This project is a C# reimplementation of the original Python edition. The separation of models, repositories, services, and UI makes it easier to maintain and extend the application.

## Third-party components

- [Sherpa-ONNX](https://github.com/k2-fsa/sherpa-onnx)
- [KittenTTS](https://github.com/KittenML/KittenTTS)

Refer to the applicable license notices for the runtime, voice model, and other third-party assets.
