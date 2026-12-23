package local.desktopdeck.probe;

/** Plain-JVM compact layout checks; no Android runtime or power actions. */
public final class CompactButtonsTests {
    public static void main(String[] args) {
        String[] types = {ActionButtonLayout.TYPE, PowerContract.MUTE, PowerContract.MICROPHONE,
                PowerContract.SHUTDOWN, PowerContract.SLEEP};
        for (String type : types) {
            if (ActionButtonLayout.showLabel(type, 1, 1, true)
                    || ActionButtonLayout.centerFraction(type, 1, 1, true) != .5f
                    || !ActionButtonLayout.showLabel(type, 2, 2, true)) {
                throw new AssertionError("Compact control layout mismatch: " + type);
            }
        }
        System.out.println("Android compact button tests passed");
    }
}
