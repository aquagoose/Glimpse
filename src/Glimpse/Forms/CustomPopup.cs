global using APIPopup = Glimpse.API.UI.Popup;
using System.Drawing;
using System.Numerics;
using Hexa.NET.ImGui;

namespace Glimpse.Forms;

public class CustomPopup : Popup
{
    private readonly APIPopup _popup;
    private SettingsPopup.ImmediateGUI _gui;

    public CustomPopup(APIPopup popup)
    {
        _popup = popup;
    }

    public override void Open()
    {
        _gui = new SettingsPopup.ImmediateGUI(Glimpse);
        _popup.IsOpen = true;
        _popup.OnOpen(Glimpse);
    }

    protected override void Update(float dt)
    {
        string title = _popup.Title ?? "My Popup";
        Vector2? size = null;
        if (_popup.Size is Size popupSize)
            size = new Vector2(popupSize.Width, popupSize.Height) * Scale;
        
        if (ImGui.OpenPopupModal(title, size))
        {
            _popup.OnGUI(_gui);
            ImGui.EndPopup();
        }
        
        if (!_popup.IsOpen)
            Close();
    }

    public override void Close()
    {
        _popup.IsOpen = false;
        base.Close();
    }
}