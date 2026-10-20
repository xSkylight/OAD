using System;
using CharacterSelect.Application;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Entity;

public abstract class Character
{
    public string Name { get; set; }
    public CharacterClass Class { get; }
    public int Health { get; protected set; }
    public int Strength { get; protected set; }
    public int Intelligence { get; protected set; }
    public int Agility { get; protected set; }
    public int Defense { get; protected set; }
    public int Mana { get; protected set; }

    protected Character(string name, CharacterClass @class)
    {
        Name = string.IsNullOrWhiteSpace(name) ? @class.ToString() : name.Trim();
        Class = @class;
    }

    public virtual void Describe()
    {
        Console.WriteLine($"[{Class}] {Name}");
        Console.WriteLine($"  HP: {Health}");
        Console.WriteLine($"  STR: {Strength}  INT: {Intelligence}  AGI: {Agility}");
        Console.WriteLine($"  DEF: {Defense}  MANA: {Mana}");
    }

    public virtual void Attack()
    {
        Console.WriteLine($"{Name} wykonuje atak!");
        Console.WriteLine($"Obrażenia: {Strength * 3}");
    }

    public virtual void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności specjalnej!");
    }
}