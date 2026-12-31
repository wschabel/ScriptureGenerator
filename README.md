# Scripture Generator

Scripture Generator is a desktop application for discovering Bible scriptures and their meanings. Select a category to receive a randomly chosen scripture, its verse reference, and a short, easy-to-understand explanation.

This repository contains the original Python application and its newer C# rebuild. Keeping both versions together documents the development of the project and shows how the same application was implemented using two different languages and desktop frameworks.

## Editions

| Edition | Technology | Overview |
| --- | --- | --- |
| [C#](CSharp/README.md) | C# · .NET 11 · Windows Forms | The newer Windows edition, with a themed interface and offline neural text-to-speech. |
| [Python](Python/README.md) | Python · Tkinter | The original desktop Scripture Generator. |

## Features

- 90 scriptures organized into Uplifting, Teaching, and Prayer categories.
- Random scripture selection.
- Verse references and simplified meanings.

### C# edition enhancements

- Offline, CPU-based neural text-to-speech using KittenTTS Nano INT8 and Sherpa-ONNX.
- Individual read-aloud controls with distinct voices and speaking speeds for each section.
- Asynchronous speech generation and playback.
- Dynamically positioned labels and speaker buttons.
- A gold-themed interface with custom Windows 11 title bar and border colors.
- Separated model, repository, service, and user-interface responsibilities.

## Download and installation

For a packaged C# build, check the **Releases** section of this repository. Download the Windows x64 release archive, extract all files together, and run `ScriptureGenerator.exe`.

See the [C# edition README](CSharp/README.md#installation) for complete installation instructions and system requirements.

For the original Python edition, follow the [Python README](Python/README.md).

## Repository structure

```text
ScriptureGenerator/
├── CSharp/     # Windows Forms implementation
├── Python/     # Original Tkinter implementation
└── README.md   # Repository overview
```

## Development

This project began as a Python application and was rebuilt in C# to explore .NET development, Windows Forms, layered architecture, and offline speech synthesis.

Each edition has its own README with implementation-specific requirements and build instructions.

## Third-party components

The editions use their respective language ecosystems and dependencies. The C# edition also uses [Sherpa-ONNX](https://github.com/k2-fsa/sherpa-onnx) and [KittenTTS](https://github.com/KittenML/KittenTTS). Refer to the edition-specific documentation and applicable third-party license notices.
