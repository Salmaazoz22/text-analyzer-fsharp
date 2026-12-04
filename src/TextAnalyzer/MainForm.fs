module TextAnalyzer.MainForm

open System.Windows.Forms

let createMainForm () : Form =
    new Form(Text = "Text Analyzer", Width = 1000, Height = 700) // TODO (Saeid)
