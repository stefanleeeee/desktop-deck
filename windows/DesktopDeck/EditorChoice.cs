namespace DesktopDeck;

internal sealed class EditorChoice : ComboBox {
    public EditorChoice() {
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 24;
        FlatStyle = FlatStyle.Flat;
        BackColor = EditorPalette.Surface;
        ForeColor = EditorPalette.Text;
    }
    protected override void OnDrawItem(DrawItemEventArgs e) {
        using var fill = new SolidBrush(EditorPalette.Surface);
        e.Graphics.FillRectangle(fill, e.Bounds);
        int index = e.Index >= 0 ? e.Index : SelectedIndex;
        if (index >= 0 && index < Items.Count) {
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[index]), Font, e.Bounds,
                EditorPalette.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
        base.OnDrawItem(e);
    }
}
