module TextAnalyzer.MainForm

open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Globalization
open System.Windows.Forms
open TextAnalyzer.Types

// =====================================================================
// 1. Colors and fonts (the design palette, defined once)
// =====================================================================

let private hex (code: string) : Color = ColorTranslator.FromHtml code

let private headerBg      = hex "#1E1B4B"   // dark indigo header
let private subtitleColor = hex "#C7D2FE"   // light indigo text in the header
let private accent        = hex "#4F46E5"   // main accent (Analyze button, bars)
let private accentHover   = hex "#4338CA"
let private accentPressed = hex "#3730A3"
let private accentSoft    = hex "#EEF2FF"   // very light accent (hover of white buttons)
let private accentSoft2   = hex "#E0E7FF"
let private windowBg      = hex "#F5F6FA"
let private cardBorder    = hex "#E5E7EB"
let private inputBg       = hex "#F9FAFB"
let private textDark      = hex "#111827"
let private successColor  = hex "#16A34A"
let private errorColor    = hex "#DC2626"
let private infoColor     = hex "#6B7280"

let private uiFont        = new Font("Segoe UI", 10f)
let private boldFont      = new Font("Segoe UI", 10f, FontStyle.Bold)
let private titleFont     = new Font("Segoe UI", 17f, FontStyle.Bold)
let private cardTitleFont = new Font("Segoe UI Semibold", 11f)
let private bigNumberFont = new Font("Segoe UI", 16f, FontStyle.Bold)
let private levelFont     = new Font("Segoe UI", 12f, FontStyle.Bold)   // "Very difficult" must fit
let private captionFont   = new Font("Segoe UI", 9f)
let private smallBoldFont = new Font("Segoe UI", 8.5f, FontStyle.Bold)

/// Color of the readability level (pattern matching on the level text).
let private levelColor (level: string) : Color =
    match level with
    | "Very easy"      -> hex "#16A34A"
    | "Easy"           -> hex "#65A30D"
    | "Standard"       -> hex "#CA8A04"
    | "Difficult"      -> hex "#EA580C"
    | "Very difficult" -> hex "#DC2626"
    | _                -> infoColor     // "N/A" or no result yet

/// The three kinds of status message, each with its own color.
type private StatusKind =
    | SuccessMsg
    | ErrorMsg
    | InfoMsg

let private statusColor (kind: StatusKind) : Color =
    match kind with
    | SuccessMsg -> successColor
    | ErrorMsg   -> errorColor
    | InfoMsg    -> infoColor

/// Primary = filled accent button (Analyze); Secondary = white with accent border.
type private ButtonKind =
    | Primary
    | Secondary

// =====================================================================
// 2. Result -> text (same 9 values as before)
// =====================================================================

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

// =====================================================================
// 3. Small reusable UI helpers
// =====================================================================

/// Draws a thin light-gray border around a control (used for every card).
let private addBorder (c: Control) =
    c.Paint.Add(fun e ->
        use pen = new Pen(cardBorder)
        e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1))
    // redraw the border when the size changes, otherwise old lines stay on screen
    c.Resize.Add(fun _ -> c.Invalidate())

/// Flat button style with hover / pressed colors.
let private styleButton (kind: ButtonKind) (b: Button) =
    b.FlatStyle <- FlatStyle.Flat
    b.AutoSize <- true
    b.Dock <- DockStyle.Fill               // fill its cell in the button row
    b.Padding <- Padding(6, 3, 6, 3)        // extra inner space = softer, "rounded" look
    b.Margin <- Padding(3, 0, 3, 10)
    b.Cursor <- Cursors.Hand
    b.UseVisualStyleBackColor <- false
    match kind with
    | Primary ->
        b.BackColor <- accent
        b.ForeColor <- Color.White
        b.Font <- boldFont
        b.FlatAppearance.BorderSize <- 0
        b.FlatAppearance.MouseOverBackColor <- accentHover
        b.FlatAppearance.MouseDownBackColor <- accentPressed
    | Secondary ->
        b.BackColor <- Color.White
        b.ForeColor <- accent
        b.Font <- uiFont
        b.FlatAppearance.BorderSize <- 1
        b.FlatAppearance.BorderColor <- accent
        b.FlatAppearance.MouseOverBackColor <- accentSoft
        b.FlatAppearance.MouseDownBackColor <- accentSoft2
        // gray border while disabled (e.g. "Save report" before analyzing)
        b.EnabledChanged.Add(fun _ ->
            b.FlatAppearance.BorderColor <- (if b.Enabled then accent else cardBorder))

