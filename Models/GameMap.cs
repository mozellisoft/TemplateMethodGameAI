namespace TemplateMethodGameAI.Models;

public sealed class GameMap
{
    public Position Center { get; } = Position.Center;
    public Position? ClosestEnemyPosition { get; set; }
}
