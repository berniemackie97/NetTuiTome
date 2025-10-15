using TuiTome.Application;
using TuiTome.Infrastructure.Loaders;
using Terminal.Gui;
using GuiApp = Terminal.Gui.Application;

namespace TuiTome.Tui;

internal static class Program
{
    private static TextView _docView = null!;
    private static ListView _notesList = null!;
    private static Window _main = null!;
    private static readonly DocumentService _docs = new(new TxtMdLoader());

    private static void Main()
    {
        GuiApp.Init();

        var top = GuiApp.Top;

        var menu = new MenuBar(new[]
        {
            new MenuBarItem("_File", new[]
            {
                new MenuItem("_Open...", "Open a file (Ctrl+O)", OnOpen, null, null, Key.CtrlMask | Key.O),
                new MenuItem("_Quit",   "Exit (Esc/Ctrl+Q)",    () => GuiApp.RequestStop(), null, null, Key.CtrlMask | Key.Q),
            }),
            new MenuBarItem("_Help", new[]
            {
                new MenuItem("_About", "", () => MessageBox.Query("TuiTome",
                    "TUI e-book reader/editor\n.NET 8 + Terminal.Gui", "OK"))
            })
        });

        var status = new StatusBar(new[]
        {
            new StatusItem(Key.CtrlMask | Key.O, "~Ctrl+O~ Open", OnOpen),
            new StatusItem(Key.CtrlMask | Key.Q, "~Ctrl+Q~ Quit", () => GuiApp.RequestStop()),
            new StatusItem(Key.Null, "Press Esc to quit", null)
        });

        _main = new Window("TuiTome")
        {
            X = 0,
            Y = 1,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        var docPane = new FrameView("Document")
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(30),
            Height = Dim.Fill()
        };
        var notesPane = new FrameView("Notes")
        {
            X = Pos.Right(docPane),
            Y = 0,
            Width = 30,
            Height = Dim.Fill()
        };

        _docView = new TextView { ReadOnly = true, WordWrap = true, Width = Dim.Fill(), Height = Dim.Fill() };
        _docView.Text = "Open a file to begin (Ctrl+O)…";
        docPane.Add(_docView);

        _notesList = new ListView(new List<string>()) { Width = Dim.Fill(), Height = Dim.Fill() };
        notesPane.Add(_notesList);

        top.Add(menu, _main, status);
        _main.Add(docPane, notesPane);

        // Terminal.Gui v1: global key handler is a Func<KeyEvent,bool>
        GuiApp.RootKeyEvent = (KeyEvent k) =>
        {
            if (k.Key == Key.Esc)
            {
                GuiApp.RequestStop();
                return true; // handled
            }
            return false; // let others handle
        };

        GuiApp.Run();
        GuiApp.Shutdown();
    }

    private static void OnOpen()
    {
        var d = new OpenDialog("Open Document", "Choose a text or markdown file")
        {
            CanChooseFiles = true,
            CanChooseDirectories = false,
            AllowsMultipleSelection = false
        };
        GuiApp.Run(d);
        if (d.Canceled || d.FilePaths.Count == 0) return;

        try
        {
            var path = d.FilePaths[0].ToString();
            var doc = _docs.LoadAsync(path).GetAwaiter().GetResult();
            _docView.Text = doc.Content;
            _main.Title = $"TuiTome — {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            MessageBox.ErrorQuery("Error", ex.Message, "OK");
        }
    }
}
