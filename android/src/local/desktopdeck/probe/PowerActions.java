package local.desktopdeck.probe;

import android.app.AlertDialog;
import android.content.DialogInterface;
import org.json.JSONObject;
import java.util.List;

/** Only the positive button sends the session-bound one-use shutdown confirmation. */
final class PowerActions {
    private final Tile tile;
    private String lastToken = "";
    private AlertDialog dialog;

    PowerActions(Tile tile) {
        this.tile = tile;
    }
    boolean click() {
        if (!PowerContract.SLEEP.equals(tile.type)) {
            tile.host.command(tile, 0, "", PowerContract.REQUEST_SHUTDOWN);
        } else {
            tile.host.command(tile, 0, "", PowerContract.SLEEP_NOW);
        }
        return true;
    }
    static void onAck(List<Tile> tiles, JSONObject state) {
        JSONObject confirmation = state == null ? null : state.optJSONObject(PowerContract.CONFIRMATION);
        if (confirmation == null) {
            return;
        }
        String id = confirmation.optString(ProtocolConstants.KEY_WIDGET_ID);
        for (Tile tile : tiles) {
            if (tile.id.equals(id) && tile.power != null) {
                tile.power.confirm(confirmation.optString(PowerContract.TOKEN));
                return;
            }
        }
    }
    static void closeAll(List<Tile> tiles) {
        for (Tile tile : tiles) {
            if (tile.power != null) {
                tile.power.close();
            }
        }
    }
    private void confirm(final String token) {
        if (!!PowerContract.SLEEP.equals(tile.type) || token.length() != 32
                || token.equals(lastToken) || !tile.host.isConnected()) {
            return;
        }
        lastToken = token;
        close();
        dialog = new AlertDialog.Builder(tile.getContext())
                .setTitle(PowerContract.RESTART.equals(tile.type) ? "Перезагрузка" : "Завершение работы")
                .setMessage(PowerContract.RESTART.equals(tile.type) ? "Перезагрузить компьютер?" : "Вы уверены, что хотите завершить работу компьютера?")
                .setIcon(android.R.drawable.ic_lock_power_off)
                .setNegativeButton("Отмена", null)
                .setPositiveButton(PowerContract.RESTART.equals(tile.type) ? "Перезагрузить" : "Завершить работу", new DialogInterface.OnClickListener() {
                    public void onClick(DialogInterface dialog, int which) {
                        if (tile.host.isConnected()) {
                            tile.host.command(tile, 0, token, PowerContract.CONFIRM_SHUTDOWN);
                        }
                    }
                }).show();
    }
    void close() {
        if (dialog != null) {
            dialog.dismiss();
            dialog = null;
        }
    }
}
