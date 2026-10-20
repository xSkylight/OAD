using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public class Paladin : Entity.Character
{
    public Paladin(string name) : base(name, CharacterClass.Paladin)
    {
        Health = 120; Strength = 14; Intelligence = 6; Agility = 6;
        Defense = 16; Mana = 8;
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} wykonuje atak!");
        Console.WriteLine($"Obrażenia: {Strength * 3}");
    }

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa Świętego Młota!");
        Console.WriteLine("Przeciwnik zostaje oślepiony boskim światłem!");
    }
}