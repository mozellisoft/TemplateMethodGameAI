using TemplateMethodGameAI.Models;

namespace TemplateMethodGameAI.After;

/// <summary>
/// Subclasse que sobrescreve etapas opcionais com implementação vazia ou customizada.
/// </summary>
public sealed class MonstersAI : GameAI
{
    public MonstersAI() : base()
    {
    }

    protected override string GetRaceName() => "Monstros";

    protected override void CollectResources()
    {
        Console.WriteLine("  [Monstros] Não coletam recursos.");
    }

    protected override void BuildStructures()
    {
        Console.WriteLine("  [Monstros] Não constroem estruturas.");
    }

    protected override void BuildUnits()
    {
        Console.WriteLine("  [Monstros] Não constroem unidades.");
    }

    protected override void SendScouts(Position position)
    {
        Console.WriteLine($"  [Monstros] Sem batedores para enviar a {position}.");
    }

    protected override void SendWarriors(Position position)
    {
        Console.WriteLine($"  [Monstros] Sem guerreiros para enviar a {position}.");
    }
}
