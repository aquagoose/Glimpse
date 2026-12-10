namespace Glimpse.API;

public class TrackInfo
{
    public readonly uint? TrackNumber;
    
    public readonly string? Title;

    public readonly string? Artist;

    public readonly string? Album;

    public readonly TimeSpan? Length;

    public readonly string? Genre;

    public readonly string? AlbumArtist;
    
    public readonly uint? TotalTracks;

    public readonly uint? DiscNumber;

    public readonly uint? TotalDiscs;

    public readonly Image? AlbumArt;

    public TrackInfo(uint? trackNumber = null, string? title = null, string? artist = null, string? album = null,
        TimeSpan? length = null, string? genre = null, string? albumArtist = null, uint? totalTracks = null,
        uint? discNumber = null, uint? totalDiscs = null, Image? albumArt = null)
    {
        TrackNumber = trackNumber;
        Title = title;
        Artist = artist;
        Album = album;
        Length = length;
        Genre = genre;
        AlbumArtist = albumArtist;
        TotalTracks = totalTracks;
        DiscNumber = discNumber;
        TotalDiscs = totalDiscs;
        AlbumArt = albumArt;
    }

    public class Image
    {
        public byte[]? Data;
        public string? Location;
        public string? MimeType;

        public Image(byte[]? data, string? location, string? mimeType)
        {
            Data = data;
            Location = location;
            MimeType = mimeType;
        }
    }
}