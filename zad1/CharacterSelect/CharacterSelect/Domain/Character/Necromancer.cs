using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public class Necromancer : Entity.Character
{
    public Necromancer(string name) : base(name, CharacterClass.Necromancer)
    {
        Health = 80; Strength = 4; Intelligence = 16; Agility = 7;
        Defense = 5; Mana = 18;
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} wykonuje atak!");
        Console.WriteLine($"Obrażenia: {Intelligence * 3}");
    }

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} przyzywa Armię Szkieletów!");
        Console.WriteLine("Umarli powstają z ziemi i atakują przeciwnika!");
    }
}