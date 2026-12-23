namespace DesktopDeck;

public sealed partial class Configurator {
    public event Action<Color>? EditorAccentChanged;
    public Color CurrentEditorAccent => palette.Accent;
    readonly EditorPalette palette = new();
    readonly FlowLayoutPanel screenTabs = new() { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
    readonly EditorInspectorHeading inspectorTitle = new() { Dock = DockStyle.Fill };
    readonly ToolTip editorTips = new();
    PreviewViewport? viewport;
    ContextMenuStrip? settingsMenu;
    EditorButton? applyEditorButton;
    string tabsFingerprint = "";
    string appliedEditorAccent = "";

    void BuildCreatorShell() {
        Text = "Desktop Deck Creator";
        Size = new Size(1580, 960);
        MinimumSize = new Size(1200, 680);
        var workArea = System.Windows.Forms.Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 1000);
        Size = new Size(Math.Min(1580, workArea.Width), Math.Min(960, workArea.Height));
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = EditorPalette.Background;
        ForeColor = EditorPalette.Text;
        Font = new Font("Segoe UI", 10.5f);
        AutoScaleMode = AutoScaleMode.Dpi;
        palette.SetAccent(draft.Settings.EditorAccent);
        var root = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty
        };
        root.RowStyles.Add(new(SizeType.Absolute, 64));
        root.RowStyles.Add(new(SizeType.Percent, 100));
        root.RowStyles.Add(new(SizeType.Absolute, 32));
        root.Controls.Add(BuildCreatorHeader(), 0, 0);
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
        body.RowStyles.Add(new(SizeType.Percent, 100));
        body.ColumnStyles.Add(new(SizeType.Absolute, 256));
        body.ColumnStyles.Add(new(SizeType.Percent, 100));
        body.ColumnStyles.Add(new(SizeType.Absolute, 328));
        body.Controls.Add(BuildCreatorSidebar(), 0, 0);
        body.Controls.Add(BuildCreatorCanvas(), 1, 0);
        body.Controls.Add(BuildCreatorInspector(), 2, 0);
        root.Controls.Add(body, 0, 1);
        result.AutoSize = false;
        result.Dock = DockStyle.Fill;
        result.ForeColor = EditorPalette.Muted;
        result.Padding = new Padding(20, 0, 20, 0);
        result.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(result, 0, 2);
        Controls.Add(root);
        KeyPreview = true;
        InitializeFeatures();
        HandleCreated += (_, _) => EditorStyle.DarkCaption(this);
        SyncCreatorShell();
    }
    Control BuildCreatorHeader() {
        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Padding = new(20, 8, 14, 8), Margin = Padding.Empty };
        header.RowStyles.Add(new(SizeType.Percent, 100));
        header.ColumnStyles.Add(new(SizeType.Absolute, 340));
        header.ColumnStyles.Add(new(SizeType.Absolute, 96));
        header.ColumnStyles.Add(new(SizeType.Percent, 100));
        header.ColumnStyles.Add(new(SizeType.Absolute, 48));
        var brand = new EditorBrand(palette) { Dock = DockStyle.Fill };
        header.Controls.Add(brand, 0, 0);
        var historyTools = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
        undoFeature = IconButton(EditorSymbol.Undo, "Отменить изменение", () => MoveHistory(-1));
        redoFeature = IconButton(EditorSymbol.Redo, "Повторить изменение", () => MoveHistory(1));
        historyTools.Controls.Add(undoFeature);
        historyTools.Controls.Add(redoFeature);
        header.Controls.Add(historyTools, 1, 0);
        status.Dock = DockStyle.Fill;
        status.TextAlign = ContentAlignment.MiddleRight;
        status.Padding = new Padding(8, 0, 20, 0);
        status.ForeColor = EditorPalette.Muted;
        header.Controls.Add(status, 2, 0);
        var settings = IconButton(EditorSymbol.Settings, "Настройки и оформление", () => settingsMenu!.Show(Cursor.Position));
        header.Controls.Add(settings, 3, 0);
        BuildCreatorSettingsMenu();
        return Bordered(header, bottom: true);
    }
    Control BuildCreatorCanvas() {
        var center = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        center.RowStyles.Add(new(SizeType.Absolute, 56));
        center.RowStyles.Add(new(SizeType.Percent, 100));
        screenTabs.Padding = new Padding(16, 2, 8, 0);
        var navigation = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        var grid = IconButton(EditorSymbol.Grid, "Показать / скрыть сетку", () => {
            preview.ShowGrid = !preview.ShowGrid;
            preview.Invalidate();
        });
        grid.Dock = DockStyle.Right;
        grid.Width = 44;
        navigation.Controls.Add(screenTabs);
        navigation.Controls.Add(grid);
        center.Controls.Add(Bordered(navigation, bottom: true), 0, 0);
        viewport = new PreviewViewport(preview);
        center.Controls.Add(viewport, 0, 1);
        return center;
    }
    Control BuildCreatorInspector() {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, BackColor = EditorPalette.Sidebar };
        panel.RowStyles.Add(new(SizeType.Absolute, 66));
        panel.RowStyles.Add(new(SizeType.Percent, 100));
        panel.RowStyles.Add(new(SizeType.Absolute, 66));
        inspectorTitle.Font = new Font(Font.FontFamily, 16, FontStyle.Bold);
        inspectorTitle.Palette = palette;
        panel.Controls.Add(inspectorTitle, 0, 0);
        editor.Dock = DockStyle.Fill;
        editor.AutoScroll = true;
        editor.FlowDirection = FlowDirection.TopDown;
        editor.WrapContents = false;
        editor.Padding = new Padding(22, 0, 14, 14);
        editor.BackColor = EditorPalette.Sidebar;
        panel.Controls.Add(editor, 0, 1);
        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new(12, 10, 12, 8), Margin = Padding.Empty };
        footer.Controls.Add(IconButton(EditorSymbol.Copy, "Дублировать выбранный виджет", () => {
            if (Selected != null) { clipboard = CloneWidget(Selected); Guard(PasteWidget); }
        }));
        footer.Controls.Add(IconButton(EditorSymbol.Trash, "Удалить выбранный виджет", DeleteWidget));
        applyEditorButton = new EditorButton(palette, "Применить", Apply) { Primary = true, Width = 166, Height = 42 };
        footer.Controls.Add(applyEditorButton);
        panel.Controls.Add(footer, 0, 2);
        return Bordered(panel, left: true);
    }
    EditorButton IconButton(EditorSymbol glyph, string hint, Action action) {
        var button = new EditorButton(palette, "", action) { Symbol = glyph, Width = 38, Height = 40, Quiet = true, BackColor = EditorPalette.Background, Margin = new(2, 0, 2, 0) };
        editorTips.SetToolTip(button, hint);
        button.AccessibleName = hint;
        return button;
    }
    static Control Bordered(Control child, bool left = false, bool bottom = false, bool right = false) {
        var border = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = EditorPalette.Border,
            Padding = new Padding(left ? 1 : 0, 0, right ? 1 : 0, bottom ? 1 : 0) };
        if (child.BackColor == SystemColors.Control) { child.BackColor = EditorPalette.Background; }
        child.Dock = DockStyle.Fill;
        border.Controls.Add(child);
        return border;
    }
    void SyncCreatorShell() {
        if (draft.Settings.EditorAccent != appliedEditorAccent) {
            appliedEditorAccent = draft.Settings.EditorAccent;
            palette.SetAccent(appliedEditorAccent);
            EditorAccentChanged?.Invoke(palette.Accent);
            preview.SelectionAccent = palette.Accent;
            Invalidate(true);
        }
        string fingerprint = string.Join("|", draft.Screens.Select(s => s.Id + ":" + s.Name)) + ":" + Screen?.Id;
        if (fingerprint != tabsFingerprint) {
            tabsFingerprint = fingerprint;
            foreach (Control old in screenTabs.Controls.Cast<Control>().ToArray()) { old.Dispose(); }
            screenTabs.Controls.Clear();
            foreach (var page in draft.Screens) {
                string pageId = page.Id;
                var tab = new EditorButton(palette, page.Name, () => {
                    SelectCreatorScreen(pageId);
                }) {
                    TabStyle = true, Quiet = true, SelectedTab = page == Screen, Height = 46,
                    Width = Math.Clamp(TextRenderer.MeasureText(page.Name, Font).Width + 42, 110, 220),
                    BackColor = EditorPalette.Background, Margin = new(0, 0, 2, 0)
                };
                tab.MouseUp += (_, args) => {
                    if (args.Button == MouseButtons.Right) {
                        SelectCreatorScreen(pageId);
                        widgets.ClearSelected();
                        ShowSelection();
                    }
                };
                screenTabs.Controls.Add(tab);
            }
            screenTabs.Controls.Add(IconButton(EditorSymbol.Plus, "Добавить экран", AddScreen));
        }
        inspectorTitle.Symbol = Selected == null ? EditorSymbol.Grid : EditorGlyph.ForWidget(Selected.Type);
        inspectorTitle.Text = Selected?.Label ?? Screen?.Name ?? "Свойства";
        inspectorTitle.Invalidate();
        if (undoFeature != null) { RefreshHistoryButtons(); }
    }
    void SelectCreatorScreen(string id) {
        var page = draft.Screens.FirstOrDefault(item => item.Id == id);
        if (page == null) {
            return;
        }
        if (Screen?.Id == id) {
            widgets.ClearSelected();
            ShowSelection();
        } else {
            screens.SelectedItem = page;
        }
    }
    void DisposeCreatorShell() {
        listIcons.Dispose();
        listDetailFont.Dispose();
        editorTips.Dispose();
        settingsMenu?.Dispose();
        screens.Dispose();
    }
    sealed class EditorBrand(EditorPalette palette) : Control {
        protected override void OnPaint(PaintEventArgs e) {
            EditorGlyph.Draw(e.Graphics, EditorSymbol.Layers, new(2, 6, 34, 34), palette.Accent);
            using var font = new Font("Segoe UI", 22, FontStyle.Bold, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(EditorPalette.Text);
            e.Graphics.DrawString("Desktop Deck Creator", font, brush, 48, 10);
        }
    }
}
