module TextAnalyzer.MainForm

open System
open System.Globalization
open System.Windows.Forms
open TextAnalyzer.Types

let private fmt2 (x: float) = x.ToString("F2", CultureInfo.InvariantCulture)

/// Result -> the 9 strings shown on the right, in the same order as `resultNames`.
let private resultToStrings (r: AnalysisResult) : string list =
    [ string r.Characters
      string r.Words
      string r.UniqueWords
      string r.Sentences
      string r.Paragraphs
      fmt2 r.Readability.AvgSentenceLength
      fmt2 r.Readability.AvgWordLength
      r.Readability.Level
      (match r.Readability.FleschScore with
       | Some score -> fmt2 score
       | None -> "not calculated") ]

let private resultNames =
    [ "Characters"; "Words"; "Unique words"; "Sentences"; "Paragraphs"
      "Average sentence length"; "Average word length"; "Level"; "Flesch score" ]

let createMainForm () : Form =
    let form =
        new Form(Text = "Text Analyzer", Width = 1000, Height = 700,
                 StartPosition = FormStartPosition.CenterScreen)

    // ---------------- Left side: input ----------------
    let inputLabel =
        new Label(Text = "Type or paste text (leave an empty line between paragraphs)",
                  AutoSize = true)

    let textBox =
        new TextBox(Multiline = true, ScrollBars = ScrollBars.Vertical,
                    AcceptsReturn = true, Dock = DockStyle.Fill)

    let loadBtn    = new Button(Text = "Load .txt file", AutoSize = true)
    let analyzeBtn = new Button(Text = "Analyze", AutoSize = true)
    let saveBtn    = new Button(Text = "Save report", AutoSize = true)
    let clearBtn   = new Button(Text = "Clear", AutoSize = true)

    let buttonsPanel = new FlowLayoutPanel(AutoSize = true, Dock = DockStyle.Fill)
    buttonsPanel.Controls.AddRange [| loadBtn :> Control; analyzeBtn :> Control; saveBtn :> Control; clearBtn :> Control |]

    let topNLabel = new Label(Text = "Top words:", AutoSize = true, Margin = Padding(3, 6, 3, 0))
    let topN =
        new NumericUpDown(Minimum = 1M, Maximum = 50M, Value = 10M, Width = 60)
    let ignoreCommon =
        new CheckBox(Text = "Ignore common words (the, is, and ...)", AutoSize = true)

    let optionsPanel = new FlowLayoutPanel(AutoSize = true, Dock = DockStyle.Fill)
    optionsPanel.Controls.AddRange [| topNLabel :> Control; topN :> Control; ignoreCommon :> Control |]

    let left = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4)
    left.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    left.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    left.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    left.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    left.Controls.Add(inputLabel, 0, 0)
    left.Controls.Add(textBox, 0, 1)
    left.Controls.Add(buttonsPanel, 0, 2)
    left.Controls.Add(optionsPanel, 0, 3)

    // ---------------- Right side: results ----------------
    let resultsTable =
        new TableLayoutPanel(AutoSize = true, Dock = DockStyle.Fill,
                             ColumnCount = 2, RowCount = List.length resultNames)

    // one value Label per result name, kept in a list (same order as resultNames)
    let valueLabels =
        resultNames
        |> List.mapi (fun row name ->
            let nameLabel  = new Label(Text = name + ":", AutoSize = true)
            let valueLabel = new Label(Text = "-", AutoSize = true)
            resultsTable.Controls.Add(nameLabel, 0, row)
            resultsTable.Controls.Add(valueLabel, 1, row)
            valueLabel)

    let topList =
        new ListView(View = View.Details, FullRowSelect = true,
                     GridLines = true, Dock = DockStyle.Fill)
    topList.Columns.Add("Rank", 60) |> ignore
    topList.Columns.Add("Word", 200) |> ignore
    topList.Columns.Add("Count", 80) |> ignore

    let right = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2)
    right.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    right.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    right.Controls.Add(resultsTable, 0, 0)
    right.Controls.Add(topList, 0, 1)

    // ---------------- Bottom: status ----------------
    let status = new Label(Text = "Ready.", AutoSize = true)

    // ---------------- Root layout ----------------
    let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2)
    root.Padding <- Padding(10)
    root.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    root.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    root.Controls.Add(left, 0, 0)
    root.Controls.Add(right, 1, 0)
    root.Controls.Add(status, 0, 1)
    root.SetColumnSpan(status, 2)
    form.Controls.Add root

    // ---------------- State ----------------
    // `let mutable` can't be captured by click handlers, so we use a ref cell.
    let lastResult : AnalysisResult option ref = ref None

    // ---------------- Helpers ----------------
    let showResult (r: AnalysisResult) =
        List.zip valueLabels (resultToStrings r)
        |> List.iter (fun (lbl, text) -> lbl.Text <- text)

        topList.Items.Clear()
        r.TopWords
        |> Seq.iteri (fun i wc ->
            let item = new ListViewItem(string (i + 1))
            item.SubItems.Add wc.Word |> ignore
            item.SubItems.Add(string wc.Count) |> ignore
            topList.Items.Add item |> ignore)

    let resetResults () =
        valueLabels |> List.iter (fun lbl -> lbl.Text <- "-")
        topList.Items.Clear()
        lastResult.Value <- None

    // ---------------- Event handlers ----------------
    analyzeBtn.Click.Add(fun _ ->
        if String.IsNullOrWhiteSpace textBox.Text then
            status.Text <- "Please type or load some text first."
            MessageBox.Show "Please type or load some text first." |> ignore
        else
            let result = Analyzer.analyze (int topN.Value) ignoreCommon.Checked textBox.Text
            lastResult.Value <- Some result
            showResult result
            status.Text <- "Analysis complete.")

    loadBtn.Click.Add(fun _ ->
        use dialog = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt")
        if dialog.ShowDialog() = DialogResult.OK then
            match TextInput.loadTextFile dialog.FileName with
            | Ok text ->
                // TextBox needs \r\n for line breaks
                textBox.Text <- text.Replace("\r\n", "\n").Replace("\n", "\r\n")
                resetResults ()
                status.Text <- sprintf "Loaded: %s" dialog.FileName
            | Error msg ->
                status.Text <- msg)

    saveBtn.Click.Add(fun _ ->
        match lastResult.Value with
        | None ->
            status.Text <- "Analyze first."
            MessageBox.Show "Analyze first." |> ignore
        | Some result ->
            use dialog = new SaveFileDialog(Filter = "Text files (*.txt)|*.txt", DefaultExt = "txt")
            if dialog.ShowDialog() = DialogResult.OK then
                match TextInput.saveTextFile dialog.FileName (Report.formatReport result) with
                | Ok () -> status.Text <- sprintf "Report saved: %s" dialog.FileName
                | Error msg -> status.Text <- msg)

    clearBtn.Click.Add(fun _ ->
        textBox.Clear()
        resetResults ()
        status.Text <- "Cleared.")

    form
