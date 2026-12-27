package com.herogacha.game;

import android.app.job.JobParameters;
import android.app.job.JobService;

/** The one look a day while the game is closed. Android starts it, only with a connection; what it does stands in Updates. */
public final class UpdateJob extends JobService {
    @Override
    public boolean onStartJob(JobParameters parameters) {
        Updates.look(this, () -> jobFinished(parameters, false));
        return true;
    }

    /** Nothing to make up for: tomorrow is another look, and the game asks itself when it is opened. */
    @Override
    public boolean onStopJob(JobParameters parameters) {
        return false;
    }
}
