global using APIPopup = Glimpse.API.UI.Popup;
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
        _popup.OnOpen(Glimpse);
    }

    protected override void Update(float dt)
    {
        if (ImGui.OpenPopupModal("Test popup"))
        {
            _popup.OnGUI(_gui);
            ImGui.EndPopup();
        }
    }
}