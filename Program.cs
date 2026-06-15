using TemplateMethodGameAI.After;
using TemplateMethodGameAI.Before;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("========================================");
Console.WriteLine("  Padrão Template Method - Prog IV");
Console.WriteLine("  Refatoração: GameAI (Refactoring.Guru)");
Console.WriteLine("========================================\n");

Console.WriteLine(">>> ANTES da refatoração (código duplicado)\n");

var orcsBefore = new OrcsAIBefore();
orcsBefore.Turn();
Console.WriteLine();

var monstersBefore = new MonstersAIBefore();
monstersBefore.Turn();

Console.WriteLine("\n>>> DEPOIS da refatoração (Template Method)\n");

GameAI[] races =
[
    new OrcsAI(initialResources: 30),
    new MonstersAI()
];

foreach (var race in races)
{
    race.Turn();
    Console.WriteLine();
}

Console.WriteLine("Polimorfismo: mesmo método Turn(), comportamentos diferentes.");
Console.WriteLine("Referência: https://refactoring.guru/pt-br/design-patterns/template-method");
