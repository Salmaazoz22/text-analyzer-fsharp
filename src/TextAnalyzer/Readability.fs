module TextAnalyzer.Readability

open TextAnalyzer.Types

let averageSentenceLength (wordCount: int) (sentenceCount: int) : float = 0.0 // TODO (Rowayda)
let averageWordLength (words: string list) : float = 0.0                      // TODO (Rowayda)
let readabilityLevel (avgSentenceLength: float) : string = "N/A"              // TODO (Rowayda)

// Optional extra
let countSyllables (word: string) : int = 0                                   // TODO (Rowayda, optional)
let fleschReadingEase (words: string list) (sentenceCount: int) : float option = None // TODO (Rowayda, optional)

let analyzeReadability (words: string list) (sentenceCount: int) : ReadabilityInfo =
    emptyReadability // TODO (Rowayda)
