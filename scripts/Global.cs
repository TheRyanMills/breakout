using Godot;
using Godot.Collections;

public partial class Global : Node
{
    public static Global Instance { get; private set; }

    public readonly Array<Color> COLORS = [
        new Color(1.0f, 0.4f, 0.6f), // Rose
        new Color(1.0f, 0.3f, 0.3f), // Red
        new Color(1.0f, 0.5f, 0.2f), // Orange
        new Color(1.0f, 0.8f, 0.0f), // Yellow
        new Color(0.3f, 0.8f, 0.3f), // Green
        new Color(0.3f, 0.3f, 1.0f), // Blue
        new Color(0.5f, 0.3f, 1.0f), // Purple
        new Color(0.0f, 0.8f, 0.8f), // Cyan
	];

    public override void _Ready()
    {
        Instance = this;
    }
}
