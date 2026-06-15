namespace TemplateMethodGameAI.Models;

public sealed class Structure
{
    public Structure(string name, int resourceYield)
    {
        Name = name;
        ResourceYield = resourceYield;
    }

    public string Name { get; }
    public int ResourceYield { get; }

    public int Collect() => ResourceYield;
}
