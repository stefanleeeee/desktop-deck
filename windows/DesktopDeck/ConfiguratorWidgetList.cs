namespace DesktopDeck;

public sealed partial class Configurator {
    readonly EditorIconCache listIcons = new();
    void StyleWidgetList() {
        widgets.DrawMode = DrawMode.OwnerDrawFixed;
        widgets.ItemHeight = 48;
        widgets.DrawItem += (_, args) => {
            if (args.Index < 0 || args.Index >= widgets.Items.Count) { return; }
            bool selected = (args.State & DrawItemState.Selected) != 0;
            using var fill = new SolidBrush(selected ? palette.AccentSurface : EditorPalette.Sidebar);
            args.Graphics.FillRectangle(fill, args.Bounds);
            if (widgets.Items[args.Index] is Widget widget) {
                var icon = listIcons.Get(widget.IconId, draft.Icons.GetValueOrDefault(widget.IconId) ?? runtime.Asset(widget.IconId));
                if (icon != null) {
                    args.Graphics.DrawImage(icon, new Rectangle(args.Bounds.X + 4, args.Bounds.Y + 10, 26, 26));
                } else {
                    EditorGlyph.Draw(args.Graphics, EditorGlyph.ForWidget(widget.Type),
                        new(args.Bounds.X + 6, args.Bounds.Y + 13, 22, 22), selected ? palette.Accent : EditorPalette.Muted);
                }
                TextRenderer.DrawText(args.Graphics, widget.Label, Font,
                    new Rectangle(args.Bounds.X + 38, args.Bounds.Y + 2, args.Bounds.Width - 42, 24),
                    EditorPalette.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(args.Graphics, WidgetNames.Display(widget.Type), listDetailFont,
                    new Rectangle(args.Bounds.X + 38, args.Bounds.Y + 26, args.Bounds.Width - 42, 20),
                    EditorPalette.Muted, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        };
    }
    readonly Font listDetailFont = new("Segoe UI", 8.5f);
}
