using UnityEditor;
using UnityEngine;

/// <summary>How the recordings go into the game: one channel, and small. Short ones are ADPCM, which costs next to no work to play; long ones are Vorbis. All lie ready in memory, so that a blow sounds at once.</summary>
public class SoundFiles : AssetPostprocessor
{
    const string Folder = "Assets/Sounds/"; const float Short = 1;          // seconds
    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(Folder)) return; var to = (AudioImporter)assetImporter; to.forceToMono = true; to.loadInBackground = false; var how = to.defaultSampleSettings;
        how.loadType = AudioClipLoadType.CompressedInMemory; how.preloadAudioData = true; how.compressionFormat = AudioCompressionFormat.ADPCM; how.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; how.sampleRateOverride = 32000; to.defaultSampleSettings = how;
    }
    void OnPostprocessAudio(AudioClip clip)
    {
        if (!assetPath.StartsWith(Folder) || clip.length <= Short) return; var to = (AudioImporter)assetImporter; var how = to.defaultSampleSettings; if (how.compressionFormat == AudioCompressionFormat.Vorbis) return;
        how.compressionFormat = AudioCompressionFormat.Vorbis; how.quality = .6f; to.defaultSampleSettings = how; string path = assetPath; EditorApplication.delayCall += () => AssetDatabase.ImportAsset(path);
    }
}
