module TextAnalyzer.Frequency

open TextAnalyzer.Types

/// Common words hidden when "Ignore common words" is ticked.
let stopWords : Set<string> = Set.empty // TODO (Salma Ashraf)

/// Case-insensitive count of each word, most frequent first (ties: A to Z).
let wordFrequency (ignoreStopWords: bool) (words: string list) : WordCount list =
    [] // TODO (Salma Ashraf)

/// The first n items of an already sorted frequency list.
let topWords (n: int) (frequencies: WordCount list) : WordCount list =
    [] // TODO (Salma Ashraf)
