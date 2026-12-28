package local.desktopdeck.probe;

/** Only configured button kinds send a zero-value command on tap. */
final class TileCommands {
    static boolean shouldSend(String type) {
        return "action_button".equals(type) || PowerContract.MICROPHONE.equals(type)
                || "game_mode".equals(type) || PowerContract.MUTE.equals(type)
                || "monitoring".equals(type) || PowerContract.SCREENSHOT.equals(type)
                || PowerContract.LOCK.equals(type);
    }
    private TileCommands() { }
}
