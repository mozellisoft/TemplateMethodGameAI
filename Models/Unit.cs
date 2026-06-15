namespace TemplateMethodGameAI.Models;

public enum UnitType
{
    Scout,
    Warrior
}

public sealed class Unit
{
    public Unit(string name, UnitType type)
    {
        Name = name;
        Type = type;
    }

    public string Name { get; }
    public UnitType Type { get; }
}
