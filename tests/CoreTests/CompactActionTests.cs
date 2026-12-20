using DesktopDeck;

internal static class CompactActionTests {
    public static void Run() {
        foreach (var dimensions in new[] { (12, 8), (24, 16) }) {
            var screen = new DeckScreen { Columns = dimensions.Item1, Rows = dimensions.Item2 };
            var app = new Widget { Type = ActionButtonLayout.Type, ColumnSpan = 2, RowSpan = 3 };
            screen.Widgets.Add(app);
            if (!WidgetRules.TryResize(screen, app, 1, 1) || ActionButtonLayout.ShowLabel(app)
                    || !app.ShowLabel || ActionButtonLayout.CenterFraction(app) != .5f) {
                throw new Exception("Compact application button must resize and hide its caption without clearing the preference");
            }
            if (!WidgetRules.TryResize(screen, app, 2, 3) || !ActionButtonLayout.ShowLabel(app)) {
                throw new Exception("Application caption must return when enlarged");
            }
            app.ShowLabel = false;
            if (ActionButtonLayout.ShowLabel(app) || ActionButtonLayout.CenterFraction(app) != .5f) {
                throw new Exception("Manual caption preference must be preserved");
            }
        }
        Console.WriteLine("PASS application 1x1 resize, caption restoration and manual caption preference");
    }
}
