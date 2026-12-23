using System.Runtime.InteropServices;

namespace DesktopDeck;

internal static class EditorStyle {
    public const string PreserveColorTag = "editor-color-swatch";
    public static void Apply(Control control, EditorPalette palette) {
        if (control is Form) {
            control.BackColor = EditorPalette.Background;
            control.ForeColor = EditorPalette.Text;
        } else if (control is TextBox or NumericUpDown or ComboBox) {
            control.BackColor = EditorPalette.Surface;
            control.ForeColor = EditorPalette.Text;
            if (control is ComboBox combo) { combo.FlatStyle = FlatStyle.Flat; }
        } else if (control is ListBox list) {
            list.BackColor = EditorPalette.Sidebar;
            list.ForeColor = EditorPalette.Text;
            list.BorderStyle = BorderStyle.None;
            if (list.DrawMode == DrawMode.Normal) {
                list.DrawMode = DrawMode.OwnerDrawFixed;
                list.ItemHeight = 30;
                list.DrawItem += (_, args) => {
                    if (args.Index < 0) { return; }
                    bool selected = (args.State & DrawItemState.Selected) != 0;
                    using var fill = new SolidBrush(selected ? palette.AccentSurface : EditorPalette.Sidebar);
                    args.Graphics.FillRectangle(fill, args.Bounds);
                    TextRenderer.DrawText(args.Graphics, list.GetItemText(list.Items[args.Index]), list.Font, args.Bounds,
                        EditorPalette.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                };
            }
        } else if (control is Button button && button is not EditorButton && !Equals(button.Tag, PreserveColorTag)) {
            button.BackColor = EditorPalette.Surface;
            button.ForeColor = EditorPalette.Text;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = EditorPalette.Border;
        } else if (control is PropertyGrid grid) {
            grid.ViewBackColor = EditorPalette.Surface;
            grid.ViewForeColor = EditorPalette.Text;
            grid.LineColor = EditorPalette.Border;
            grid.HelpBackColor = EditorPalette.Background;
            grid.HelpForeColor = EditorPalette.Muted;
            grid.CategoryForeColor = EditorPalette.Muted;
        }
        foreach (Control child in control.Controls) { Apply(child, palette); }
        control.Invalidate();
    }
    public static void DarkCaption(Form form) {
        if (!form.IsHandleCreated) { return; }
        int dark = 1;
        try { DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int)); }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
    }
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
}
