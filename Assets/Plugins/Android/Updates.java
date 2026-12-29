package com.herogacha.game;

import android.app.Activity;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.app.job.JobInfo;
import android.app.job.JobScheduler;
import android.content.ActivityNotFoundException;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.content.pm.Signature;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.Settings;
import androidx.core.content.FileProvider;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashSet;
import java.util.Set;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/**
 * Asks for the note about the newest version, downloads it and hands it to Android's own installer. Updates.cs reads the fields and speaks to the player.
 * If the note names a small update for the installed build, only that is loaded and the new file is rebuilt here from the installed one (Patching.java);
 * whatever goes wrong with it, the whole file is loaded as before.
 * Only a file that can really update this game is kept: size and SHA-256 as in the note, same package, same signature, higher version.
 * The address of the note stands in the manifest (Assets/Editor/Release.cs puts it there). Without one nothing is ever asked.
 * While the game is closed, Android looks about once a day (UpdateJob) and shows one quiet notification for each new version; a tap leads to the news (OpenNews).
 */
public final class Updates {

    /** The same numbers as in Updates.cs. */
    private static final int NONE = 0, OFFER = 1, LOADING = 2, READY = 3, FAILED = 4;
    private static final int MOST_NOTE = 64 * 1024;
    private static final long MOST_FILE = 1024L * 1024 * 1024;
    /** The number of the daily job and of the notification, and the name of both its channel and what is remembered of it. */
    private static final int JOB = 1, SIGN = 1;
    private static final String KEPT = "updates", PERMISSION = "android.permission.POST_NOTIFICATIONS";
    private static final long DAY = 24L * 60 * 60 * 1000;

    /** One at a time: a question never meets a download. */
    private static final ExecutorService worker = Executors.newSingleThreadExecutor();
    private static volatile int step = NONE;
    private static volatile long loaded;
    private static volatile String trouble = "";
    private static volatile Note note;
    /** The questions are counted, so that Updates.cs knows when its own has its answer. */
    private static int asks;
    private static volatile int answers;
    private static volatile boolean reached;
    private static volatile boolean tapped;
    private static volatile boolean preparing;

    private static final class Note {
        int build;
        long size;
        String name, sha256, news;
        /** The small update for this phone's build; size 0 if there is none. volatile: given up in the worker, read by the game. */
        volatile long patchSize;
        String patchSha256;
    }

    private static final class Trouble extends Exception {
        Trouble(String code) { super(code); }
    }

    private Updates() { }

    public static int step() { return step; }
    public static long loaded() { return loaded; }
    /** "network", "space" or "invalid" after a download that failed. */
    public static String trouble() { return trouble; }
    /** What is to be loaded: the small update while there is one. */
    public static long size() { Note n = note; return n == null ? 0 : n.patchSize > 0 ? n.patchSize : n.size; }
    /** The small update is loaded and the new file is being built from it. */
    public static boolean preparing() { return preparing; }
    public static String name() { Note n = note; return n == null ? "" : n.name; }
    public static String news() { Note n = note; return n == null ? "" : n.news; }

    public static int answers() { return answers; }
    public static boolean reached() { return reached; }

    /** Whatever goes wrong here only shows in reached(): Updates.cs says it if the player has asked. Returns the number of this question. */
    public static int ask(Activity activity) {
        Context context = activity.getApplicationContext();
        int number = ++asks;
        worker.execute(() -> {
            boolean got = step == LOADING;
            try {
                if (got) return;
                Note found = read(context);
                boolean newer = found.build > ownBuild(context);
                File ready = newer ? file(context, found.build) : null;
                // What is left of an update that was installed, or of an older one that never was.
                for (File old : files(context)) if (!old.equals(ready) && !(newer && (old.equals(begun(context, found.build)) || old.equals(small(context, found.build))))) old.delete();
                got = true;
                if (!newer) { notices(context).cancel(SIGN); step = NONE; note = null; return; }
                note = found;
                step = ready.exists() && fits(context, ready, found) ? READY : OFFER;
            } catch (Trouble | IOException | JSONException | RuntimeException exception) {
                // No connection, or the server is off. An offer that is already there stays.
            } finally {
                reached = got;
                answers = number;
            }
        });
        return number;
    }

