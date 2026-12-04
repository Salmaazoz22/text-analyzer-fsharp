
module TextAnalyzer.TextInput

open System
open System.IO
open System.Text

/// Turns "\r\n" and "\r" into "\n".
let normalizeNewlines (text: string) : string =
    text.Replace("\r\n", "\n").Replace("\r", "\n")

/// Reads a .txt file. Ok text, or Error with a message for the user.
let loadTextFile (path: string) : Result<string, string> =
    match Path.GetExtension(path).ToLowerInvariant() with
    | ".txt" ->
        try
            if not (File.Exists(path)) then
                Error $"File not found: {path}"
            else
                let content = File.ReadAllText(path, Encoding.UTF8)

                if String.IsNullOrWhiteSpace(content) then
                    Error "The file is empty."
                else
                    Ok content

        with
        | :? UnauthorizedAccessException ->
            Error "You don't have permission to open this file."
        | :? IOException as ex ->
            Error $"Could not read the file: {ex.Message}"
        | ex ->
            Error $"Could not read the file: {ex.Message}"

    | _ ->
        Error "Only .txt files are supported."

/// Writes text to a file (used by "Save report").
let saveTextFile (path: string) (content: string) : Result<unit, string> =
    try
        File.WriteAllText(path, content, Encoding.UTF8)
        Ok ()
    with
    | ex ->
        Error $"Could not save the file: {ex.Message}"
