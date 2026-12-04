module TextAnalyzer.Analyzer

open System
open TextAnalyzer.Types

/// Runs every part of the analysis and returns one result for the GUI.
let analyze (topN: int) (ignoreStopWords: bool) (text: string) : AnalysisResult =
    match text with
    | t when String.IsNullOrWhiteSpace t -> emptyResult
    | t ->
        let clean = TextInput.normalizeNewlines t
        let words = TextSplit.splitWords clean               // split the words once
        let sentenceCount = TextSplit.countSentences clean   // count the sentences once
        let frequencies = Frequency.wordFrequency ignoreStopWords words

        { Characters = TextSplit.countCharacters clean
          Words = List.length words
          UniqueWords =
            words
            |> List.map (fun w -> w.ToLowerInvariant())
            |> List.distinct
            |> List.length
          Sentences = sentenceCount
          Paragraphs = TextSplit.countParagraphs clean
          Frequencies = frequencies
          TopWords = Frequency.topWords topN frequencies
          Readability = Readability.analyzeReadability words sentenceCount }