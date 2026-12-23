namespace DesktopDeck;

internal sealed class ProfilesDialog : EditorDialog {
    readonly DeckRuntime runtime;
    readonly ListBox list = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 62 };
    readonly TextBox name = new() { MaxLength = 80 };
    readonly TextBox newName = new() { MaxLength = 80, PlaceholderText = "Например, Работа или Игры" };
    readonly FlowLayoutPanel controls = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new(20, 0, 0, 0) };
    public ProfilesDialog(DeckRuntime runtime, EditorPalette palette) : base(palette,
        "Профили раскладки", "Профиль хранит свои экраны, кнопки и виджеты. Например: «Работа» и «Игры». Если нужна одна раскладка, оставь «Основной».", new(780, 620)) {
        this.runtime = runtime;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new(SizeType.Percent, 45));
        layout.ColumnStyles.Add(new(SizeType.Percent, 55));
        list.BackColor = EditorPalette.Sidebar;
        list.ForeColor = EditorPalette.Text;
        list.DisplayMember = nameof(ProfileEntry.Name);
        list.DrawItem += DrawProfile;
        layout.Controls.Add(list, 0, 0);
        layout.Controls.Add(controls, 1, 0);
        Body.Controls.Add(layout);
        Heading("Выбранный профиль");
        controls.Controls.Add(new EditorInputFrame(palette, name, 340));
        AddButton("Переименовать", Rename, EditorSymbol.Settings);
        Heading("Создать новый профиль");
        controls.Controls.Add(new EditorInputFrame(palette, newName, 340));
        AddButton("Копия текущей раскладки", () => Add(false), EditorSymbol.Copy);
        AddButton("Пустая раскладка", () => Add(true), EditorSymbol.Plus);
        var activate = AddFooter("Открыть выбранный", () => Run(SwitchProfile), true, EditorSymbol.Layers);
        activate.Width = 220;
        AddFooter("Готово", Close);
        list.SelectedIndexChanged += (_, _) => name.Text = (list.SelectedItem as ProfileEntry)?.Name ?? "";
        list.DoubleClick += (_, _) => activate.PerformClick();
        FormClosing += (_, args) => args.Cancel = !controls.Enabled;
        Reload();
    }
    void Heading(string text) {
        controls.Controls.Add(new Label { Text = text, Width = 340, Height = 36, Font = new Font(Font, FontStyle.Bold), Padding = new(0, 6, 0, 0) });
    }
    void AddButton(string text, Func<Task> action, EditorSymbol symbol) {
        controls.Controls.Add(new EditorButton(Palette, text, () => Run(action)) { Width = 340, Symbol = symbol, Height = 40, Margin = new(0, 0, 0, 10) });
    }
    async void Run(Func<Task> action) {
        controls.Enabled = list.Enabled = Footer.Enabled = false;
        try {
            await action();
            newName.Clear();
            Reload();
        } catch (Exception error) {
            MessageBox.Show(this, error.Message, FeatureText.ProfilesErrorTitle);
        } finally {
            controls.Enabled = list.Enabled = Footer.Enabled = true;
        }
    }
    void DrawProfile(object? sender, DrawItemEventArgs args) {
        if (args.Index < 0) {
            return;
        }
        var entry = (ProfileEntry)list.Items[args.Index];
        bool selected = (args.State & DrawItemState.Selected) != 0;
        using var fill = new SolidBrush(selected ? Palette.AccentSurface : EditorPalette.Sidebar);
        args.Graphics.FillRectangle(fill, args.Bounds);
        EditorGlyph.Draw(args.Graphics, EditorSymbol.Layers, new(args.Bounds.X + 12, args.Bounds.Y + 18, 24, 24), selected ? Palette.Accent : EditorPalette.Muted);
        TextRenderer.DrawText(args.Graphics, entry.Name, Font, new Rectangle(args.Bounds.X + 48, args.Bounds.Y + 7, args.Bounds.Width - 54, 26), EditorPalette.Text, TextFormatFlags.EndEllipsis);
        string hint = entry.Id == runtime.Profiles.Library.ActiveId ? "Сейчас используется" : "Нажми «Открыть выбранный»";
        TextRenderer.DrawText(args.Graphics, hint, Font, new Rectangle(args.Bounds.X + 48, args.Bounds.Y + 33, args.Bounds.Width - 54, 22), EditorPalette.Muted, TextFormatFlags.EndEllipsis);
    }
    void Reload() {
        list.Items.Clear();
        list.Items.AddRange(runtime.Profiles.Library.Entries.Cast<object>().ToArray());
        list.SelectedItem = runtime.Profiles.Library.Entries.First(e => e.Id == runtime.Profiles.Library.ActiveId);
    }
    Task Rename() {
        var entry = list.SelectedItem as ProfileEntry;
        string title = name.Text;
        return Task.Run(() => {
            if (entry != null) {
                runtime.Profiles.Library.Rename(entry.Id, title);
                runtime.Apply(runtime.Config);
            }
        });
    }
    Task Add(bool empty) {
        string title = newName.Text;
        return Task.Run(() => {
            var source = runtime.Config.Clone();
            if (empty) {
                source.Screens = [new DeckScreen { Id = Guid.NewGuid().ToString("N"), Name = FeatureText.MainScreen }];
                source.DefaultScreenId = source.Screens[0].Id;
                source.Actions.Clear();
                source.Icons.Clear();
            }
            string id = runtime.Profiles.Library.Add(title, source);
            runtime.Profiles.Switch(id);
        });
    }
    Task SwitchProfile() {
        var entry = list.SelectedItem as ProfileEntry;
        return Task.Run(() => {
            if (entry != null) {
                runtime.Profiles.Switch(entry.Id);
            }
        });
    }
}
