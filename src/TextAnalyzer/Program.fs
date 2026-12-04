module TextAnalyzer.Program

open System
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main (_: string[]) =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    Application.Run(MainForm.createMainForm ())
    0
