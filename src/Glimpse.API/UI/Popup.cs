namespace Glimpse.API.UI;

public abstract class Popup
{
    private bool _isOpen;
    
    public virtual void OnOpen(IGlimpse glimpse) { }

    public virtual void OnGUI(IImmediateGUI ui) { }
}