    static void tap() { tapped = true; }

    /** True once after a tap on the notification. */
    public static boolean tapped() {
        boolean was = tapped;
        tapped = false;
        return was;
    }

    /** From Android 13 on the player decides about notifications; Android asks only the first times anyway. */
    public static void permit(Activity activity) {
        if (Build.VERSION.SDK_INT < 33 || !told(activity) || activity.checkSelfPermission(PERMISSION) == PackageManager.PERMISSION_GRANTED) return;
        activity.runOnUiThread(() -> activity.requestPermissions(new String[] { PERMISSION }, 1));
    }

    /** Sets up the daily look, once; it stays over a restart of the phone. */
    public static void watch(Activity activity) {
        Context context = activity.getApplicationContext();
        JobScheduler jobs = (JobScheduler) context.getSystemService(Context.JOB_SCHEDULER_SERVICE);
        if (!told(context) || jobs.getPendingJob(JOB) != null) return;
        jobs.schedule(new JobInfo.Builder(JOB, new ComponentName(context, UpdateJob.class))
            .setPeriodic(DAY, DAY / 4)
            .setRequiredNetworkType(JobInfo.NETWORK_TYPE_ANY)
            .setPersisted(true)
            .build());
    }

    static void look(Context from, Runnable done) {
        Context context = from.getApplicationContext();
        worker.execute(() -> {
            try {
                Note found = read(context);
                SharedPreferences kept = context.getSharedPreferences(KEPT, Context.MODE_PRIVATE);
                if (found.build > ownBuild(context) && found.build > kept.getInt("shown", 0) && show(context, found)) kept.edit().putInt("shown", found.build).apply();
            } catch (Trouble | IOException | JSONException | RuntimeException exception) {
                // No connection, or the server is off.
            } finally {
                done.run();
            }
        });
    }

    private static NotificationManager notices(Context context) {
        return (NotificationManager) context.getSystemService(Context.NOTIFICATION_SERVICE);
    }

    /** False if the player does not let it be shown: then this version is still owed. */
    private static boolean show(Context context, Note found) {
        NotificationManager manager = notices(context);
        if (!manager.areNotificationsEnabled()) return false;
        manager.createNotificationChannel(new NotificationChannel(KEPT, "New versions", NotificationManager.IMPORTANCE_LOW));
        String first = "";
        for (String line : found.news.split("\n")) if (line.startsWith("- ")) { first = line.substring(2); break; }
        PendingIntent tap = PendingIntent.getActivity(context, 0, new Intent(context, OpenNews.class).addFlags(Intent.FLAG_ACTIVITY_NEW_TASK),
            PendingIntent.FLAG_IMMUTABLE | PendingIntent.FLAG_UPDATE_CURRENT);
        manager.notify(SIGN, new Notification.Builder(context, KEPT)
            .setSmallIcon(android.R.drawable.stat_sys_download_done)
            .setContentTitle("New version " + found.name)
            .setContentText(first)
            .setStyle(new Notification.BigTextStyle().bigText(first))
            .setContentIntent(tap)
            .setAutoCancel(true)
            .build());
        return true;
    }

    /** Whether this build has an address to ask at all. */
    private static boolean told(Context context) {
        try {
            address(context);
            return true;
        } catch (Trouble exception) {
            return false;
        }
    }

    public static void load(Activity activity) {
        Context context = activity.getApplicationContext();
        Note wanted = note;
        if (wanted == null || step == LOADING || step == READY) return;
        loaded = 0;
        trouble = "";
        step = LOADING;
        worker.execute(() -> {
            try {
                fetch(context, wanted);
                step = READY;
            } catch (Trouble exception) {
                fail(exception.getMessage().equals("gone") ? "network" : exception.getMessage());
            } catch (IOException | RuntimeException exception) {
                fail("network");
            }
        });
    }

