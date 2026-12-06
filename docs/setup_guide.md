# Text Analyzer - Setup Guide

## 1. Prerequisites

Install the following tools:

- .NET 10 SDK for Windows x64.
- Git.
- Visual Studio 2026 Community with the .NET desktop development workload and F# support, or Visual Studio Code with the Ionide-fsharp extension.

Visual Studio 2022 cannot target .NET 10.

Check the .NET installation:

```bash
dotnet --version
```

Expected output: a version starting with `10.0.`.

Check Git:

```bash
git --version
```

## 2. Configure Git

Set your Git identity:

```bash
git config --global user.name "Your Name"
git config --global user.email "your-email@example.com"
```

Verify:

```bash
git config --global --list
```

## 3. Clone the Repository

Clone the repository:

```bash
git clone https://github.com/Salmaazoz22/text-analyzer-fsharp.git
cd text-analyzer-fsharp
```

Create your assigned feature branch:

```bash
git checkout -b feature/<your-part>
```

Replace `<your-part>` with the branch name specified in your individual task file.

If your assigned branch already exists locally, switch to it instead:

```bash
git checkout feature/<your-part>
```

## 4. Build the Project

From the repository root, run:

```bash
dotnet build src/TextAnalyzer
```

Expected result:

```text
Build succeeded.
```

## 5. Run the Application

On Windows, run:

```bash
dotnet run --project src/TextAnalyzer
```

The Windows Forms application should open.

## 6. Manual File Input/Output Testing

The TextInput module can be tested using F# Interactive.

Start F# Interactive from the repository root:

```bash
dotnet fsi
```

Load the TextInput module:

```fsharp
#load "src/TextAnalyzer/TextInput.fs";;
```

Test loading a text file:

```fsharp
TextAnalyzer.TextInput.loadTextFile "sample.txt";;
```

Test saving a text file:

```fsharp
TextAnalyzer.TextInput.saveTextFile "output.txt" "Sample text";;
```

Make sure to test the following cases:

- Loading a valid `.txt` file.
- Loading an empty file.
- Loading a file with an unsupported extension.
- Loading a file that does not exist.
- Saving text to a file.
- Normalizing different newline formats.

## 7. Important Notes

- Windows is required to run the Windows Forms application.
- UTF-8 encoding supports English and Arabic text.
- Work only on your assigned Git branch.
- Never push directly to `main`.
- Do not modify `TextAnalyzer.fsproj` unless you are the team lead.