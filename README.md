# Copy Path with Line

A Visual Studio 2022+ extension that copies the current file path and line number to the clipboard, in the form `file_path:line`. Handy for pasting locations into chats, issues, terminals and AI coding tools.

## Usage

Right-click in the code editor and open **Copy More**:

| Command | Example output |
| --- | --- |
| Copy File with Line | `C:\src\App\Program.cs:42` |
| Copy File with Method and Line | `C:\src\App\Program.cs:Main:42` |
| Copy File with Line Range | `C:\src\App\Program.cs:42-57` |
| Copy File with Method and Line Range | `C:\src\App\Program.cs:Main:42-57` |

The range commands appear only when the selection spans more than one line. A selection that ends at the start of a line does not include that line. The method name comes from the code model, so it is available for languages that have one (C#, VB, C++) and omitted otherwise.

The copied text is also shown in the status bar.

## Requirements

- Visual Studio 2022 or later (17.0 up to 19.0), x64 or Arm64
- To build: the **Visual Studio extension development** workload

## Install

Download `CopyPathWithLine.vsix` from the [latest release](https://github.com/AntreasPetsas/CopyPathWithLine/releases/latest), double-click it, then restart Visual Studio.

## Build from source

1. Open `CopyPathWithLine.slnx` in Visual Studio.
2. Build in **Release**.
3. Double-click `bin\Release\CopyPathWithLine.vsix` to install, then restart Visual Studio.

To debug, press F5. This starts an experimental instance of Visual Studio (`/rootsuffix Exp`) with the extension loaded.

## License

[MIT](LICENSE)