    private static void fail(String code) {
        trouble = code;
        step = FAILED;
    }

    public static boolean allowed(Activity activity) {
        return activity.getPackageManager().canRequestPackageInstalls();
    }

    /** Android's screen for "install unknown apps". Some versions close the game when the switch is turned; the downloaded file is found again. */
    public static void allow(Activity activity) {
        try {
            activity.startActivity(new Intent(Settings.ACTION_MANAGE_UNKNOWN_APP_SOURCES, Uri.parse("package:" + activity.getPackageName())));
        } catch (ActivityNotFoundException exception) {
            fail("invalid");
        }
    }

    /** Android asks the player itself, and checks the signature once more. */
    public static void install(Activity activity) {
        Context context = activity.getApplicationContext();
        Note wanted = note;
        if (wanted == null || step != READY) return;
        worker.execute(() -> {
            File file = file(context, wanted.build);
            // The phone may have cleared its cache meanwhile.
            if (!fits(context, file, wanted)) {
                file.delete();
                step = OFFER;
                return;
            }
            Uri shared = FileProvider.getUriForFile(context, context.getPackageName() + ".updates", file);
            Intent installer = new Intent(Intent.ACTION_VIEW)
                .setDataAndType(shared, "application/vnd.android.package-archive")
                .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_ACTIVITY_NEW_TASK);
            try {
                activity.startActivity(installer);
            } catch (ActivityNotFoundException | SecurityException exception) {
                fail("invalid");
            }
        });
    }

    private static String address(Context context) throws Trouble {
        try {
            Bundle about = context.getPackageManager().getApplicationInfo(context.getPackageName(), PackageManager.GET_META_DATA).metaData;
            String address = about == null ? null : about.getString("com.herogacha.updates");
            if (address == null || !address.startsWith("https://")) throw new Trouble("invalid");
            return address;
        } catch (PackageManager.NameNotFoundException exception) {
            throw new Trouble("invalid");
        }
    }

    /** A redirect is refused, so only the one server is ever asked. */
    private static HttpURLConnection open(String address) throws IOException {
        HttpURLConnection connection = (HttpURLConnection) new URL(address).openConnection();
        connection.setInstanceFollowRedirects(false);
        connection.setUseCaches(false);
        connection.setConnectTimeout(10_000);
        connection.setReadTimeout(30_000);
        // Without this Android asks for a packed answer and the size is unknown.
        connection.setRequestProperty("Accept-Encoding", "identity");
        return connection;
    }

    private static Note read(Context context) throws Trouble, IOException, JSONException {
        HttpURLConnection connection = open(address(context));
        try {
            if (connection.getResponseCode() != 200) throw new Trouble("network");
            ByteArrayOutputStream text = new ByteArrayOutputStream();
            try (InputStream from = connection.getInputStream()) {
                byte[] buffer = new byte[4096];
                for (int count; (count = from.read(buffer)) >= 0; ) {
                    text.write(buffer, 0, count);
                    if (text.size() > MOST_NOTE) throw new Trouble("invalid");
                }
            }
            JSONObject json = new JSONObject(new String(text.toByteArray(), StandardCharsets.UTF_8));
            Note found = new Note();
            found.build = json.getInt("build");
            found.size = json.getLong("size");
            found.name = json.getString("name");
            found.sha256 = json.getString("sha256");
            // Every version that this phone has missed, in the form of notes.txt, which Notes.cs reads.
            JSONArray notes = json.optJSONArray("notes");
            StringBuilder news = new StringBuilder();
            long own = ownBuild(context);
            for (int i = 0; notes != null && i < notes.length(); i++) {
                JSONObject one = notes.getJSONObject(i);
                if (one.getInt("build") <= own) continue;
                news.append("# ").append(one.getInt("build")).append(' ').append(one.getString("name"));
                if (one.has("date")) news.append(' ').append(one.getString("date"));
                news.append('\n');
                JSONArray lines = one.getJSONArray("lines");
                for (int k = 0; k < lines.length(); k++) {
                    String line = lines.getString(k).replace('\n', ' ');
                    news.append(line.startsWith("## ") ? "" : "- ").append(line).append('\n');          // a heading stays one
                }
            }
            found.news = news.toString();
            if (found.build <= 0 || found.size <= 0 || found.size > MOST_FILE || !found.sha256.matches("[0-9a-f]{64}")) throw new Trouble("invalid");
            JSONObject patches = json.optJSONObject("patches"), small = patches == null ? null : patches.optJSONObject(Long.toString(own));
            if (small != null && small.optString("sha256").matches("[0-9a-f]{64}")) {
                found.patchSha256 = small.getString("sha256");
                long length = small.optLong("size");
                found.patchSize = length > 0 && length < found.size ? length : 0;
            }
            return found;
        } finally {
            connection.disconnect();
        }
    }

    /** A broken connection ends the try, for the small update and for the whole file alike; only a small update that cannot be used gives way to the whole file. */
    private static void fetch(Context context, Note wanted) throws Trouble, IOException {
        File file = file(context, wanted.build), part = begun(context, wanted.build), patch = small(context, wanted.build);
        if (file.exists() && fits(context, file, wanted)) return;
        for (File old : files(context)) if (!old.equals(part) && !old.equals(patch)) old.delete();
        // A whole file that is half there is finished first: its small update has failed before.
        if (wanted.patchSize > 0 && part.exists()) wanted.patchSize = 0;
        if (wanted.patchSize > 0 && rebuild(context, wanted, patch, file)) return;
        String whole = address(context) + "/apk?build=" + wanted.build;
        download(context, whole, part, wanted.size);
        if (!fits(context, part, wanted) || !part.renameTo(file)) {
            part.delete();
            throw new Trouble("invalid");
        }
    }

    /** True if file is there and fits. False: the small update is given up for this version, size() says the whole file from now on. */
    private static boolean rebuild(Context context, Note wanted, File patch, File file) throws Trouble, IOException {
        File built = new File(folder(context), "HeroGacha-" + wanted.build + ".apk.built"), work = new File(context.getCacheDir(), "patching");
        try {
            // The old parts unpacked, the new file and some room over.
            if (wanted.patchSize + 600L * 1024 * 1024 <= folder(context).getUsableSpace()) {
                download(context, address(context) + "/apk?build=" + wanted.build + "&from=" + ownBuild(context), patch, wanted.patchSize);
                if (wanted.patchSha256.equals(sha256(patch))) {
                    preparing = true;
                    work.mkdirs();
                    Patching.apply(new File(context.getApplicationInfo().sourceDir), patch, built, work);
                    if (fits(context, built, wanted) && built.renameTo(file)) {
                        patch.delete();
                        return true;
                    }
                }
            }
        } catch (Trouble exception) {
            // No connection: what is loaded stays, and the next try goes on with it. A server without the file: the whole one.
            if (exception.getMessage().equals("network")) throw exception;
        } catch (IOException exception) {
            if (patch.length() < wanted.patchSize) throw exception;          // broke off while loading
        } catch (RuntimeException | OutOfMemoryError exception) {
            // A fault in the rebuilding: the whole file.
        } finally {
            preparing = false;
            built.delete();
            File[] left = work.listFiles();
            if (left != null) for (File f : left) f.delete();
        }
        patch.delete();
        wanted.patchSize = 0;
        loaded = 0;
        return false;
    }

    /** What came before a break stays, and the next try asks only for the rest. */
    private static void download(Context context, String address, File part, long size) throws Trouble, IOException {
        if (part.length() > size) part.delete();
        long sum = part.length();
        loaded = sum;
        if (sum == size) return;
        if (size - sum + 32L * 1024 * 1024 > folder(context).getUsableSpace()) throw new Trouble("space");
        HttpURLConnection connection = open(address);
        if (sum > 0) connection.setRequestProperty("Range", "bytes=" + sum + "-");
        try {
            int code = connection.getResponseCode();
            if (code == 200) sum = 0;          // the whole file again
            else if (code != 206 || sum == 0) throw new Trouble(code == 404 ? "gone" : "network");
            loaded = sum;
            try (InputStream from = connection.getInputStream(); OutputStream to = new FileOutputStream(part, sum > 0)) {
                byte[] buffer = new byte[64 * 1024];
                for (int count; (count = from.read(buffer)) >= 0; ) {
                    sum += count;
                    if (sum > size) {
                        part.delete();
                        throw new Trouble("invalid");
                    }
                    to.write(buffer, 0, count);
                    loaded = sum;
                }
            }
            if (sum < size) throw new Trouble("network");
        } finally {
            connection.disconnect();
        }
    }

    private static File small(Context context, int build) {
        return new File(folder(context), "HeroGacha-" + build + ".patch.part");
    }

    private static File begun(Context context, int build) {
        return new File(folder(context), "HeroGacha-" + build + ".apk.part");
    }

    private static File folder(Context context) {
        File folder = new File(context.getCacheDir(), "updates");
        folder.mkdirs();
        return folder;
    }

    private static File[] files(Context context) {
        File[] files = folder(context).listFiles();
        return files == null ? new File[0] : files;
    }

    private static File file(Context context, int build) {
        return new File(folder(context), "HeroGacha-" + build + ".apk");
    }

    private static long ownBuild(Context context) {
        try {
            return version(context.getPackageManager().getPackageInfo(context.getPackageName(), 0));
        } catch (PackageManager.NameNotFoundException exception) {
            return Long.MAX_VALUE;
        }
    }

    /** The file of the note, and one that Android will take as an update of this game. */
    private static boolean fits(Context context, File file, Note wanted) {
        if (file.length() != wanted.size || !wanted.sha256.equals(sha256(file))) return false;
        PackageManager packages = context.getPackageManager();
        String name = context.getPackageName();
        try {
            PackageInfo found = packages.getPackageArchiveInfo(file.getPath(), 0);
            if (found == null || !name.equals(found.packageName) || version(found) != wanted.build || version(found) <= ownBuild(context)) return false;
            Set<Signature> own = signers(flags -> packages.getPackageInfo(name, flags));
            return !own.isEmpty() && own.equals(signers(flags -> packages.getPackageArchiveInfo(file.getPath(), flags)));
        } catch (PackageManager.NameNotFoundException | RuntimeException exception) {
            return false;
        }
    }

    private static String sha256(File file) {
        try (InputStream from = new FileInputStream(file)) {
            MessageDigest digest = MessageDigest.getInstance("SHA-256");
            byte[] buffer = new byte[64 * 1024];
            for (int count; (count = from.read(buffer)) >= 0; ) digest.update(buffer, 0, count);
            StringBuilder text = new StringBuilder();
            for (byte b : digest.digest()) text.append(String.format("%02x", b));
            return text.toString();
        } catch (IOException | NoSuchAlgorithmException exception) {
            return "";
        }
    }

    @SuppressWarnings("deprecation")
    private static long version(PackageInfo info) {
        return Build.VERSION.SDK_INT >= Build.VERSION_CODES.P ? info.getLongVersionCode() : info.versionCode;
    }

    private interface Reader {
        PackageInfo read(int flags) throws PackageManager.NameNotFoundException;
    }

    /** Some versions of Android give the newer kind of answer only for installed apps, not for a file. */
    @SuppressWarnings("deprecation")
    private static Set<Signature> signers(Reader reader) throws PackageManager.NameNotFoundException {
        Signature[] signers = null;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P) {
            PackageInfo info = reader.read(PackageManager.GET_SIGNING_CERTIFICATES);
            if (info != null && info.signingInfo != null) signers = info.signingInfo.getApkContentsSigners();
        }
        if (signers == null || signers.length == 0) {
            PackageInfo info = reader.read(PackageManager.GET_SIGNATURES);
            signers = info == null ? null : info.signatures;
        }
        return signers == null ? Collections.emptySet() : new HashSet<>(Arrays.asList(signers));
    }
}
