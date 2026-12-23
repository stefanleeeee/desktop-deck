namespace DesktopDeck;

public sealed partial class Configurator {
    void EditActions() {
        using var dialog = new Form { Text = "Команды кнопок — запуск приложений и другие действия", Width = 850, Height = 600, StartPosition = FormStartPosition.CenterParent };
        var list = new ListBox { Dock = DockStyle.Left, Width = 280 };
        var grid = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false };
        void Reload() {
            list.Items.Clear();
            list.Items.AddRange(draft.Actions.Cast<object>().ToArray());
        }
        var controls = Buttons(("Добавить команду", () => { var a = new DeckAction(); draft.Actions.Add(a); Reload(); list.SelectedItem = a; Changed(); }
        ), ("Удалить", () => { if (list.SelectedItem is DeckAction a) { draft.Actions.Remove(a); Reload(); Changed(); } }
        ), ("Выбрать файл…", () => { if (list.SelectedItem is DeckAction a) { using var file = new OpenFileDialog(); if (file.ShowDialog(dialog) == DialogResult.OK) { a.Target = file.FileName; grid.Refresh(); Changed(); } } }
        ));
        controls.Dock = DockStyle.Bottom;
        controls.Height = 60;
        dialog.Controls.Add(grid);
        dialog.Controls.Add(list);
        dialog.Controls.Add(controls);
        dialog.Controls.Add(new Label { Dock = DockStyle.Top, Height = 54, Padding = new Padding(12), Text = "Команда задаёт, что запускает кнопка. Выбери её справа в свойствах виджета через «Выбрать команду»." });
        list.SelectedIndexChanged += (_, _) => grid.SelectedObject = list.SelectedItem;
        grid.PropertyValueChanged += (_, _) => { Changed(); list.Refresh(); };
        Reload();
        ApplyTheme(dialog);
        dialog.ShowDialog(this);
    }
}