/// A white card with a title on top and `content` below it.
let private makeCard (title: string) (content: Control) : TableLayoutPanel =
    let card =
        new TableLayoutPanel(Dock = DockStyle.Fill, BackColor = Color.White,
                             ColumnCount = 1, RowCount = 2,
                             Padding = Padding(14, 8, 14, 10), Margin = Padding(6),
                             AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink)
    card.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    card.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    card.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    let titleLabel =
        new Label(Text = title, AutoSize = true, Font = cardTitleFont,
                  ForeColor = textDark, Margin = Padding(0, 0, 0, 6))
    content.Dock <- DockStyle.Fill
    card.Controls.Add(titleLabel, 0, 0)
    card.Controls.Add(content, 0, 1)
    addBorder card
    card

/// A "big number" card: colored strip on the left, big value, small caption.
/// Returns the card, the strip (so its color can change) and the value label.
let private makeStatCard (caption: string) (stripColor: Color) =
    let strip = new Panel(Dock = DockStyle.Fill, BackColor = stripColor, Margin = Padding(0))
    let value =
        new Label(Text = "-", AutoSize = true, Font = bigNumberFont, ForeColor = textDark,
                  Anchor = (AnchorStyles.Left ||| AnchorStyles.Bottom),
                  Margin = Padding(12, 4, 6, 0))
    let captionLabel =
        new Label(Text = caption, AutoSize = true, Font = captionFont, ForeColor = infoColor,
                  Margin = Padding(14, 0, 6, 6))
    let card =
        new TableLayoutPanel(Dock = DockStyle.Fill, BackColor = Color.White,
                             ColumnCount = 2, RowCount = 2,
                             Padding = Padding(1), Margin = Padding(6),
                             AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink)
    card.ColumnStyles.Add(ColumnStyle(SizeType.Absolute, 5.0f)) |> ignore      // the strip
    card.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    card.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore           // value
    card.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore                  // caption
    card.Controls.Add(strip, 0, 0)
    card.SetRowSpan(strip, 2)
    card.Controls.Add(value, 1, 0)
    card.Controls.Add(captionLabel, 1, 1)
    addBorder card
    card, strip, value

/// Rounded rectangle path, used for the bars in "Top words".
let private roundedRect (r: RectangleF) (radius: float32) : GraphicsPath =
    let d = radius * 2.0f
    let path = new GraphicsPath()
    path.AddArc(r.X, r.Y, d, d, 180.0f, 90.0f)
    path.AddArc(r.Right - d, r.Y, d, d, 270.0f, 90.0f)
    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0.0f, 90.0f)
    path.AddArc(r.X, r.Bottom - d, d, d, 90.0f, 90.0f)
    path.CloseFigure()
    path

/// A Panel that is double-buffered (no flicker) and repaints itself on resize.
type private BarPanel() as this =
    inherit Panel()
    do
        this.SetStyle(ControlStyles.AllPaintingInWmPaint
                      ||| ControlStyles.OptimizedDoubleBuffer
                      ||| ControlStyles.UserPaint
                      ||| ControlStyles.ResizeRedraw, true)

/// Height of one row in the "Top words" table (follows the font, so it scales with DPI).
let private topRowHeight = uiFont.Height * 8 / 5

