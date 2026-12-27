package com.herogacha.game;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;

/** What a tap on the notification starts: it notes the tap, brings the game to the front and is gone. It is never seen. */
public final class OpenNews extends Activity {
    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);
        Updates.tap();
        Intent game = getPackageManager().getLaunchIntentForPackage(getPackageName());
        if (game != null) startActivity(game);
        finish();
    }
}
