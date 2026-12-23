using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DesktopDeck;

internal sealed class EditorButton : Button {
    readonly EditorPalette palette;
    bool hovered;
    [DefaultValue(EditorSymbol.None)]
    public EditorSymbol Symbol { get; set; }
    [DefaultValue(false)]
    public bool Primary { get; set; }
    [DefaultValue(false)]
    public bool Quiet { get; set; }
    [DefaultValue(false)]
    public bool AlignLeft { get; set; }
    [DefaultValue(false)]
    public bool SelectedTab { get; set; }
    [DefaultValue(false)]
    public bool TabStyle { get; set; }
    [DefaultValue(false)]
    public bool TrailingPlus { get; set; }
    public EditorButton(EditorPalette palette, string text, Action action) {
        this.palette = palette;
        Text = text;
        AutoSize = false;
        Size = new Size(132, 40);
        Margin = new Padding(3);
        Cursor = Cursors.Hand;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = EditorPalette.Surface;
        ForeColor = EditorPalette.Text;
        UseVisualStyleBackColor = false;
        DoubleBuffered = true;
        Click += (_, _) => action();
    }
    protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color fill = Primary ? palette.Accent : hovered ? Color.FromArgb(48, 50, 52) : BackColor;
        if (!Quiet || hovered || Primary) {
            using var shape = PreviewPainter.Round(new(.5f, .5f, Width - 1, Height - 1), 7);
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, shape);
            if (!Primary) {
                using var border = new Pen(EditorPalette.Border);
                g.DrawPath(border, shape);
            }
        } else {
            g.Clear(BackColor);
        }
        Color text = !Enabled ? Color.FromArgb(100, 103, 106) : Primary ? palette.AccentText : EditorPalette.Text;
        float left = Symbol == EditorSymbol.None ? 12 : 42;
        if (Symbol != EditorSymbol.None) {
            float x = Text.Length == 0 ? (Width - 22) / 2f : 12;
            EditorGlyph.Draw(g, Symbol, new(x, (Height - 22) / 2f, 22, 22), SelectedTab ? palette.Accent : text);
        }
        using var brushText = new SolidBrush(text);
        using var format = new StringFormat {
            Alignment = Symbol == EditorSymbol.None && !TrailingPlus && !AlignLeft ? StringAlignment.Center : StringAlignment.Near,
            LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        g.DrawString(Text, Font, brushText, new RectangleF(left, 0, Math.Max(0, Width - left - (TrailingPlus ? 34 : 10)), Height), format);
        if (TrailingPlus) {
            EditorGlyph.Draw(g, EditorSymbol.Plus, new(Width - 29, (Height - 18) / 2f, 18, 18), text);
        }
        if (TabStyle && SelectedTab) {
            using var line = new Pen(palette.Accent, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(line, 12, Height - 3, Width - 12, Height - 3);
        }
        if (Focused && ShowFocusCues) {
            ControlPaint.DrawFocusRectangle(g, new Rectangle(4, 4, Width - 8, Height - 8), text, fill);
        }
    }
}
