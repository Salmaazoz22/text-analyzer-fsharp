module TextAnalyzer.Types

/// One word and how many times it appears.
type WordCount = { Word: string; Count: int }

/// Readability numbers for the whole text.
type ReadabilityInfo =
    { AvgSentenceLength: float     // words per sentence
      AvgWordLength: float         // letters per word
      Level: string                // e.g. "Easy", "Standard", "Difficult"
      FleschScore: float option }  // optional extra: None if not calculated

/// Everything the GUI shows after "Analyze".
type AnalysisResult =
    { Characters: int              // all characters except line breaks
      Words: int
      UniqueWords: int
      Sentences: int
      Paragraphs: int
      Frequencies: WordCount list  // all words, most frequent first
      TopWords: WordCount list     // the first N of Frequencies
      Readability: ReadabilityInfo }

let emptyReadability =
    { AvgSentenceLength = 0.0; AvgWordLength = 0.0; Level = "N/A"; FleschScore = None }

let emptyResult =
    { Characters = 0; Words = 0; UniqueWords = 0; Sentences = 0; Paragraphs = 0
      Frequencies = []; TopWords = []; Readability = emptyReadability }
