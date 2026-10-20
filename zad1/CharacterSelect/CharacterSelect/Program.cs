using CharacterSelect.Application.Factory;
using CharacterSelect.Domain.Entity;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect
{
    public static class Program
    {
        public static void Main()
        {
            Console.Title = "Character Select";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== WYBÓR POSTACI ===");
                Console.WriteLine("1) Wojownik");
                Console.WriteLine("2) Mag");
                Console.WriteLine("3) Łotrzyk");
                Console.WriteLine("4) Paladyn");
                Console.WriteLine("5) Łucznik");
                Console.WriteLine("6) Nekromanta");
                Console.WriteLine("0) Wyjście");
                Console.Write("Wybierz klasę [0-6]: ");

                var input = Console.ReadLine();
                if (input == "0") break;

                if (!int.TryParse(input, out var choice) || choice < 1 || choice > 6)
                {
                    Pause("Niepoprawny wybór. Naciśnij Enter…");
                    continue;
                }

                var cls = (CharacterClass)choice;

                Console.Write("Podaj imię postaci (Enter = domyślne): ");
                var name = Console.ReadLine();

                var character = CharacterFactory.Create(cls, name);

                Console.Clear();
                Console.WriteLine(">>> Utworzono postać!");
                character.Describe();

                ActionMenu(character);

                Console.WriteLine("\nChcesz utworzyć kolejną postać? (t/n): ");
                var again = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (again != "t" && again != "tak") break;
            }

            Console.WriteLine("\nDzięki za grę! Do zobaczenia 👋");
        }

        private static void ActionMenu(Character character)
        {
            while (true)
            {
                Console.WriteLine("\n1. Atak");
                Console.WriteLine("2. Umiejętność specjalna");
                Console.WriteLine("3. Powrót");
                Console.Write("Wybór: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine();
                        character.Attack();
                        break;
                    case "2":
                        Console.WriteLine();
                        character.UseSpecial();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Niepoprawny wybór.");
                        break;
                }
            }
        }

        private static void Pause(string msg)
        {
            Console.WriteLine(msg);
            Console.ReadLine();
        }
    }
}