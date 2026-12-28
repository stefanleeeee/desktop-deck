package local.desktopdeck.probe;

/** Plain JVM: no screenshot, lock or power action is executed. */
public final class TileCommandsTests {
    public static void main(String[] args) {
        String[] buttons = {PowerContract.SCREENSHOT, PowerContract.LOCK,
                "action_button", PowerContract.MUTE, PowerContract.MICROPHONE, "game_mode", "monitoring"};
        for (String button : buttons) {
            if (!TileCommands.shouldSend(button)) {
                throw new AssertionError("Missing tap dispatch: " + button);
            }
        }
        String[] nonButtons = {"label", "audio_mixer", "cpu_monitor", "", "unknown",
                PowerContract.RESTART, PowerContract.SHUTDOWN, PowerContract.SLEEP};
        for (String type : nonButtons) {
            if (TileCommands.shouldSend(type)) {
                throw new AssertionError("Unexpected direct dispatch: " + type);
            }
        }
        System.out.println("Android screenshot/lock tap dispatch tests passed");
    }
}
