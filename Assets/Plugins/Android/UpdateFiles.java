package com.herogacha.game;

import androidx.core.content.FileProvider;

/** Lets Android's installer read the downloaded update. A class of its own, so that it never meets the provider of another library in the manifest. */
public final class UpdateFiles extends FileProvider { }
