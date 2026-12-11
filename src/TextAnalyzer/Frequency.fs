module TextAnalyzer.Frequency

open TextAnalyzer.Types

/// Common words hidden when "Ignore common words" is ticked.
let stopWords : Set<string> =
    set [ "the"; "a"; "an"; "and"; "or"; "but"; "is"; "are"; "was"; "were"
          "be"; "to"; "of"; "in"; "on"; "at"; "for"; "with"; "it"; "this"
          "that"; "as"; "by"; "from"; "i"; "you"; "he"; "she"; "we"; "they" ]

/// Case-insensitive count of each word, most frequent first (ties: A to Z).
let wordFrequency (ignoreStopWords: bool) (words: string list) : WordCount list =
    words
    |> List.map (fun w -> w.ToLowerInvariant())
    |> List.filter (fun w -> not ignoreStopWords || not (stopWords.Contains w))
    |> List.countBy id
    |> List.map (fun (w, c) -> { Word = w; Count = c })
    |> List.sortBy (fun wc -> (-wc.Count, wc.Word))

/// The first n items of an already sorted frequency list.
let topWords (n: int) (frequencies: WordCount list) : WordCount list =
    match n with
    | _ when n <= 0 -> []
    | _ -> List.truncate n frequencies