using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal static class Program
{
    private const string Header = "Nick;Czas;Punkty;Status;Opis";

    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string inputPath = Path.GetFullPath("ranking_raw.txt");
        string outputPath = Path.GetFullPath("ranking_clean.txt");

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"Nie znaleziono pliku wejściowego lub nie ma do niego dostępu: {inputPath}");
                return 1;
            }

            string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
            var cleanLines = new List<string> { Header };

            // Zaczynamy od indeksu 1, ponieważ pierwsza linia to nagłówek.
            for (int index = 1; index < lines.Length; index++)
            {
                if (string.IsNullOrWhiteSpace(lines[index]))
                    continue;

                string[] fields = lines[index].Split(';');
                if (fields.Length != 5)
                {
                    Console.Error.WriteLine($"Pominięto wiersz {index + 1}: oczekiwano 5 pól, znaleziono {fields.Length}.");
                    continue;
                }

                if (!int.TryParse(fields[2], out _))
                    fields[2] = "0";

                string time = fields[1].Trim();
                string status = fields[3].Trim();
                if (status == "HACKER" || time == "00:00:01" || time == "0:00:01")
                    continue;

                cleanLines.Add(string.Join(";", fields));
            }

            File.WriteAllLines(outputPath, cleanLines, new UTF8Encoding(false));

            if (cleanLines.Count == 1)
                Console.Error.WriteLine("Brak wyników do zapisania. Utworzono plik z samym nagłówkiem.");

            foreach (string line in File.ReadAllLines(outputPath, Encoding.UTF8))
                Console.WriteLine(line);

            return 0;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"Błąd odczytu lub zapisu rankingu: {exception.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine($"Brak uprawnień do odczytu lub zapisu rankingu: {exception.Message}");
            return 1;
        }
    }
}
