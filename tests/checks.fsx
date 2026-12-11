#load "../src/TextAnalyzer/Types.fs"
#load "../src/TextAnalyzer/TextInput.fs"
#load "../src/TextAnalyzer/TextSplit.fs"
#load "../src/TextAnalyzer/Frequency.fs"
#load "../src/TextAnalyzer/Readability.fs"
#load "../src/TextAnalyzer/Analyzer.fs"
#load "../src/TextAnalyzer/Report.fs"

open System
open System.IO
open TextAnalyzer
open TextAnalyzer.Types

let mutable passed = 0
let mutable failed = 0

let check name expected actual =
    if expected = actual then
        passed <- passed + 1
        printfn "PASS: %s" name
    else
        failed <- failed + 1
        printfn "FAIL: %s (expected %A, got %A)" name expected actual

let samplePath fileName =
    Path.Combine(__SOURCE_DIRECTORY__, "../samples", fileName)

let readSample fileName =
    File.ReadAllText(samplePath fileName)

// 1. Report.formatReport unit checks
let sampleResult : AnalysisResult =
    { Characters = 70
      Words = 18
      UniqueWords = 12
      Sentences = 4
      Paragraphs = 2
      Frequencies = []
      TopWords =
        [ { Word = "is"; Count = 3 }
          { Word = "the"; Count = 3 }
          { Word = "cat"; Count = 2 }
          { Word = "it"; Count = 2 }
          { Word = "3.5"; Count = 1 } ]
      Readability =
        { AvgSentenceLength = 4.5
          AvgWordLength = 49.0 / 18.0
          Level = "Very easy"
          FleschScore = None } }

let reportText = Report.formatReport sampleResult
check "Report: header present" true (reportText.Contains("TEXT ANALYSIS REPORT"))
check "Report: characters formatted" true (reportText.Contains("Characters (without line breaks): 70"))
check "Report: avg sentence length 2 decimals" true (reportText.Contains("Average sentence length: 4.50 words"))
check "Report: None FleschScore" true (reportText.Contains("Flesch reading ease: not calculated"))
check "Report: Top 1 word formatted" true (reportText.Contains("1. is - 3"))

let someFleschReport =
    Report.formatReport { sampleResult with Readability = { sampleResult.Readability with FleschScore = Some 82.456 } }
check "Report: Some FleschScore 2 decimals" true (someFleschReport.Contains("Flesch reading ease: 82.46"))

let emptyTopReport = Report.formatReport { sampleResult with TopWords = [] }
check "Report: empty TopWords fallback" true (emptyTopReport.Contains("No words found."))

// 2. Sample A: sample_simple.txt
let simpleText = readSample "sample_simple.txt"
let resSimple = Analyzer.analyze 5 false simpleText
check "Sample A (Simple): Characters" 70 resSimple.Characters
check "Sample A (Simple): Words" 18 resSimple.Words
check "Sample A (Simple): UniqueWords" 12 resSimple.UniqueWords
check "Sample A (Simple): Sentences" 4 resSimple.Sentences
check "Sample A (Simple): Paragraphs" 2 resSimple.Paragraphs
check "Sample A (Simple): Level" "Very easy" resSimple.Readability.Level

let resSimpleNoStop = Analyzer.analyze 5 true simpleText
let top1NoStop =
    match resSimpleNoStop.TopWords with
    | first :: _ -> Some first.Word
    | [] -> None
check "Sample A (Simple, ignore stop words): Top 1 is 'cat'" (Some "cat") top1NoStop

// 3. Sample B: sample_edge_cases.txt
let edgeText = readSample "sample_edge_cases.txt"
let resEdge = Analyzer.analyze 5 false edgeText
check "Edge: Words" 27 resEdge.Words
check "Edge: Sentences" 4 resEdge.Sentences
check "Edge: Paragraphs" 2 resEdge.Paragraphs
check "Edge: Report non-empty" true (not (String.IsNullOrWhiteSpace(Report.formatReport resEdge)))

// 4. Sample C: sample_long.txt
let longText = readSample "sample_long.txt"
let resLong = Analyzer.analyze 5 false longText
check "Long: Words" 162 resLong.Words
check "Long: Sentences" 9 resLong.Sentences
check "Long: Paragraphs" 4 resLong.Paragraphs
check "Long: TopWords count = 5" 5 resLong.TopWords.Length
check "Long: Report non-empty" true (not (String.IsNullOrWhiteSpace(Report.formatReport resLong)))

// 5. Sample D: empty.txt
let emptyText = readSample "empty.txt"
let resEmpty = Analyzer.analyze 5 false emptyText
check "Empty: Characters = 0" 0 resEmpty.Characters
check "Empty: Words = 0" 0 resEmpty.Words
check "Empty: Sentences = 0" 0 resEmpty.Sentences
check "Empty: Paragraphs = 0" 0 resEmpty.Paragraphs
check "Empty: Level = N/A" "N/A" resEmpty.Readability.Level
check "Empty: Report handles empty" true ((Report.formatReport resEmpty).Contains("No words found."))

let emptyFileLoadResult = TextInput.loadTextFile (samplePath "empty.txt")
check "Empty file loadTextFile error" (Error "The file is empty.") emptyFileLoadResult

printfn "\nSummary: %d passed, %d failed" passed failed
