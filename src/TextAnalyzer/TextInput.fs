module TextAnalyzer.TextInput

open System
open System.IO

/// Turns "\r\n" and "\r" into "\n".
let normalizeNewlines (text: string) : string =
    text // TODO (Yomna)

/// Reads a .txt file. Ok text, or Error with a message for the user.
let loadTextFile (path: string) : Result<string, string> =
    Error "Not implemented yet" // TODO (Yomna)

/// Writes text to a file (used by "Save report").
let saveTextFile (path: string) (content: string) : Result<unit, string> =
    Error "Not implemented yet" // TODO (Yomna)