/// Paints the "Top words" table: Rank | Word | Count | bar.
/// Each bar is proportional to the highest count.
let private drawTopWords (panel: Panel) (words: WordCount list) (g: Graphics) =
    let rowH = topRowHeight
    let pad = 8
    let width = panel.ClientSize.Width
    // column positions
    let rankX, rankW = pad, uiFont.Height * 3
    let wordX = rankX + rankW
    let wordW = max 90 (width * 28 / 100)
    let countX, countW = wordX + wordW, uiFont.Height * 3
    let barX = countX + countW
    let barW = max 20 (width - barX - pad * 2)
    let flags = TextFormatFlags.VerticalCenter ||| TextFormatFlags.EndEllipsis ||| TextFormatFlags.NoPrefix
    let drawText (text: string) font (color: Color) x y w =
        TextRenderer.DrawText(g, text, font, Rectangle(x, y, w, rowH), color, flags)

    match words with
    | [] ->
        TextRenderer.DrawText(g, "Analyze some text to see the most frequent words here.",
                              uiFont, panel.ClientRectangle, infoColor,
                              TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
                              ||| TextFormatFlags.WordBreak)
    | _ ->
        g.SmoothingMode <- SmoothingMode.AntiAlias
        let maxCount = words |> List.map (fun wc -> wc.Count) |> List.max
        let top = panel.AutoScrollPosition.Y        // negative when scrolled down

        // header row
        drawText "RANK" smallBoldFont infoColor rankX top rankW
        drawText "WORD" smallBoldFont infoColor wordX top wordW
        drawText "COUNT" smallBoldFont infoColor countX top countW
        use linePen = new Pen(cardBorder)
        g.DrawLine(linePen, 0, top + rowH - 1, width, top + rowH - 1)

        use zebraBrush = new SolidBrush(inputBg)
        use trackBrush = new SolidBrush(accentSoft)
        use barBrush = new SolidBrush(accent)

        words
        |> List.iteri (fun i wc ->
            let y = top + rowH * (i + 1)
            if i % 2 = 1 then g.FillRectangle(zebraBrush, 0, y, width, rowH)
            drawText (string (i + 1)) uiFont infoColor rankX y rankW
            drawText wc.Word boldFont textDark wordX y wordW
            drawText (string wc.Count) uiFont textDark countX y countW
            // bar: light track + accent fill proportional to the biggest count
            let barH = float32 rowH * 0.4f
            let barY = float32 y + (float32 rowH - barH) / 2.0f
            let track = RectangleF(float32 barX, barY, float32 barW, barH)
            let fillW = max barH (float32 barW * float32 wc.Count / float32 maxCount)
            use trackPath = roundedRect track (barH / 2.0f)
            use fillPath = roundedRect (RectangleF(float32 barX, barY, fillW, barH)) (barH / 2.0f)
            g.FillPath(trackBrush, trackPath)
            g.FillPath(barBrush, fillPath))

// =====================================================================
// 4. The main window
// =====================================================================

