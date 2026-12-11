module TextAnalyzer.Report

open System
open TextAnalyzer.Types

let private formatFlesch (scoreOpt: float option) : string =
    match scoreOpt with
    | Some score -> sprintf "%.2f" score
    | None -> "not calculated"

let private formatTopWords (topWords: WordCount list) : string =
    match topWords with
    | [] -> "No words found."
    | items ->
        items
        |> List.mapi (fun idx wc -> sprintf "%d. %s - %d" (idx + 1) wc.Word wc.Count)
        |> String.concat Environment.NewLine

/// The full result as readable text (shown in the GUI and saved by "Save report").
let formatReport (result: AnalysisResult) : string =
    let nl = Environment.NewLine
    let r = result.Readability
    let topHeader = sprintf "TOP %d WORDS" result.TopWords.Length
    let topBody = formatTopWords result.TopWords
    let fleschStr = formatFlesch r.FleschScore

    String.concat nl [
        "TEXT ANALYSIS REPORT"
        "===================="
        sprintf "Characters (without line breaks): %d" result.Characters
        sprintf "Words: %d" result.Words
        sprintf "Unique words: %d" result.UniqueWords
        sprintf "Sentences: %d" result.Sentences
        sprintf "Paragraphs: %d" result.Paragraphs
        ""
        "READABILITY"
        sprintf "Average sentence length: %.2f words" r.AvgSentenceLength
        sprintf "Average word length: %.2f characters" r.AvgWordLength
        sprintf "Level: %s" r.Level
        sprintf "Flesch reading ease: %s" fleschStr
        ""
        topHeader
        topBody
    ]
