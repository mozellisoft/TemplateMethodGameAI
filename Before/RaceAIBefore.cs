using TemplateMethodGameAI.Models;

namespace TemplateMethodGameAI.Before;

/// <summary>
/// Versão ANTES da refatoração: cada raça duplica o esqueleto do turno.
/// Mudanças no fluxo exigem alterar várias classes (code smell: Duplicate Code).
/// </summary>
public sealed class OrcsAIBefore
{
    private readonly List<Structure> _builtStructures = new();
    private readonly List<Unit> _scouts = new();
    private readonly List<Unit> _warriors = new();
    private int _resources = 30;
    private readonly GameMap _map = new();

    public void Turn()
    {
        CollectResources();
        BuildStructures();
        BuildUnits();
        Attack();
    }

    private void CollectResources()
    {
        foreach (var structure in _builtStructures)
        {
            _resources += structure.Collect();
        }
    }

    private void BuildStructures()
    {
        if (_resources >= 10)
        {
            _builtStructures.Add(new Structure("Fazenda", 5));
            Console.WriteLine("  [Orcs] Construiu fazenda.");
        }

        if (_resources >= 25)
        {
            _builtStructures.Add(new Structure("Quartel", 0));
            Console.WriteLine("  [Orcs] Construiu quartel.");
        }

        if (_resources >= 50)
        {
            _builtStructures.Add(new Structure("Fortaleza", 0));
            Console.WriteLine("  [Orcs] Construiu fortaleza.");
        }
    }

    private void BuildUnits()
    {
        if (_resources < 15)
        {
            return;
        }

        if (_scouts.Count == 0)
        {
            _scouts.Add(new Unit("Peão batedor", UnitType.Scout));
            _resources -= 15;
            Console.WriteLine("  [Orcs] Treinou peão batedor.");
        }
        else
        {
            _warriors.Add(new Unit("Bruto", UnitType.Warrior));
            _resources -= 20;
            Console.WriteLine("  [Orcs] Treinou bruto guerreiro.");
        }
    }

    private void Attack()
    {
        var enemy = _map.ClosestEnemyPosition;

        if (enemy is null)
        {
            SendScouts(_map.Center);
        }
        else
        {
            SendWarriors(enemy.Value);
        }
    }

    private void SendScouts(Position position)
    {
        if (_scouts.Count > 0)
        {
            Console.WriteLine($"  [Orcs] Enviou {_scouts.Count} batedor(es) para {position}.");
        }
    }

    private void SendWarriors(Position position)
    {
        if (_warriors.Count > 5)
        {
            Console.WriteLine($"  [Orcs] Enviou {_warriors.Count} guerreiros para {position}.");
        }
        else
        {
            Console.WriteLine("  [Orcs] Guerreiros insuficientes para atacar.");
        }
    }
}

public sealed class MonstersAIBefore
{
    private readonly List<Structure> _builtStructures = new();
    private readonly List<Unit> _scouts = new();
    private readonly List<Unit> _warriors = new();
    private int _resources;
    private readonly GameMap _map = new();

    public void Turn()
    {
        CollectResources();
        BuildStructures();
        BuildUnits();
        Attack();
    }

    private void CollectResources()
    {
        // Monstros não coletam recursos — etapa vazia, mas o esqueleto continua duplicado.
        Console.WriteLine("  [Monstros] Não coletam recursos.");
    }

    private void BuildStructures()
    {
        Console.WriteLine("  [Monstros] Não constroem estruturas.");
    }

    private void BuildUnits()
    {
        Console.WriteLine("  [Monstros] Não constroem unidades.");
    }

    private void Attack()
    {
        var enemy = _map.ClosestEnemyPosition;

        if (enemy is null)
        {
            SendScouts(_map.Center);
        }
        else
        {
            SendWarriors(enemy.Value);
        }
    }

    private void SendScouts(Position position)
    {
        Console.WriteLine($"  [Monstros] Sem batedores para enviar a {position}.");
    }

    private void SendWarriors(Position position)
    {
        Console.WriteLine($"  [Monstros] Sem guerreiros para enviar a {position}.");
    }
}
