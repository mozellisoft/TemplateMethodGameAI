using TemplateMethodGameAI.Models;

namespace TemplateMethodGameAI.After;

/// <summary>
/// Classe abstrata que define o Template Method <see cref="Turn"/>.
/// O esqueleto do algoritmo permanece fixo; subclasses customizam etapas específicas.
/// </summary>
public abstract class GameAI
{
    protected readonly List<Structure> BuiltStructures = new();
    protected readonly List<Unit> Scouts = new();
    protected readonly List<Unit> Warriors = new();
    protected int Resources;
    protected readonly GameMap Map = new();

    protected GameAI(int initialResources = 0)
    {
        Resources = initialResources;
    }

    /// <summary>
    /// Método padrão (template): define a ordem das etapas do turno.
    /// Marcado como sealed para impedir que subclasses alterem a estrutura do algoritmo.
    /// </summary>
    public void Turn()
    {
        Console.WriteLine($"--- Turno: {GetRaceName()} ---");
        CollectResources();
        BuildStructures();
        BuildUnits();
        Attack();
    }

    protected abstract string GetRaceName();

    /// <summary>
    /// Hook/etapa com implementação padrão na superclasse.
    /// Subclasses podem sobrescrever (ex.: MonstersAI).
    /// </summary>
    protected virtual void CollectResources()
    {
        foreach (var structure in BuiltStructures)
        {
            Resources += structure.Collect();
        }

        if (BuiltStructures.Count > 0)
        {
            Console.WriteLine($"  [{GetRaceName()}] Coletou recursos. Total: {Resources}.");
        }
    }

    protected abstract void BuildStructures();
    protected abstract void BuildUnits();

    /// <summary>
    /// Segundo template method interno: lógica de ataque compartilhada.
    /// </summary>
    protected void Attack()
    {
        var enemy = Map.ClosestEnemyPosition;

        if (enemy is null)
        {
            SendScouts(Map.Center);
        }
        else
        {
            SendWarriors(enemy.Value);
        }
    }

    protected abstract void SendScouts(Position position);
    protected abstract void SendWarriors(Position position);
}