let createMainForm () : Form =
    let form =
        new Form(Text = "Text Analyzer", Font = uiFont, AutoScaleMode = AutoScaleMode.Font,
                 BackColor = windowBg, StartPosition = FormStartPosition.CenterScreen,
                 KeyPreview = true)   // KeyPreview: the form sees Ctrl+Enter first
    // 1000x700 at 100% screen scaling; on a 125%/150% screen the window grows by the same
    // factor, so the (bigger) text has the same room and nothing is cut off
    let scale (px: int) = px * form.DeviceDpi / 96
    form.Size <- Size(scale 1000, scale 700)
    form.MinimumSize <- Size(scale 960, scale 640)

    let tips = new ToolTip()

    // ---------------- Header bar ----------------
    let title =
        new Label(Text = "Text Analyzer", AutoSize = true, Font = titleFont,
                  ForeColor = Color.White, Margin = Padding(0))
    let subtitle =
        new Label(Text = "Analyze words, sentences, paragraphs and readability",
                  AutoSize = true, ForeColor = subtitleColor, Margin = Padding(2, 0, 0, 0))
    let header =
        new TableLayoutPanel(Dock = DockStyle.Fill, BackColor = headerBg, ColumnCount = 1,
                             RowCount = 2, AutoSize = true, Margin = Padding(0),
                             Padding = Padding(22, 8, 22, 10))
    header.Controls.Add(title, 0, 0)
    header.Controls.Add(subtitle, 0, 1)

    // thin accent line under the header
    let accentLine = new Panel(Dock = DockStyle.Fill, BackColor = accent, Margin = Padding(0))

    // ---------------- Left: "Your text" card ----------------
    let textBox =
        new TextBox(Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true,
                    Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
                    BackColor = inputBg, ForeColor = textDark, AllowDrop = true,
                    PlaceholderText = "Type or paste text here. Leave an empty line between paragraphs.")

    // light box around the text box; the border turns accent while typing
    let textHost =
        new Panel(Dock = DockStyle.Fill, BackColor = inputBg, Padding = Padding(10),
                  Margin = Padding(3, 0, 3, 10))
    textHost.Controls.Add textBox
    textHost.Paint.Add(fun e ->
        use pen = new Pen(if textBox.Focused then accent else cardBorder)
        e.Graphics.DrawRectangle(pen, 0, 0, textHost.Width - 1, textHost.Height - 1))
    textHost.Resize.Add(fun _ -> textHost.Invalidate())
    textBox.Enter.Add(fun _ -> textHost.Invalidate())
    textBox.Leave.Add(fun _ -> textHost.Invalidate())

    let loadBtn    = new Button(Text = "Load .txt file")
    let analyzeBtn = new Button(Text = "Analyze")
    let saveBtn    = new Button(Text = "Save report")
    let clearBtn   = new Button(Text = "Clear")
    styleButton Primary analyzeBtn
    [ loadBtn; saveBtn; clearBtn ] |> List.iter (styleButton Secondary)
    tips.SetToolTip(analyzeBtn, "Analyze the text (Ctrl+Enter)")
    tips.SetToolTip(loadBtn, "Open a .txt file (you can also drag a file onto the text box)")

    // Analyze (primary) gets the whole first row; the 3 secondary buttons share the second row
    let secondaryButtons = [ loadBtn :> Control; saveBtn :> Control; clearBtn :> Control ]
    let buttonsPanel =
        new TableLayoutPanel(AutoSize = true, Dock = DockStyle.Fill, Margin = Padding(0),
                             ColumnCount = List.length secondaryButtons, RowCount = 2)
    buttonsPanel.Controls.Add(analyzeBtn, 0, 0)
    buttonsPanel.SetColumnSpan(analyzeBtn, List.length secondaryButtons)
    secondaryButtons |> List.iteri (fun col b ->
        buttonsPanel.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 33.33f)) |> ignore
        buttonsPanel.Controls.Add(b, col, 1))

    let topNLabel =
        new Label(Text = "Top words:", AutoSize = true, ForeColor = textDark,
                  Margin = Padding(0, 6, 6, 0))
    let topN =
        new NumericUpDown(Minimum = 1M, Maximum = 50M, Value = 10M, Width = 70,
                          Margin = Padding(0, 3, 20, 0))
    let ignoreCommon =
        new CheckBox(Text = "Ignore common words (the, is, and ...)", AutoSize = true,
                     ForeColor = textDark, Margin = Padding(0, 5, 0, 0))

    let optionsPanel =
        new FlowLayoutPanel(AutoSize = true, Dock = DockStyle.Fill, WrapContents = true,
                            Margin = Padding(0))
    optionsPanel.Controls.AddRange
        [| topNLabel :> Control; topN :> Control; ignoreCommon :> Control |]

    let leftContent = new TableLayoutPanel(ColumnCount = 1, RowCount = 3, Margin = Padding(0))
    // Percent column = never wider than the card (an AutoSize column would grow and get cut off)
    leftContent.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    leftContent.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    leftContent.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    leftContent.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    leftContent.Controls.Add(textHost, 0, 0)
    leftContent.Controls.Add(buttonsPanel, 0, 1)
    leftContent.Controls.Add(optionsPanel, 0, 2)

    let leftCard = makeCard "Your text" leftContent

    // ---------------- Right, top: big number cards ----------------
    // (caption, strip color) for each card; "Level" gets its color later
    let statSpecs =
        [ "Words",        hex "#4F46E5"
          "Sentences",    hex "#0EA5E9"
          "Paragraphs",   hex "#8B5CF6"
          "Characters",   hex "#EC4899"
          "Unique words", hex "#14B8A6"
          "Level",        infoColor ]

    let statCards =
        statSpecs |> List.map (fun (name, color) -> name, makeStatCard name color)

    let statsGrid =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2,
                             AutoSize = true, Margin = Padding(0))
    [ 1 .. 3 ] |> List.iter (fun _ ->
        statsGrid.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 33.33f)) |> ignore)
    [ 1 .. 2 ] |> List.iter (fun _ ->
        statsGrid.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore)
    // card number i goes to column i % 3, row i / 3
    statCards |> List.iteri (fun i (_, (card, _, _)) -> statsGrid.Controls.Add(card, i % 3, i / 3))

    // the Level card: smaller font so "Very difficult" fits; color depends on the level
    let _, levelStrip, levelValue =
        statCards |> List.find (fun (name, _) -> name = "Level") |> snd
    levelValue.Font <- levelFont

    // ---------------- Right, middle: small details card ----------------
    // one row, three columns: small gray caption on top, bold value below
    let detailNames = [ "Average sentence length"; "Average word length"; "Flesch score" ]
    let detailsCard =
        new TableLayoutPanel(Dock = DockStyle.Fill, BackColor = Color.White,
                             ColumnCount = List.length detailNames, RowCount = 2,
                             AutoSize = true, Padding = Padding(14, 8, 14, 8), Margin = Padding(6))
    detailsCard.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    detailsCard.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    addBorder detailsCard
    let detailRows =
        detailNames
        |> List.mapi (fun col name ->
            let nameLabel =
                new Label(Text = name, AutoSize = true, Font = captionFont, ForeColor = infoColor,
                          Margin = Padding(0, 0, 6, 2))
            let valueLabel =
                new Label(Text = "-", AutoSize = true, Font = boldFont, ForeColor = textDark,
                          Margin = Padding(0, 0, 6, 0))
            detailsCard.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 33.33f)) |> ignore
            detailsCard.Controls.Add(nameLabel, col, 0)
            detailsCard.Controls.Add(valueLabel, col, 1)
            name, valueLabel)

    // ---------------- Right, bottom: top words card ----------------
    let topWordsPanel = new BarPanel(BackColor = Color.White, AutoScroll = true, Margin = Padding(0))
    let topWordsCard = makeCard "Top words" topWordsPanel
    let topWords : WordCount list ref = ref []      // what the panel is drawing now
    topWordsPanel.Paint.Add(fun e -> drawTopWords topWordsPanel topWords.Value e.Graphics)

    let right = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                                     Margin = Padding(0))
    right.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    right.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    right.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    right.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    right.Controls.Add(statsGrid, 0, 0)
    right.Controls.Add(detailsCard, 0, 1)
    right.Controls.Add(topWordsCard, 0, 2)

    // ---------------- Body: left 45% / right 55% ----------------
    let body = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                                    Padding = Padding(10), Margin = Padding(0))
    body.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 45.0f)) |> ignore
    body.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 55.0f)) |> ignore
    body.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    body.Controls.Add(leftCard, 0, 0)
    body.Controls.Add(right, 1, 0)

    // ---------------- Status bar ----------------
    let status =
        new Label(Text = "Ready.", AutoSize = true, Dock = DockStyle.Fill,
                  ForeColor = Color.White, BackColor = infoColor,
                  Padding = Padding(16, 6, 16, 6), Margin = Padding(0))

    // ---------------- Root layout: header / line / body / status ----------------
    let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4)
    root.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.Absolute, 4.0f)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.AutoSize)) |> ignore
    root.Controls.AddRange [| header :> Control; accentLine :> Control; body :> Control; status :> Control |]
    form.Controls.Add root

    // ---------------- State ----------------
    // `let mutable` can't be captured by event handlers, so we use ref cells.
    let lastResult : AnalysisResult option ref = ref None

    // result name -> the label that shows its value (6 big cards + 3 detail rows = 9)
    let valueLabels : Map<string, Label> =
        (statCards |> List.map (fun (name, (_, _, value)) -> name, value)) @ detailRows
        |> Map.ofList

    // ---------------- Helpers ----------------
    let setStatus (kind: StatusKind) (text: string) =
        status.Text <- text
        status.BackColor <- statusColor kind

    let paintLevel (level: string) =
        let color = levelColor level
        levelStrip.BackColor <- color
        levelValue.ForeColor <- color

    let showTopWords (words: WordCount list) =
        topWords.Value <- words
        // tell the panel how tall the table is, so a scroll bar appears if needed
        let rowH = topRowHeight
        topWordsPanel.AutoScrollMinSize <-
            (match words with
             | [] -> Size.Empty
             | _ -> Size(0, rowH * (List.length words + 1) + 4))
        topWordsPanel.AutoScrollPosition <- Point(0, 0)
        topWordsPanel.Invalidate()

    let showResult (r: AnalysisResult) =
        List.zip resultNames (resultToStrings r)
        |> List.iter (fun (name, text) -> valueLabels.[name].Text <- text)
        paintLevel r.Readability.Level
        showTopWords r.TopWords

    let resetResults () =
        valueLabels |> Map.iter (fun _ lbl -> lbl.Text <- "-")
        paintLevel "N/A"
        showTopWords []
        lastResult.Value <- None
        saveBtn.Enabled <- false        // nothing to save any more

    /// Load a file (used by the Load button AND by drag and drop).
    let loadFromPath (path: string) =
        match TextInput.loadTextFile path with
        | Ok text ->
            // TextBox needs \r\n for line breaks
            textBox.Text <- text.Replace("\r\n", "\n").Replace("\n", "\r\n")
            resetResults ()
            setStatus SuccessMsg (sprintf "Loaded: %s" (IO.Path.GetFileName path))
        | Error msg ->
            setStatus ErrorMsg msg      // the message from TextInput, shown as is

    let runAnalyze () =
        if String.IsNullOrWhiteSpace textBox.Text then
            setStatus ErrorMsg "Please type or load some text first."
            MessageBox.Show "Please type or load some text first." |> ignore
        else
            let result = Analyzer.analyze (int topN.Value) ignoreCommon.Checked textBox.Text
            lastResult.Value <- Some result
            showResult result
            saveBtn.Enabled <- true
            setStatus SuccessMsg "Analysis complete."

    // ---------------- Event handlers ----------------
    analyzeBtn.Click.Add(fun _ -> runAnalyze ())

    // Ctrl+Enter = Analyze (SuppressKeyPress: don't add a new line to the text)
    form.KeyDown.Add(fun e ->
        match e.Control, e.KeyCode with
        | true, Keys.Enter ->
            e.SuppressKeyPress <- true
            runAnalyze ()
        | _ -> ())

    loadBtn.Click.Add(fun _ ->
        use dialog = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt")
        if dialog.ShowDialog() = DialogResult.OK then
            loadFromPath dialog.FileName)

    // Drag and drop a file onto the text box
    textBox.DragEnter.Add(fun e ->
        e.Effect <-
            if e.Data.GetDataPresent DataFormats.FileDrop then DragDropEffects.Copy
            else DragDropEffects.None)
    textBox.DragDrop.Add(fun e ->
        match e.Data.GetData DataFormats.FileDrop with
        | :? (string[]) as files when files.Length > 0 -> loadFromPath files.[0]
        | _ -> ())

    saveBtn.Click.Add(fun _ ->
        match lastResult.Value with
        | None ->
            setStatus ErrorMsg "Analyze first."
            MessageBox.Show "Analyze first." |> ignore
        | Some result ->
            use dialog = new SaveFileDialog(Filter = "Text files (*.txt)|*.txt", DefaultExt = "txt")
            if dialog.ShowDialog() = DialogResult.OK then
                match TextInput.saveTextFile dialog.FileName (Report.formatReport result) with
                | Ok () -> setStatus SuccessMsg (sprintf "Report saved: %s" (IO.Path.GetFileName dialog.FileName))
                | Error msg -> setStatus ErrorMsg msg)

    clearBtn.Click.Add(fun _ ->
        textBox.Clear()
        resetResults ()
        setStatus InfoMsg "Cleared.")

    // start in the "no result yet" state
    resetResults ()
    setStatus InfoMsg "Ready. Type or load a text, then press Analyze (Ctrl+Enter)."
    form.ActiveControl <- analyzeBtn    // so the text box shows its placeholder at start
    form
