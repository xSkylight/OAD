using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public class Archer : Entity.Character
{
    public Archer(string name) : base(name, CharacterClass.Archer)
    {
        Health = 90; Strength = 8; Intelligence = 7; Agility = 17;
        Defense = 7; Mana = 5;
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} wykonuje atak!");
        Console.WriteLine($"Obrażenia: {Agility * 3}");
    }

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa Deszczu Strzał!");
        Console.WriteLine("Przeciwnik zostaje trafiony dziesiątkami strzał!");
    }
}