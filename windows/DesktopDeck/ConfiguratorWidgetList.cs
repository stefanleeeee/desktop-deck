namespace DesktopDeck;

public sealed partial class Configurator {
    void StyleWidgetList() {
        widgets.DrawMode = DrawMode.OwnerDrawFixed;
        widgets.ItemHeight = 32;
        widgets.DrawItem += (_, args) => {
            if (args.Index < 0 || args.Index >= widgets.Items.Count) { return; }
            bool selected = (args.State & DrawItemState.Selected) != 0;
            using var fill = new SolidBrush(selected ? palette.AccentSurface : EditorPalette.Sidebar);
            args.Graphics.FillRectangle(fill, args.Bounds);
            if (widgets.Items[args.Index] is Widget widget) {
                EditorGlyph.Draw(args.Graphics, EditorGlyph.ForWidget(widget.Type),
                    new(args.Bounds.X + 5, args.Bounds.Y + 7, 18, 18), selected ? palette.Accent : EditorPalette.Muted);
                TextRenderer.DrawText(args.Graphics, widget.Label, Font,
                    new Rectangle(args.Bounds.X + 32, args.Bounds.Y, args.Bounds.Width - 36, args.Bounds.Height),
                    EditorPalette.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        };
    }
}
