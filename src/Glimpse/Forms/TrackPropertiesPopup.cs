using System.Runtime.CompilerServices;
using Glimpse.API;
using Glimpse.API.Library;
using Glimpse.Graphics;
using Hexa.NET.ImGui;

namespace Glimpse.Forms;

public class TrackPropertiesPopup : Popup
{
    private string _path;
    private TrackInfo? _info;
    private Image? _albumArt;

    public TrackPropertiesPopup(string path)
    {
        _path = path;
    }

    public override void Open()
    {
        if (!Glimpse.Player.TryGetTrackInfoForFile(_path, out _info))
            return;

        if (_info!.AlbumArt?.Data != null)
            _albumArt = Renderer.CreateImage(_info!.AlbumArt!.Data);
    }

    protected override void Update(float dt)
    {
        if (_info is null)
        {
            Close();
            return;
        }

        Locale locale = Glimpse.Locale;

        if (ImGui.OpenPopupModal(locale.GetString("Popup.TrackProperties.Name"), ScaleVec(800, 500)))
        {
            ImGui.BeginChild("TrackInfo", ScaleVec(400, 0));
            {
                ImGui.SetNextItemWidth(25);
                NumericInput("##TrackNumber", ref _info!.TrackNumber);
                ImGui.SameLine();
                ImGui.TextUnformatted("/");
                ImGui.SameLine();
                ImGui.SetNextItemWidth(25);
                NumericInput("Track", ref _info!.TotalTracks);

                ImGui.SetNextItemWidth(25);
                NumericInput("##DiscNumber", ref _info!.DiscNumber);
                ImGui.SameLine();
                ImGui.TextUnformatted("/");
                ImGui.SameLine();
                ImGui.SetNextItemWidth(25);
                NumericInput("Disc", ref _info!.TotalDiscs);

                ImGui.Separator();

                ImGui.InputText("Title", ref _info!.Title, 1000);
                ImGui.InputText("Artist", ref _info!.Artist, 1000);
                ImGui.InputText("Album", ref _info!.Album, 1000);
                ImGui.InputText("Genre", ref _info!.Genre, 1000);
                ImGui.InputText("Album Artist", ref _info!.AlbumArtist, 1000);
                
                ImGui.EndChild();
            }
            
            ImGui.SameLine();

            ImGui.BeginChild("AlbumArt");
            {
                if (ImGui.ImageButton("AlbumArtSelect", _albumArt.TexRef, ScaleVec(256)))
                    Console.WriteLine("Egg");
                
                ImGui.TextUnformatted("Album Art");
                
                ImGui.EndChild();
            }

            if (ImGui.Button(locale.GetString("Button.Close")))
                Close();
            
            ImGui.EndPopup();
        }
    }

    private static void NumericInput(string name, ref uint? value)
    {
        string strValue = value?.ToString() ?? string.Empty;

        if (ImGui.InputText(name, ref strValue, 1000))
        {
            if (string.IsNullOrWhiteSpace(strValue))
                value = null;
            else if (uint.TryParse(strValue, out uint val))
                value = val;
        }
    }
}