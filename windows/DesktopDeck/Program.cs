namespace DesktopDeck;

static class Program {
    [STAThread]
    static void Main(string[] args) {
        ApplicationConfiguration.Initialize();
        if (args.Length == 4 && args[0] == "--render-dialog") {
            EditorDialogSnapshot.Render(args[1], args[2], args[3]);
            return;
        }
        if (args.Length == 5 && args[0] == "--render-editor") {
            EditorSnapshot.Render(args[1], args[2], int.Parse(args[3]), int.Parse(args[4]));
            return;
        }
        if (args.Contains("--export-default")) {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "default-config.json"), System.Text.Json.JsonSerializer.Serialize(DeckConfig.Defaults(), DeckConfig.Json));
            return;
        }
        using var single = new Mutex(true, "Local\\DesktopDeck_User_" + Environment.UserName, out bool first);
        if (!first) {
            try {
                using var request = EventWaitHandle.OpenExisting("Local\\DesktopDeck_" + Environment.UserName + (args.Contains("--quit") ? "_quit" : "_configure"));
                request.Set();
            } catch (WaitHandleCannotBeOpenedException) { }
            return;
        }
        if (args.Contains("--quit"))
            return;
        var store = ProfileLocation.Open();
        bool firstRun = !File.Exists(store.PathFor("config.json"));
        using var context = new DeckContext(store, firstRun || args.Contains("--configure"), args.Contains("--game-mode"));
        Application.Run(context);
    }
}

sealed class DeckContext : ApplicationContext {
    readonly DeckRuntime runtime;
    readonly NotifyIcon tray;
    Icon icon;
    Color iconAccent;
    readonly Control dispatcher = new();
    readonly ToolStripMenuItem status = new("Ожидание USB");
    readonly ToolStripMenuItem game = new("Игровой режим") { CheckOnClick = false };
    readonly ToolStripMenuItem monitoring = new("Мониторинг") { CheckOnClick = false };
    Configurator? editor;
    bool exiting;
    readonly EventWaitHandle configureRequest = new(false, EventResetMode.AutoReset, "Local\\DesktopDeck_" + Environment.UserName + "_configure");
    readonly EventWaitHandle quitRequest = new(false, EventResetMode.AutoReset, "Local\\DesktopDeck_" + Environment.UserName + "_quit");
    readonly RegisteredWaitHandle configureWait, quitWait;
    public DeckContext(ConfigStore store, bool configure, bool gameMode = false) {
        _ = dispatcher.Handle;
        configureWait = ThreadPool.RegisterWaitForSingleObject(configureRequest, (_, _) => { if (!exiting) dispatcher.BeginInvoke(OpenEditor); }, null, -1, false);
        quitWait = ThreadPool.RegisterWaitForSingleObject(quitRequest, (_, _) => { if (!exiting) dispatcher.BeginInvoke(ExitThread); }, null, -1, false);
        runtime = new DeckRuntime(store) { GameMode = gameMode };
        var menu = new ContextMenuStrip();
        status.Enabled = false;
        menu.Items.Add(status);
        menu.Items.Add("Configure / Settings", null, (_, _) => OpenEditor());
        menu.Items.Add("Переподключить планшет", null, (_, _) => runtime.Reconnect());
        menu.Items.Add(game);
        menu.Items.Add(monitoring);
        game.Click += (_, _) => { runtime.GameMode = !runtime.GameMode; RefreshStatus(); };
        monitoring.Click += (_, _) => { runtime.Monitoring = !runtime.Monitoring; RefreshStatus(); };
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Выход", null, (_, _) => ExitThread());
        iconAccent = ColorTranslator.FromHtml(runtime.Config.Settings.EditorAccent);
        icon = EditorAppIcon.Create(iconAccent);
        tray = new NotifyIcon { Icon = icon, Text = "Desktop Deck", ContextMenuStrip = menu, Visible = true };
        tray.DoubleClick += (_, _) => OpenEditor();
        runtime.Changed += OnChanged;
        RefreshStatus();
        if (configure)
            OpenEditor();
    }
    void OnChanged() {
        if (!exiting && dispatcher.IsHandleCreated)
            try {
                dispatcher.BeginInvoke(RefreshStatus);
            } catch (InvalidOperationException) { }
    }
    void RefreshStatus() {
        UpdateIcon(editor?.CurrentEditorAccent ?? ColorTranslator.FromHtml(runtime.Config.Settings.EditorAccent));
        status.Text = runtime.Status;
        game.Checked = runtime.GameMode;
        monitoring.Checked = runtime.Monitoring;
        editor?.RefreshConnection();
    }
    void OpenEditor() {
        if (editor == null || editor.IsDisposed) {
            editor = new Configurator(runtime) { Icon = icon };
            editor.EditorAccentChanged += UpdateIcon;
            editor.FormClosed += (_, _) => { editor.Dispose(); editor = null; RefreshStatus(); };
            UpdateIcon(editor.CurrentEditorAccent);
        }
        editor.Show();
        editor.WindowState = FormWindowState.Normal;
        ShowWindow(editor.Handle, 5);
        editor.Activate();
    }
    void UpdateIcon(Color accent) {
        if (accent.ToArgb() == iconAccent.ToArgb()) {
            return;
        }
        var old = icon;
        iconAccent = accent;
        icon = EditorAppIcon.Create(accent);
        tray.Icon = icon;
        if (editor != null) {
            editor.Icon = icon;
        }
        old.Dispose();
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ShowWindow(IntPtr window, int command);
    protected override void ExitThreadCore() {
        exiting = true;
        configureWait.Unregister(null);
        quitWait.Unregister(null);
        configureRequest.Dispose();
        quitRequest.Dispose();
        runtime.Changed -= OnChanged;
        editor?.Dispose();
        tray.Visible = false;
        tray.Dispose();
        icon.Dispose();
        runtime.Dispose();
        dispatcher.Dispose();
        base.ExitThreadCore();
    }
}
