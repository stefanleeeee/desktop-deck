namespace DesktopDeck;

public sealed partial class Configurator {
    string lastInspectorId = "";
    bool geometryExpanded;
    void ShowSelection() {
        string id = Selected?.Id ?? Screen?.Id ?? "";
        Point scroll = lastInspectorId == id ? editor.AutoScrollPosition : Point.Empty;
        lastInspectorId = id;
        editor.SuspendLayout();
        foreach (Control old in editor.Controls.Cast<Control>().ToArray()) { old.Dispose(); }
        editor.Controls.Clear();
        if (Selected is Widget widget && Screen is DeckScreen page) { BuildWidgetInspector(widget, page); }
        else if (Screen is DeckScreen screen) { BuildScreenInspector(screen); }
        editor.ResumeLayout(true);
        editor.AutoScrollPosition = new Point(-scroll.X, -scroll.Y);
        SyncCreatorShell();
    }
    void BuildWidgetInspector(Widget widget, DeckScreen screen) {
        InspectorHint(WidgetNames.Display(widget.Type));
        InspectorText("Название", widget.Label, text => widget.Label = text);
        NotesEditor.Add(editor, widget, () => { Changed(); preview.Invalidate(); }, palette);
        if (widget.Type == "action_button") { BuildApplicationInspector(widget, screen); }
        if (widget.Type is "cpu_monitor" or "gpu_monitor" or "ram_monitor" or "system_monitor") {
            InspectorSection("Показатели");
            InspectorCheck(widget.Type == "system_monitor" ? "Показывать загрузку CPU" : "Показывать загрузку", widget.ShowUsage, value => widget.ShowUsage = value);
            if (widget.Type is "cpu_monitor" or "gpu_monitor") {
                InspectorCheck("Показывать температуру", widget.ShowTemperature, value => widget.ShowTemperature = value);
            }
            if (widget.Type == "cpu_monitor") {
                InspectorCheck("Показывать частоту", widget.ShowFrequency, value => widget.ShowFrequency = value);
            }
        }
        if (widget.Type == "application_volume") {
            InspectorHint("Источник: " + (widget.Application.Length == 0 ? "ещё не выбран" : widget.Application));
            InspectorAction("Выбрать приложение со звуком…", ChooseAudioApplication, EditorSymbol.Mixer);
        }
        if (widget.Type == "audio_mixer") { InspectorHint("Тяни ползунок для громкости, нажми значок для отключения звука. Свайп по процентам прокручивает список. Заголовок выбирает аудиовыход."); }
        if (widget.Type == "disk_usage") { InspectorHint("Свободное место на локальных дисках. Данные обновляются раз в 30 секунд."); }
        if (widget.Type == "media_controls") { InspectorHint("Текущий плеер Windows: название трека, назад, пауза и вперёд."); }
        if (widget.Type == "tablet_brightness") { InspectorHint("Яркость только планшета. Работает и без подключения к ПК."); }
        if (widget.Type == PowerContract.Shutdown) { InspectorHint("Перед завершением работы планшет попросит подтверждение."); }
        InspectorGeometry(widget, screen);
        InspectorSection("Оформление виджета");
        if (widget.Type == "audio_mixer") {
            InspectorCheck("Использовать цвета приложений", widget.UseIndividualColors, value => { widget.UseIndividualColors = value; ShowSelection(); });
        }
        if (widget.Type == "system_monitor") {
            InspectorCheck("Стандартные цвета CPU / GPU / RAM", widget.UseIndividualColors, value => widget.UseIndividualColors = value);
        }
        if (widget.Type is "cpu_monitor" or "gpu_monitor" or "ram_monitor") {
            InspectorCheck("Стандартные цвета CPU / GPU / RAM", widget.UseMonitorPalette, value => widget.UseMonitorPalette = value);
        }
        if (widget.Type != "audio_mixer" || !widget.UseIndividualColors) {
            InspectorAction("Цвет виджета…", ChooseColor, EditorSymbol.Palette);
        }
        InspectorAction("Все свойства…", () => ShowAdvanced(new WidgetProperties(widget)), EditorSymbol.Settings);
    }
    void BuildApplicationInspector(Widget widget, DeckScreen screen) {
        var action = draft.Actions.FirstOrDefault(item => item.Id == widget.ActionId);
        InspectorHint("Запускает: " + (action?.Name ?? "ещё не выбрано"));
        InspectorAction("Приложение или ярлык…", () => ChooseApplicationFor(widget), EditorSymbol.Apps);
        InspectorAction("Выбрать команду…", ChooseAction, EditorSymbol.Settings);
        InspectorAction("Изменить иконку…", ChooseIcon, EditorSymbol.Apps);
        var show = new EditorCheckBox(palette, ActionButtonLayout.LabelOption(widget), widget.ShowLabel) { Font = Font };
        show.CheckedChanged += (_, _) => {
            bool previous = widget.ShowLabel;
            widget.ShowLabel = show.Checked;
            try { WidgetRules.ValidateMinimum(screen, widget); Changed(); preview.Invalidate(); }
            catch (InvalidDataException) { widget.ShowLabel = previous; show.Checked = previous; result.Text = "Сначала увеличь размер кнопки"; }
        };
        editorTips.SetToolTip(show, ActionButtonLayout.LabelOption(widget));
        editor.Controls.Add(show);
    }
    void BuildScreenInspector(DeckScreen screen) {
        InspectorHint("Настройки экрана");
        InspectorText("Название", screen.Name, text => screen.Name = text);
        InspectorHint("Выбери виджет или добавь его слева. Тяни середину для перемещения, любой угол — для размера. Delete удаляет выбранный виджет.");
        InspectorSection("Сетка и порядок");
        InspectorAction("Плотность сетки…", () => ShowAdvanced(screen), EditorSymbol.Grid);
        InspectorAction("Цвет вкладки на планшете…", () => ColorScreenTab(screen), EditorSymbol.Palette);
        InspectorAction(draft.DefaultScreenId == screen.Id ? "Открывается первым" : "Открывать первым", () => { draft.DefaultScreenId = screen.Id; Changed(); }, EditorSymbol.Home);
        InspectorAction("Создать копию экрана", DuplicateScreen, EditorSymbol.Copy);
        InspectorAction("Передвинуть раньше", () => MoveScreen(-1), EditorSymbol.ArrowLeft);
        InspectorAction("Передвинуть позже", () => MoveScreen(1), EditorSymbol.ArrowRight);
        if (draft.Screens.Count > 1) {
            InspectorAction("Удалить экран…", () => {
                if (MessageBox.Show(this, "Удалить экран со всеми его виджетами?", "Desktop Deck", MessageBoxButtons.YesNo) == DialogResult.Yes) { DeleteScreen(); }
            }, EditorSymbol.Trash);
        }
        InspectorSection("Раскладка");
        InspectorHint("Профиль — отдельная раскладка со своими экранами и кнопками.");
        InspectorAction("Управлять профилями…", ManageProfiles, EditorSymbol.Layers);
        InspectorAction("Сохранить без применения", SaveDraft, EditorSymbol.Save);
        InspectorHint("Черновик сохраняется на компьютере. «Применить» отправляет изменения на планшет.");
    }
    void InspectorGeometry(Widget widget, DeckScreen screen) {
        var title = new EditorButton(palette, (geometryExpanded ? "▾  " : "▸  ") + "Размер и положение", () => { geometryExpanded = !geometryExpanded; ShowSelection(); }) {
            Width = 260, Quiet = true, AlignLeft = true, Height = 42, BackColor = EditorPalette.Sidebar, Margin = new(0, 12, 0, 6)
        };
        editor.Controls.Add(title);
        if (!geometryExpanded) { return; }
        InspectorNumber("Ширина, клеток", widget.ColumnSpan, screen.Columns, width => ResizeTo(width, widget.RowSpan));
        InspectorNumber("Высота, клеток", widget.RowSpan, screen.Rows, height => ResizeTo(widget.ColumnSpan, height));
        InspectorNumber("Столбец", widget.Column + 1, screen.Columns, col => MoveTo(col - 1, widget.Row));
        InspectorNumber("Строка", widget.Row + 1, screen.Rows, row => MoveTo(widget.Column, row - 1));
    }
    void InspectorText(string caption, string value, Action<string> save) {
        editor.Controls.Add(Caption(caption));
        var input = new TextBox { Text = value, MaxLength = 80, Font = Font };
        input.TextChanged += (_, _) => { save(input.Text); Changed(); widgets.Refresh(); preview.Invalidate(); };
        editor.Controls.Add(new EditorInputFrame(palette, input));
    }
    void InspectorNumber(string caption, int value, int maximum, Func<int, bool> save) {
        var row = new FlowLayoutPanel { Width = 260, Height = 44, WrapContents = false, Margin = Padding.Empty };
        row.Controls.Add(new Label { Text = caption, Width = 156, Height = 36, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty });
        var input = new NumericUpDown { Minimum = 1, Maximum = Math.Max(maximum, value), Value = value, Font = Font };
        int accepted = value;
        bool restoring = false;
        input.ValueChanged += (_, _) => {
            if (restoring) { return; }
            if (save((int)input.Value)) { accepted = (int)input.Value; }
            else { restoring = true; input.Value = accepted; restoring = false; }
        };
        row.Controls.Add(new EditorInputFrame(palette, input, 100, 36) { Padding = new(8, 6, 6, 4) });
        editor.Controls.Add(row);
    }
    void InspectorCheck(string caption, bool value, Action<bool> save) {
        var check = new EditorCheckBox(palette, caption, value) { Font = Font, BackColor = EditorPalette.Sidebar };
        check.CheckedChanged += (_, _) => { save(check.Checked); Changed(); preview.Invalidate(); };
        editor.Controls.Add(check);
    }
    void InspectorAction(string caption, Action action, EditorSymbol symbol = EditorSymbol.None) {
        var button = new EditorButton(palette, caption, () => { action(); ShowSelection(); }) {
            Width = 260, Height = 40, Symbol = symbol, Margin = new(0, 0, 0, 8)
        };
        editor.Controls.Add(button);
    }
    void InspectorHint(string text) {
        editor.Controls.Add(new Label {
            Text = text, AutoSize = true, MaximumSize = new Size(260, 0), ForeColor = EditorPalette.Muted,
            Margin = new Padding(0, 0, 0, 14), Font = new Font(Font.FontFamily, 9.5f)
        });
    }
    void InspectorSection(string text) {
        editor.Controls.Add(new Panel { Height = 1, Width = 260, BackColor = EditorPalette.Border, Margin = new(0, 12, 0, 14) });
        editor.Controls.Add(new Label { Text = text, Width = 260, Height = 28, Font = new Font(Font, FontStyle.Bold), Margin = new(0, 0, 0, 4) });
    }
}
