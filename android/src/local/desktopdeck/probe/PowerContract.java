package local.desktopdeck.probe;

/** Mirrored by Windows PowerContract.cs; protocol/v1.md. */
final class PowerContract {
    static final String SHUTDOWN = "shutdown";
    static final String SLEEP = "sleep";
    static final String RESTART = "restart";
    static final String SCREENSHOT = "screenshot";
    static final String LOCK = "lock";
    static final String MUTE = "mute";
    static final String MICROPHONE = "microphone";
    static final String REQUEST_SHUTDOWN = "request_shutdown";
    static final String CONFIRM_SHUTDOWN = "confirm_shutdown";
    static final String SLEEP_NOW = "sleep_now";
    static final String CONFIRMATION = "powerConfirmation";
    static final String TOKEN = "token";

    static boolean isPower(String type) {
        return SHUTDOWN.equals(type) || SLEEP.equals(type) || RESTART.equals(type);
    }
    static boolean isControl(String type) {
        return SCREENSHOT.equals(type) || LOCK.equals(type) || isPower(type) || MUTE.equals(type) || MICROPHONE.equals(type);
    }
    private PowerContract() {
    }
}
