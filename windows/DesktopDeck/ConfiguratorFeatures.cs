namespace DesktopDeck;

public sealed partial class Configurator {
    readonly EditHistory history = new();
    Button? undoFeature;
    Button? redoFeature;
    ProfileManager? editorProfiles;

    void InitializeFeatures() {
        history.Record(draft);
        KeyDown += HistoryKey;
        MarkEditorOpen();
        RefreshHistoryButtons();
    }

    async void MarkEditorOpen() {
        try {
            var manager = await Task.Run(() => runtime.Profiles);
            if (!IsDisposed) {
                editorProfiles = manager;
                manager.EditorOpen = true;
            }
        } catch (Exception error) {
            result.Text = error.Message;
        }
    }

    void RecordHistory() {
        bool textInput = ContainsFocus && FindFocused(this) is TextBoxBase;
        history.Record(draft, textInput);
        RefreshHistoryButtons();
    }
    static Control? FindFocused(Control root) {
        if (root.Focused) {
            return root;
        }
        foreach (Control child in root.Controls) {
            if (child.ContainsFocus) {
                return FindFocused(child);
            }
        }
        return null;
    }
    void RefreshHistoryButtons() {
        if (undoFeature != null && redoFeature != null) {
            undoFeature.Enabled = history.CanUndo;
            redoFeature.Enabled = history.CanRedo;
        }
    }
    void HistoryKey(object? sender, KeyEventArgs args) {
        var focused = FindFocused(this);
        if (args.KeyCode == Keys.Delete && args.Modifiers == Keys.None && Selected != null
            && focused is not (TextBoxBase or NumericUpDown or ComboBox or PropertyGrid)
            && !properties.ContainsFocus) {
            DeleteWidget();
            args.SuppressKeyPress = true;
            args.Handled = true;
        }
    }
    void MoveHistory(int direction) {
        var restored = history.Move(direction);
        if (restored == null) {
            return;
        }
        string? screenId = Screen?.Id;
        string? widgetId = Selected?.Id;
        draft = restored;
        dirty = true;
        deleted.Clear();
        undoDelete.Enabled = false;
        ReloadLists(screenId);
        widgets.SelectedItem = Screen?.Widgets.FirstOrDefault(w => w.Id == widgetId);
        preview.Invalidate();
        result.Text = direction < 0 ? FeatureText.UndoDone : FeatureText.RedoDone;
        RefreshHistoryButtons();
    }
    async void ManageProfiles() {
        try {
            if (dirty) {
                draft.Validate();
                runtime.Apply(draft);
                draft = runtime.Config.Clone();
                File.Delete(runtime.Store.PathFor("draft.json"));
                dirty = false;
            }
            var manager = await Task.Run(() => runtime.Profiles);
            using var dialog = new ProfilesDialog(runtime, palette);
            ApplyTheme(dialog);
            dialog.ShowDialog(this);
            draft = runtime.Config.Clone();
            history.Reset(draft);
            RefreshHistoryButtons();
            ReloadLists();
        } catch (Exception error) {
            MessageBox.Show(this, error.Message, FeatureText.ProfilesErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    void ShowWidgetCatalog() {
        if (Screen == null) {
            return;
        }
        using var dialog = new WidgetCatalog(type => {
            var widget = WidgetRules.Create(type, Screen);
            if (type == FeatureContract.Checklist) {
                widget.Text = "Первое дело\nВторое дело";
            }
            Place(widget);
        }, palette);
        ApplyTheme(dialog);
        dialog.ShowDialog(this);
    }
    void DisposeFeatures() {
        if (editorProfiles != null) {
            editorProfiles.EditorOpen = false;
        }
    }
}
