using System.Globalization;

namespace TimeReporting.UI;

public static class ConsoleHelpers
{
    public static string Prompt(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? "";
    }

    public static string ReadRequired(string label)
    {
        while (true)
        {
            var s = Prompt(label).Trim();
            if (!string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Pole jest wymagane.");
        }
    }

    public static string? ReadOptional(string label)
    {
        var s = Prompt(label).Trim();
        return string.IsNullOrWhiteSpace(s) ? null : s;
    }

    public static int ReadInt(string label, int min, int max)
    {
        while (true)
        {
            var s = Prompt(label).Trim();
            if (int.TryParse(s, out var v) && v >= min && v <= max)
                return v;

            Console.WriteLine($"Podaj liczbę całkowitą w zakresie {min}..{max}.");
        }
    }

    public static string ReadDateIso(string label)
    {
        while (true)
        {
            var s = Prompt(label).Trim();
            if (TryParseDateIso(s, out var iso)) return iso;
            Console.WriteLine("Zły format daty. Użyj YYYY-MM-DD (np. 2026-01-19).");
        }
    }

    public static bool TryParseDateIso(string input, out string iso)
    {
        iso = "";
        if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dt))
            return false;

        iso = dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return true;
    }

    public static bool ReadYesNo(string label, bool defaultValue)
    {
        while (true)
        {
            var s = Prompt(label).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            if (s == "t" || s == "tak" || s == "y" || s == "yes") return true;
            if (s == "n" || s == "nie" || s == "no") return false;
            Console.WriteLine("Wpisz: t/n (lub ENTER).");
        }
    }

    public static string? ReadOptionalEdit(string label, string? current)
    {
        var s = Prompt(label).Trim();
        if (string.IsNullOrWhiteSpace(s)) return current;
        if (s == "-") return null;
        return s;
    }

    public static void PrintTable(string[] headers, List<string[]> rows)
    {
        if (headers.Length == 0) return;

        int cols = headers.Length;
        int[] widths = new int[cols];

        for (int i = 0; i < cols; i++)
            widths[i] = headers[i].Length;

        foreach (var row in rows)
        {
            for (int i = 0; i < cols; i++)
            {
                var cell = (row.Length > i ? row[i] : "") ?? "";
                if (cell.Length > widths[i]) widths[i] = cell.Length;
            }
        }

        string FormatRow(string[] row)
        {
            var parts = new string[cols];
            for (int i = 0; i < cols; i++)
            {
                var cell = (row.Length > i ? row[i] : "") ?? "";
                parts[i] = cell.PadRight(widths[i]);
            }
            return string.Join(" | ", parts);
        }

        Console.WriteLine(FormatRow(headers));
        Console.WriteLine(string.Join("-+-", widths.Select(w => new string('-', w))));

        foreach (var row in rows)
            Console.WriteLine(FormatRow(row));
    }

    public static int? PickId(string title, List<(int Id, string Label)> items)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Brak danych.");
            return null;
        }

        Console.WriteLine("\n" + title);
        foreach (var it in items)
            Console.WriteLine($"{it.Id}) {it.Label}");
        Console.WriteLine("0) Anuluj");

        int choice = ReadInt("Wybierz ID: ", 0, int.MaxValue);
        if (choice == 0) return null;

        if (items.Any(x => x.Id == choice))
            return choice;

        Console.WriteLine("Nie ma takiego ID.");
        return null;
    }
}
