using System.Drawing;

namespace Glimpse.API.UI;

public abstract class Popup
{
    private bool _isOpen;

    public string? Title { get; protected set; } = null;

    public Size? Size { get; protected set; } = null;
    
    public virtual void OnOpen(IGlimpse glimpse) { }

    public virtual void OnGUI(IImmediateGUI ui) { }
}