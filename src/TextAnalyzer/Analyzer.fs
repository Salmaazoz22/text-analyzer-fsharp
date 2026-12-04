module TextAnalyzer.Analyzer

open TextAnalyzer.Types

/// Runs every part of the analysis and returns one result for the GUI.
let analyze (topN: int) (ignoreStopWords: bool) (text: string) : AnalysisResult =
    emptyResult // TODO (Salma Azoz)
