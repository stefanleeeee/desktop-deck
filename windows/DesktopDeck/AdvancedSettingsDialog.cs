using System.ComponentModel;

namespace DesktopDeck;

internal sealed class AdvancedSettingsDialog : EditorDialog {
    readonly object value;
    readonly Action validate;
    readonly List<(PropertyDescriptor Property, object Owner, Func<object?> Read)> fields = [];
    readonly FlowLayoutPanel form = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    readonly Label error = new() { Dock = DockStyle.Bottom, Height = 46, ForeColor = Color.Salmon };
    public AdvancedSettingsDialog(object value, EditorPalette palette, Action validate) : base(palette,
        value is DeckScreen ? "Сетка экрана" : "Дополнительные настройки",
        value is DeckScreen ? "Столбцы и строки задают плотность сетки. Уже добавленные виджеты должны помещаться в новую сетку."
            : "Измени нужные параметры и нажми «Готово». Отмена оставит прежние значения.", new(650, value is DeckScreen ? 580 : 720)) {
        this.value = value;
        this.validate = validate;
        Body.Controls.Add(form);
        Body.Controls.Add(error);
        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(value)) {
            if (property.IsBrowsable && !property.IsReadOnly) {
                AddField(property);
            }
        }
        AddFooter("Готово", Save, true, EditorSymbol.Save);
        AddFooter("Отмена", Close);
    }
    void AddField(PropertyDescriptor property) {
        object owner = (value as ICustomTypeDescriptor)?.GetPropertyOwner(property) ?? value;
        if (property.Name == "Accent" && owner is Widget { Type: "audio_mixer", UseIndividualColors: true }) {
            return;
        }
        object? current = property.GetValue(owner);
        string caption = EditorPropertyNames.For(property.Name);
        if (property.PropertyType == typeof(bool)) {
            var check = new EditorCheckBox(Palette, caption, current is true) { Width = 544, Font = Font };
            form.Controls.Add(check);
            fields.Add((property, owner, () => check.Checked));
            return;
        }
        form.Controls.Add(new Label { Text = caption, Width = 544, Height = 30, Padding = new(0, 5, 0, 0) });
        Control input;
        Func<object?> read;
        if (property.Converter.GetStandardValuesSupported()) {
            var combo = new EditorChoice { Font = Font };
            foreach (object item in property.Converter.GetStandardValues()!) {
                var choice = new PropertyChoice(item, property.Converter.ConvertToString(item) ?? item.ToString()!);
                combo.Items.Add(choice);
                if (Equals(item, current)) {
                    combo.SelectedItem = choice;
                }
            }
            input = combo;
            read = () => (combo.SelectedItem as PropertyChoice)?.Value ?? current;
        } else if (property.PropertyType == typeof(int)) {
            var number = new NumericUpDown { Minimum = 0, Maximum = int.MaxValue, Value = Convert.ToDecimal(current), Font = Font };
            input = number;
            read = () => (int)number.Value;
        } else {
            var text = new TextBox { Text = property.Converter.ConvertToString(current), Font = Font };
            input = text;
            read = () => property.Converter.ConvertFromString(text.Text ?? "");
        }
        form.Controls.Add(new EditorInputFrame(Palette, input, 544));
        fields.Add((property, owner, read));
        if (property.Description.Length > 0) {
            form.Controls.Add(new Label { Text = property.Description, AutoSize = true, MaximumSize = new(544, 0), ForeColor = EditorPalette.Muted, Margin = new(0, 0, 0, 12) });
        }
    }
    void Save() {
        var originals = fields.Select(field => field.Property.GetValue(field.Owner)).ToArray();
        try {
            var proposed = fields.Select(field => field.Read()).ToArray();
            for (int i = 0; i < fields.Count; i++) {
                fields[i].Property.SetValue(fields[i].Owner, proposed[i]);
            }
            validate();
            DialogResult = DialogResult.OK;
            Close();
        } catch (Exception exception) {
            for (int i = 0; i < fields.Count; i++) {
                fields[i].Property.SetValue(fields[i].Owner, originals[i]);
            }
            error.Text = exception.GetBaseException().Message;
        }
    }
    sealed record PropertyChoice(object Value, string Label) {
        public override string ToString() => Label;
    }
}
