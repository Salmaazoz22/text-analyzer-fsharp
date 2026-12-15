module TextAnalyzer.Readability

open System
open TextAnalyzer.Types

/// Words per sentence. Returns 0.0 when there are no sentences (no division by zero).
let averageSentenceLength (wordCount: int) (sentenceCount: int) : float =
    match sentenceCount with
    | n when n <= 0 -> 0.0
    | n -> float wordCount / float n   // convert to float BEFORE dividing (18 / 4 = 4 with ints)

/// Number of letters and digits in one word (' - . , are not counted).
let private letterCount (word: string) : int =
    word |> Seq.filter (fun c -> Char.IsLetterOrDigit c) |> Seq.length

/// Average number of letters and digits per word. 0.0 for an empty list.
let averageWordLength (words: string list) : float =
    match words with
    | [] -> 0.0
    | _ ->
        let totalLetters = words |> List.sumBy letterCount
        float totalLetters / float (List.length words)

/// The team scale: average sentence length -> level. Our own simple scale, not an official standard.
let readabilityLevel (avgSentenceLength: float) : string =
    match avgSentenceLength with
    | a when a <= 0.0 -> "N/A"
    | a when a < 10.0 -> "Very easy"
    | a when a < 15.0 -> "Easy"
    | a when a < 21.0 -> "Standard"
    | a when a < 26.0 -> "Difficult"
    | _ -> "Very difficult"

/// Builds the ReadabilityInfo record for the GUI.
let analyzeReadability (words: string list) (sentenceCount: int) : ReadabilityInfo =
    let avgSentence = averageSentenceLength (List.length words) sentenceCount
    { AvgSentenceLength = avgSentence
      AvgWordLength = averageWordLength words
      Level = readabilityLevel avgSentence }