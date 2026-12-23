namespace DesktopDeck;

// Mirrored by Android PowerContract.java; see protocol/v1.md.
public static class PowerContract {
    public const string Shutdown = "shutdown";
    public const string Sleep = "sleep";
    public const string Restart = "restart";
    public const string Screenshot = "screenshot";
    public const string Lock = "lock";
    public const string Mute = "mute";
    public const string Microphone = "microphone";
    public const string RequestShutdown = "request_shutdown";
    public const string ConfirmShutdown = "confirm_shutdown";
    public const string SleepNow = "sleep_now";
    public const string Confirmation = "powerConfirmation";
    public const string WidgetId = "widgetId";
    public const string Token = "token";
    public const string Session = "session";
    public const string Revision = "revision";
    public const long ConfirmationMilliseconds = 30000;
    public static bool IsPower(string type) => type is Shutdown or Sleep or Restart;
    public static bool IsControl(string type) => type is Mute or Microphone or Shutdown or Sleep or Restart or Screenshot or Lock;
}
