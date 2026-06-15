namespace TemplateMethodGameAI.Models;

public readonly record struct Position(int X, int Y)
{
    public static Position Center => new(50, 50);

    public override string ToString() => $"({X}, {Y})";
}
