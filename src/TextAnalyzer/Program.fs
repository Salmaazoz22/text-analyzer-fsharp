module TextAnalyzer.Program

open System
open System.Threading
open System.Windows.Forms

/// Windows Forms (and drag and drop) need a single-threaded apartment (STA) thread.
let private runUi () =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    Application.Run(MainForm.createMainForm ())

[<EntryPoint; STAThread>]
let main (_: string[]) =
    let uiThread = Thread(ThreadStart runUi)
    uiThread.SetApartmentState ApartmentState.STA
    uiThread.Start()
    uiThread.Join()
    0
