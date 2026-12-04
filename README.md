# Text Analyzer (F#)

PL-3 course project: an F# Windows Forms app that analyzes text typed in the window or loaded from a `.txt` file.

It shows:

- the number of characters, words, sentences and paragraphs
- word frequency and the most frequently used words
- readability: average sentence length, average word length and a level

> Status: project skeleton. Every function exists as a stub and returns empty values until its owner's pull request is merged.

## How to run

You need the .NET 10 SDK and Windows (for the window).

```powershell
dotnet build src/TextAnalyzer
dotnet run --project src/TextAnalyzer
```

## Project structure

F# compiles the files in this order, and a file can only use the files above it:

| File | What it does | Owner |
|---|---|---|
| `Types.fs` | Shared records (`AnalysisResult`, `WordCount`, `ReadabilityInfo`) | Salma Azoz |
| `TextInput.fs` | Load `.txt` files and save reports (System.IO) | Yomna |
| `TextSplit.fs` | Split text into words, sentences and paragraphs, and count them | Rawan |
| `Frequency.fs` | Word frequency and top words | Salma Ashraf |
| `Readability.fs` | Average sentence length, average word length, level | Rowayda |
| `Analyzer.fs` | Combines every part into one `AnalysisResult` | Salma Azoz |
| `Report.fs` | The results as a text report | Zeiad |
| `MainForm.fs` | The Windows Forms window | Saeid |
| `Program.fs` | Starts the app | Salma Azoz |

Other folders: `samples/` (test texts), `tests/` (checks script), `docs/` (setup guide, expected results, test checklist).

## Team workflow

- Each member works on their own branch and only in their own files.
- Nobody pushes to `main`. Open a pull request; the team lead merges it.
- Only the team lead edits `TextAnalyzer.fsproj`, because it holds the compile order.
- All work must be on GitHub before Thursday 17 December 2026.
