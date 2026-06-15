using TemplateMethodGameAI.Models;

namespace TemplateMethodGameAI.After;

public sealed class OrcsAI : GameAI
{
    public OrcsAI(int initialResources = 0) : base(initialResources)
    {
    }

    protected override string GetRaceName() => "Orcs";

    protected override void BuildStructures()
    {
        if (Resources >= 10)
        {
            BuiltStructures.Add(new Structure("Fazenda", 5));
            Console.WriteLine("  [Orcs] Construiu fazenda.");
        }

        if (Resources >= 25)
        {
            BuiltStructures.Add(new Structure("Quartel", 0));
            Console.WriteLine("  [Orcs] Construiu quartel.");
        }

        if (Resources >= 50)
        {
            BuiltStructures.Add(new Structure("Fortaleza", 0));
            Console.WriteLine("  [Orcs] Construiu fortaleza.");
        }
    }

    protected override void BuildUnits()
    {
        if (Resources < 15)
        {
            return;
        }

        if (Scouts.Count == 0)
        {
            Scouts.Add(new Unit("Peão batedor", UnitType.Scout));
            Resources -= 15;
            Console.WriteLine("  [Orcs] Treinou peão batedor.");
        }
        else
        {
            Warriors.Add(new Unit("Bruto", UnitType.Warrior));
            Resources -= 20;
            Console.WriteLine("  [Orcs] Treinou bruto guerreiro.");
        }
    }

    protected override void SendScouts(Position position)
    {
        if (Scouts.Count > 0)
        {
            Console.WriteLine($"  [Orcs] Enviou {Scouts.Count} batedor(es) para {position}.");
        }
    }

    protected override void SendWarriors(Position position)
    {
        if (Warriors.Count > 5)
        {
            Console.WriteLine($"  [Orcs] Enviou {Warriors.Count} guerreiros para {position}.");
        }
        else
        {
            Console.WriteLine("  [Orcs] Guerreiros insuficientes para atacar.");
        }
    }
}
