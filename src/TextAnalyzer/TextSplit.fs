module TextAnalyzer.TextSplit

open System

// ---------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------

/// A null string is treated as empty text, so nothing can crash.
let private safe (text: string) : string =
    if isNull text then "" else text

/// Characters that end a sentence (. ! ? and the Arabic question mark U+061F).
let private isEndMark (c: char) : bool =
    c = '.' || c = '!' || c = '?' || c = '\u061F'

/// Titles whose dot does not end a sentence (compared in lowercase).
let private titles : Set<string> =
    set [ "dr"; "mr"; "mrs"; "ms"; "prof" ]

/// cur is stored reversed, so the letters at its start are the word just before the dot.
let private endsWithTitle (cur: char list) : bool =
    let word =
        cur
        |> List.takeWhile Char.IsLetter
        |> List.rev
        |> List.toArray
        |> String
    titles.Contains(word.ToLowerInvariant())

/// Turns a reversed list of characters back into a string.
let private ofRevChars (revChars: char list) : string =
    revChars |> List.rev |> List.toArray |> String

// ---------------------------------------------------------------
// splitWords
// Letters and digits make a word.
// ' or - is kept between two letters   (don't, well-known)
// . or , is kept between two digits    (3.5, 1,000)
// Everything else separates words. Original case is kept.
// ---------------------------------------------------------------

let splitWords (text: string) : string list =
    // cur = characters of the current word (reversed), acc = finished words (reversed)
    let rec go (chars: char list) (cur: char list) (acc: string list) : string list =
        // Adds the current word (if any) to the finished words
        let flush () =
            match cur with
            | [] -> acc
            | _ -> ofRevChars cur :: acc

        match chars with
        | [] -> List.rev (flush ())

        // ' or - between two letters: the word continues
        | m :: b :: rest
            when (m = '\'' || m = '-')
                 && (match cur with
                     | p :: _ -> Char.IsLetter p
                     | [] -> false)
                 && Char.IsLetter b ->
            go rest (b :: m :: cur) acc

        // . or , between two digits: the word continues
        | m :: b :: rest
            when (m = '.' || m = ',')
                 && (match cur with
                     | p :: _ -> Char.IsDigit p
                     | [] -> false)
                 && Char.IsDigit b ->
            go rest (b :: m :: cur) acc

        // a letter or digit belongs to the current word
        | c :: rest when Char.IsLetterOrDigit c ->
            go rest (c :: cur) acc

        // anything else separates words
        | _ :: rest ->
            go rest [] (flush ())

    go (List.ofSeq (safe text)) [] []

// ---------------------------------------------------------------
// splitSentences
// A sentence ends at . ! ? or the Arabic question mark (U+061F)   (repeated marks like ... or ?! stay
// in the same sentence). A dot between two digits is not an end.
// The last part counts even without an end mark.
// Parts without any letter or digit are dropped.
// ---------------------------------------------------------------

let splitSentences (text: string) : string list =
    // A sentence is kept only if it has at least one letter or digit
    let finish (revChars: char list) (acc: string list) : string list =
        let sentence = (ofRevChars revChars).Trim()
        if sentence |> Seq.exists Char.IsLetterOrDigit then sentence :: acc
        else acc

    // cur = characters of the current sentence (reversed), acc = finished sentences (reversed)
    let rec go (chars: char list) (cur: char list) (acc: string list) : string list =
        match chars with
        | [] -> List.rev (finish cur acc)

        // a dot between two digits (3.5) is not a sentence end
        | '.' :: b :: rest
            when (match cur with
                  | p :: _ -> Char.IsDigit p
                  | [] -> false)
                 && Char.IsDigit b ->
            go rest (b :: '.' :: cur) acc

        // a dot right after a title (Dr. Mr. Mrs. Ms. Prof.) is not a sentence end
        | '.' :: rest
            when endsWithTitle cur
                 && (match rest with
                     | n :: _ -> not (isEndMark n)
                     | [] -> true) ->
            go rest ('.' :: cur) acc

        // an end mark: take the whole run of marks (..., ?!, !!!) and close the sentence
        | c :: _ when isEndMark c ->
            let marks = chars |> List.takeWhile isEndMark
            let rest = chars |> List.skip marks.Length
            go rest [] (finish (List.rev marks @ cur) acc)

        // any other character belongs to the current sentence
        | c :: rest ->
            go rest (c :: cur) acc

    go (List.ofSeq (safe text)) [] []

// ---------------------------------------------------------------
// splitParagraphs
// Paragraphs are blocks of lines separated by one or more empty
// lines (a line with only spaces counts as empty).
// '\r' at the end of lines (Windows files) is removed.
// ---------------------------------------------------------------

let splitParagraphs (text: string) : string list =
    let lines =
        (safe text).Split('\n')
        |> Array.toList
        |> List.map (fun line -> line.TrimEnd('\r'))

    // Adds the current block of lines (if any) to the finished paragraphs
    let flush (cur: string list) (acc: string list) : string list =
        match cur with
        | [] -> acc
        | _ -> (cur |> List.rev |> String.concat "\n") :: acc

    // cur = lines of the current paragraph (reversed), acc = finished paragraphs (reversed)
    let rec go (remaining: string list) (cur: string list) (acc: string list) : string list =
        match remaining with
        | [] -> List.rev (flush cur acc)
        | line :: rest when String.IsNullOrWhiteSpace line ->
            go rest [] (flush cur acc)
        | line :: rest ->
            go rest (line :: cur) acc

    go lines [] []

// ---------------------------------------------------------------
// Counts
// ---------------------------------------------------------------

/// All characters except '\r' and '\n'.
let countCharacters (text: string) : int =
    safe text
    |> Seq.filter (fun c -> c <> '\r' && c <> '\n')
    |> Seq.length

let countWords (text: string) : int =
    text |> splitWords |> List.length

let countSentences (text: string) : int =
    text |> splitSentences |> List.length

let countParagraphs (text: string) : int =
    text |> splitParagraphs |> List.length
