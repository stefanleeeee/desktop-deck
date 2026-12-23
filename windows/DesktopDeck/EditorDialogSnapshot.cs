namespace DesktopDeck;

// Renders isolated dialog examples without showing a window or starting transport.
internal static class EditorDialogSnapshot {
    public static void Render(string profilePath, string outputPath, string kind) {
        var config = ConfigStore.Read(profilePath);
        config.Validate();
        string parent = Path.GetDirectoryName(Path.GetFullPath(outputPath))!;
        var store = new ConfigStore(Path.Combine(parent, "dialog-profile-" + Guid.NewGuid().ToString("N")));
        store.Save(config);
        using var runtime = new DeckRuntime(store, startTransport: false);
        var palette = new EditorPalette();
        palette.SetAccent(config.Settings.EditorAccent);
        using Form form = kind switch {
            "catalog" => new WidgetCatalog(_ => { }, palette),
            "profiles" => new ProfilesDialog(runtime, palette),
            "grid" => new AdvancedSettingsDialog(config.Screens[0], palette, config.Validate),
            _ => new AdvancedSettingsDialog(new WidgetProperties(config.Screens.SelectMany(s => s.Widgets)
                .First(w => w.Type == kind)), palette, config.Validate)
        };
        EditorStyle.Apply(form, palette);
        Layout(form);
        using var image = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        Directory.CreateDirectory(parent);
        image.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
    }
    static void Layout(Control control) {
        _ = control.Handle;
        control.PerformLayout();
        foreach (Control child in control.Controls) {
            Layout(child);
        }
    }
}
