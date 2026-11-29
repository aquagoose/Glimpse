using System.Text.Json.Serialization;
using Glimpse.API;
using Glimpse.Audio;

namespace Glimpse.Configs;

[method: JsonConstructor]
public struct PlayerState()
{
    public ShuffleMode Shuffle;

    public RepeatMode Repeat;
    
    public double TrackSeconds;
    
    public AudioPlayer.QueuedTrack[] PlayQueue;

    public int[] PlayOrder;

    public int CurrentTrackIndex;
}