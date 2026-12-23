namespace DesktopDeck;

public sealed partial class Configurator {
    readonly List<(string Type, EditorButton Button)> catalogRows = [];
    FlowLayoutPanel? extraCatalog;
    EditorButton? extraCatalogHeader;
    bool extraCatalogExpanded;

    Control BuildCreatorSidebar() {
        var sidebar = new FlowLayoutPanel {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoScroll = true, Padding = new(16, 12, 10, 16), Margin = Padding.Empty, BackColor = EditorPalette.Sidebar
        };
        sidebar.Controls.Add(new Label {
            Text = "Добавить", Font = new Font(Font.FontFamily, 17, FontStyle.Bold),
            AutoSize = false, Width = 206, Height = 44, ForeColor = EditorPalette.Text, Margin = Padding.Empty
        });
        var search = new TextBox { PlaceholderText = "Поиск", Font = Font };
        sidebar.Controls.Add(new EditorInputFrame(palette, search, 206, 42) { LeadingIcon = EditorSymbol.Search, Padding = new(40, 10, 10, 8) });
        var common = SidebarGroup(sidebar, "Виджеты", true);
        string[] types = ["system_monitor", "disk_usage", FeatureContract.Checklist, NotesContract.Type, "audio_mixer", "media_controls"];
        foreach (string type in types) { AddCatalogRow(common, type); }
        var apps = SidebarGroup(sidebar, "Приложения", false);
        var addApp = new EditorButton(palette, "Добавить приложение", AddApplication) {
            Width = 206, Symbol = EditorSymbol.Apps, TrailingPlus = true, Quiet = true, Height = 42, Margin = Padding.Empty
        };
        apps.Controls.Add(addApp);
        apps.Controls.Add(new Label {
            Text = "Выбери .exe или ярлык — значок появится автоматически.",
            Width = 206, Height = 62, ForeColor = EditorPalette.Muted
        });
        var elements = SidebarGroup(sidebar, "Элементы экрана", false);
        widgets.Dock = DockStyle.None;
        widgets.Size = new Size(206, 224);
        widgets.Font = Font;
        widgets.BackColor = EditorPalette.Sidebar;
        widgets.ForeColor = EditorPalette.Text;
        widgets.BorderStyle = BorderStyle.None;
        elements.Controls.Add(widgets);
        var actions = SidebarGroup(sidebar, "Действия", false);
        extraCatalog = actions;
        foreach (string type in Widget.Types.Where(type => !types.Contains(type))) { AddCatalogRow(actions, type); }
        var allActions = new EditorButton(palette, "Команды кнопок…", EditActions) { Width = 206, Height = 38, Symbol = EditorSymbol.Settings };
        actions.Controls.Add(allActions);
        var catalog = new EditorButton(palette, "Каталог с примерами…", AddWidget) { Width = 206, Height = 38, Margin = new(0, 12, 0, 8) };
        sidebar.Controls.Add(catalog);
        undoDelete = new EditorButton(palette, "Вернуть удалённый", UndoDelete) {
            Width = 206, Height = 38, Symbol = EditorSymbol.Undo, Enabled = false, Margin = Padding.Empty
        };
        sidebar.Controls.Add(undoDelete);
        search.TextChanged += (_, _) => FilterCreatorCatalog(search.Text);
        return Bordered(sidebar, right: true);
    }
    FlowLayoutPanel SidebarGroup(FlowLayoutPanel parent, string title, bool expanded) {
        var group = new FlowLayoutPanel {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Width = 206,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new(0, 6, 0, 4), Padding = Padding.Empty
        };
        var content = new FlowLayoutPanel {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Width = 206,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty, Visible = expanded
        };
        var header = new EditorButton(palette, (expanded ? "▾  " : "▸  ") + title, () => { }) {
            Width = 206, Height = 42, Quiet = true, AlignLeft = true,
            Font = new Font(Font, FontStyle.Bold), BackColor = EditorPalette.Sidebar, Margin = Padding.Empty
        };
        header.Click += (_, _) => {
            content.Visible = !content.Visible;
            header.Text = (content.Visible ? "▾  " : "▸  ") + title;
            if (content == extraCatalog) { extraCatalogExpanded = content.Visible; }
        };
        if (title == "Действия") { extraCatalogHeader = header; }
        group.Controls.Add(header);
        group.Controls.Add(content);
        parent.Controls.Add(group);
        return content;
    }
    void AddCatalogRow(FlowLayoutPanel parent, string type) {
        string name = type switch {
            "system_monitor" => "Система", "disk_usage" => "Диски", "audio_mixer" => "Микшер",
            "media_controls" => "Музыка", "action_button" => "Кнопка действия", _ => WidgetNames.Display(type)
        };
        var row = new EditorButton(palette, name, () => Guard(() => AddCreatorWidget(type))) {
            Width = 206, Height = 42, Symbol = EditorGlyph.ForWidget(type), Quiet = true,
            TrailingPlus = true, BackColor = EditorPalette.Sidebar, Margin = new(0, 0, 0, 3)
        };
        catalogRows.Add((type, row));
        parent.Controls.Add(row);
    }
    void AddCreatorWidget(string type) {
        if (Screen == null) { return; }
        var widget = WidgetRules.Create(type, Screen);
        if (type == FeatureContract.Checklist) { widget.Text = "Первое дело\nВторое дело"; }
        Place(widget);
    }
    void FilterCreatorCatalog(string text) {
        string query = text.Trim();
        foreach (var row in catalogRows) {
            row.Button.Visible = query.Length == 0 || row.Button.Text.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || WidgetNames.Display(row.Type).Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || row.Type.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
        if (extraCatalog != null) {
            extraCatalog.Visible = query.Length > 0 || extraCatalogExpanded;
            if (extraCatalogHeader != null) {
                extraCatalogHeader.Text = (extraCatalog.Visible ? "▾  " : "▸  ") + "Действия";
            }
        }
    }
}
