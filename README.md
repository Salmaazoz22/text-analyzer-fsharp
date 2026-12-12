# Text Analyzer (F#)

PL-3 course project: an F# Windows Forms app that analyzes text typed in the window, loaded from a `.txt` file, or dropped onto the window.

![Text Analyzer after analyzing a short text](docs/screenshots/main.png)

## Features

| Feature | What it shows |
|---|---|
| Input | Type or paste text, load a `.txt` file (Load button or drag and drop) |
| Counts | Characters (without line breaks), words, unique words, sentences, paragraphs |
| Word frequency | How many times each word appears, ignoring upper/lower case |
| Most frequent words | Top N words (1–50, default 10) with a bar for each count, and an option to ignore common words (the, is, and, ...) |
| Readability | Average sentence length, average word length, and a level from "Very easy" to "Very difficult" |
| Output | Results in the window, and "Save report" writes them to a `.txt` file |

## How to run

You need the **.NET 10 SDK** and **Windows** (the window uses Windows Forms). The full setup is in [docs/setup_guide.md](docs/setup_guide.md).

```powershell
git clone https://github.com/Salmaazoz22/text-analyzer-fsharp.git
cd text-analyzer-fsharp
dotnet build src/TextAnalyzer
dotnet run --project src/TextAnalyzer
```

## How to use

1. Type or paste text, click **Load .txt file**, or drag a `.txt` file onto the text box. Leave an empty line between paragraphs.
2. Click **Analyze** or press **Ctrl+Enter**.
3. Change **Top words** or tick **Ignore common words**, then analyze again.
4. Click **Save report** to save the results as a `.txt` file.

## How the text is counted

- **Word:** letters and digits. `don't` and `well-known` are one word, and so are numbers like `3.5` and `1,000`.
- **Sentence:** ends at `.` `!` `?` or the Arabic `؟`. Repeated marks like `...` or `?!` end one sentence. A dot between two digits (`3.5`) or after Dr, Mr, Mrs, Ms or Prof does not end a sentence. The last part counts even without an end mark.
- **Paragraph:** a block of lines separated by one or more empty lines.
- **Readability level** (our own simple scale, based on the average sentence length):

| Average sentence length | Level |
|---|---|
| less than 10 words | Very easy |
| 10 to less than 15 | Easy |
| 15 to less than 21 | Standard |
| 21 to less than 26 | Difficult |
| 26 or more | Very difficult |

## Project structure

F# compiles the files in this order, and a file can only use the files above it:

| File | What it does | Owner |
|---|---|---|
| `Types.fs` | Shared records (`AnalysisResult`, `WordCount`, `ReadabilityInfo`) | Salma Azoz |
| `TextInput.fs` | Load `.txt` files and save reports with System.IO, returning `Result` | Yomna Ahmed |
| `TextSplit.fs` | Split text into words, sentences and paragraphs, and count them | Rawan Essam |
| `Frequency.fs` | Word frequency, common words, top words | Salma Ashraf |
| `Readability.fs` | Average sentence length, average word length, level | Rowayda Khairy |
| `Analyzer.fs` | Runs every part and returns one `AnalysisResult` | Salma Azoz |
| `Report.fs` | The results as a text report | Zeiad Saher |
| `MainForm.fs` | The Windows Forms window | Mohammed Saied (redesign: Salma Azoz) |
| `Program.fs` | Starts the window on an STA thread (needed for drag and drop) | Salma Azoz |

Other folders: `samples/` (test texts), `tests/` (checks script), `docs/` (setup guide, expected results, screenshots).

## F# features we used

- **Sequences and lists:** `List.map`, `List.countBy`, `List.sortBy`, `List.iteri`, `Seq.filter` and pipelines with `|>`.
- **Pattern matching:** splitting words and sentences character by character, `when` guards for the readability level, matching on `Result` (`Ok` / `Error`) and `Option` (`Some` / `None`).
- **File handling (System.IO):** `File.Exists`, `File.ReadAllText`, `File.WriteAllText`, `Path.GetExtension`, with `try ... with` for errors.
- **Records and discriminated unions:** `AnalysisResult`, `WordCount`, and in the window `StatusKind` and `ButtonKind`.
- **Immutable values:** the window uses `ref` cells instead of `let mutable` for the little state it needs.

## Tests

```powershell
dotnet fsi tests/checks.fsx
```

It checks every part against the sample texts in `samples/`. The expected numbers are in [docs/expected_results.md](docs/expected_results.md). Result: **30 passed, 0 failed**.

## Screenshots

A longer text, loaded from `samples/sample_long.txt`:

![Long text analyzed](docs/screenshots/long_text.png)

An error, shown in red when a file is not `.txt`:

![Error message](docs/screenshots/error.png)

## Known limitations

- Only Dr, Mr, Mrs, Ms and Prof are treated as abbreviations; other dots such as "e.g." can end a sentence.
- The common-words list is English only.
- Paragraphs need an empty line between them.
- The Flesch reading ease score is not calculated yet; the window shows "not calculated".

## Team

| Member | Part | GitHub |
|---|---|---|
| Salma Azoz (team lead) | Skeleton, Analyzer, integration, UI redesign | [Salmaazoz22](https://github.com/Salmaazoz22) |
| Rawan Essam | Text splitting and counts | [rawanessaam](https://github.com/rawanessaam) |
| Salma Ashraf | Word frequency and top words | [beverley505](https://github.com/beverley505) |
| Rowayda Khairy | Readability | [RowaydaMohamed](https://github.com/RowaydaMohamed) |
| Yomna Ahmed | File input and output, setup guide | [yomnaelhamouly](https://github.com/yomnaelhamouly) |
| Mohammed Saied | GUI (Windows Forms) | [mohammed-sa3ied](https://github.com/mohammed-sa3ied) |
| Zeiad Saher | Report and tests | [ZeiadSaher](https://github.com/ZeiadSaher) |

## How we worked with Git

- `main` holds the working version.
- Each member worked on their own branch (for example `feature/text-split`) and opened a pull request.
- The team lead reviewed each pull request and merged it into `main`.
