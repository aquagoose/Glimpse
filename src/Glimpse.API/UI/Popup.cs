using System.Drawing;

namespace Glimpse.API.UI;

public abstract class Popup
{
    public bool IsOpen;

    public string? Title { get; protected set; } = null;

    public Size? Size { get; protected set; } = null;
    
    public virtual void OnOpen(IGlimpse glimpse) { }

    public virtual void OnGUI(IImmediateGUI ui) { }

    public virtual void Close()
    {
        IsOpen = false;
    }
}