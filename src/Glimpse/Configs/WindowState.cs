using System.Drawing;
using System.Text.Json.Serialization;

namespace Glimpse.Configs;

[method: JsonConstructor]
public struct WindowState()
{
    public Point Position;

    public Size Size;

    public bool Maximized;
}