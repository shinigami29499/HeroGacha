using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>How the recordings go into the game: small, and exactly as loud as they are. Tools/sounds.py already writes one channel; Unity's own way to one channel would raise each file to the full level and spoil the balance. Short ones are ADPCM, which costs next to no work to play; long ones are Vorbis. All lie ready in memory, so that a blow sounds at once.
/// All is decided before the import, by the size of the file: whatever asks for a second import here is asked again by that one, without end.</summary>
public class SoundFiles : AssetPostprocessor
{
    const string Folder = "Assets/Sounds/"; const int Rate = 32000, Short = Rate * 2;          // bytes of one second as Tools/sounds.py writes it: one channel, two bytes each
    /// <summary>Raise it with every change of the rules below. New files and a new rule often arrive together: Unity then imports the files with the old rule before it has compiled the new one, and a raised number makes it import them again afterwards.</summary>
    public override uint GetVersion() => 4;
    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(Folder)) return; var to = (AudioImporter)assetImporter; to.forceToMono = false; to.loadInBackground = false; var how = to.defaultSampleSettings; bool brief = new FileInfo(assetPath).Length <= Short + 1024;
        how.loadType = AudioClipLoadType.CompressedInMemory; how.preloadAudioData = true;
        if (assetPath.Contains("/Music/")) { to.loadInBackground = true; how.preloadAudioData = false; how.loadType = AudioClipLoadType.Streaming; how.compressionFormat = AudioCompressionFormat.Vorbis; how.quality = .3f; how.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; how.sampleRateOverride = Rate; to.defaultSampleSettings = how; return; }          // two channels, read bit by bit while it plays
        if (assetPath.Contains("/Surroundings/")) { to.loadInBackground = true; how.preloadAudioData = false; how.compressionFormat = AudioCompressionFormat.Vorbis; how.quality = .45f; how.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; how.sampleRateOverride = Rate; to.defaultSampleSettings = how; return; }          // long, and loaded only while they are heard
        how.compressionFormat = brief ? AudioCompressionFormat.ADPCM : AudioCompressionFormat.Vorbis; how.quality = .6f; how.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; how.sampleRateOverride = Rate; to.defaultSampleSettings = how;
    }
}
