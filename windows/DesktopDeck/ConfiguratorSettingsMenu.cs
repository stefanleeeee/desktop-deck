namespace DesktopDeck;

public sealed partial class Configurator {
    void BuildCreatorSettingsMenu() {
        settingsMenu = new ContextMenuStrip { Font = Font, ShowImageMargin = false, Renderer = new ToolStripProfessionalRenderer(new EditorMenuColors(palette)) };
        void Item(string text, Action action) {
            settingsMenu.Items.Add(text, null, (_, _) => Guard(action));
        }
        Item("Оформление и основной цвет…", ChooseEditorAppearance);
        Item("Цвет всех виджетов и вкладок…", ColorAllWidgets);
        settingsMenu.Items.Add(new ToolStripSeparator());
        Item("Подключение и мониторинг…", ConnectionSettings);
        Item("Выбрать видеокарту…", ChooseGpu);
        Item("Профили — отдельные раскладки…", ManageProfiles);
        settingsMenu.Items.Add(new ToolStripSeparator());
        Item("Импортировать раскладку…", Import);
        Item("Экспортировать раскладку…", Export);
        Item("Сохранить черновик без применения", SaveDraft);
        Item("Отменить неприменённые изменения", Revert);
        settingsMenu.Items.Add(new ToolStripSeparator());
        Item("Вставить скопированный виджет", PasteWidget);
        Item("Собрать журналы", () => { runtime.CollectTabletLogs(); result.Text = "Журналы собраны в папке Desktop Deck / logs"; });
        settingsMenu.Items.Add(new ToolStripSeparator());
        var startup = new ToolStripMenuItem("Запускать вместе с Windows") { CheckOnClick = true };
        startup.Click += (_, _) => { draft.Settings.AutoStart = startup.Checked; Changed(); };
        var keepOn = new ToolStripMenuItem("Не гасить экран планшета") { CheckOnClick = true };
        keepOn.Click += (_, _) => { draft.Settings.KeepScreenOn = keepOn.Checked; Changed(); };
        settingsMenu.Items.Add(startup);
        settingsMenu.Items.Add(keepOn);
        settingsMenu.Opening += (_, _) => { startup.Checked = draft.Settings.AutoStart; keepOn.Checked = draft.Settings.KeepScreenOn; };
        settingsMenu.ForeColor = EditorPalette.Text;
        settingsMenu.BackColor = EditorPalette.Surface;
    }
    void ChooseEditorAppearance() {
        using var dialog = new EditorAppearanceDialog(draft.Settings.EditorAccent);
        if (dialog.ShowDialog(this) != DialogResult.OK) { return; }
        draft.Settings.EditorAccent = dialog.Accent;
        Changed();
        SyncCreatorShell();
        EditorStyle.Apply(this, palette);
    }
    sealed class EditorMenuColors(EditorPalette palette) : ProfessionalColorTable {
        public override Color ToolStripDropDownBackground => EditorPalette.Surface;
        public override Color MenuItemSelected => palette.AccentSurface;
        public override Color MenuItemBorder => palette.Accent;
        public override Color MenuBorder => EditorPalette.Border;
        public override Color ImageMarginGradientBegin => EditorPalette.Surface;
        public override Color ImageMarginGradientMiddle => EditorPalette.Surface;
        public override Color ImageMarginGradientEnd => EditorPalette.Surface;
        public override Color SeparatorDark => EditorPalette.Border;
        public override Color SeparatorLight => EditorPalette.Border;
    }
}
