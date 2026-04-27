<div align="center">
 <a href="https://daswaget.github.io/wiki/ekosyz_eng/">
   <img height="128" alt="EkosyzEng" src="https://raw.githubusercontent.com/Daswaget/daswaget.github.io/refs/heads/main/images/icon128.png">
 </a>
 <h1>EkosyzEng.Collision2D</h1>

 [![Nuget](https://img.shields.io/nuget/v/EkosyzEng.Collision2D?style=for-the-badge)](https://www.nuget.org/packages/EkosyzEng.Collision2D)
 [![Status](https://img.shields.io/badge/status-beta-orange?style=for-the-badge)](#development-status-beta)
 [![License](https://img.shields.io/badge/license-MIT-blue?style=for-the-badge)](https://opensource.org/license/MIT)
 [![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)](https://wikipedia.org/wiki/C_Sharp_(programming_language))
 
 <p><b>EkosyzEng.Collision2D</b> is an engine module that provides tools for basic 2D AABB collision detection and handling.</p>
</div>

## Getting Started

Code is distributed as NuGet packages in the form of libraries (.dll files). You can easily install the NuGet packages into your existing MonoGame project using the NuGet Package Manager UI in Visual Studio or by using the command line interface (CLI) in a terminal.

```sh
dotnet add package EkosyzEng.Collision2D --version 0.1.0
```

[View package on NuGet.org](https://www.nuget.org/packages/EkosyzEng.Collision2D)

## Engine

**EkosyzEng** is a modular, cross-platform multimedia engine for developing games and graphical applications using the **C#** programming language.

The engine is designed to provide a simple entry point while remaining scalable and maintaining a controlled level of architectural complexity as projects grow. It is built on top of **MonoGame** and uses **Arch-PureECS** as its architectural foundation.

## Ecosystem

- **EkosyzEng.Core** — engine foundation
- **Modules** (optional, can be added as needed):
  - **EkosyzEng.Render** — rendering functionality
  - **EkosyzEng.Audio** — audio processing
  - **EkosyzEng.Input** — user input handling (keyboard, mouse, gamepad)
  - *...and others*

## Development Status (Beta)

The project is currently in **beta testing**. This means:
- Core functionality is implemented and usable.
- Bugs may still be present despite testing before releases. If you encounter any issues, please report them.
- The API may change in future versions without strict backward compatibility guarantees.

## License

This project is licensed under the MIT License. See the LICENSE.txt file for details. Third-party libraries are distributed under their own licenses. Please refer to those libraries for details on the license they use.
