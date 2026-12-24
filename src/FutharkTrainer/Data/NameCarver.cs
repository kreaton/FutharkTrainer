namespace FutharkTrainer.Data;

/// <summary>Spells modern names in runes: a sound-by-sound approximation, not a translation.</summary>
public static class NameCarver
{
    public sealed record Step(string From, string Runes, string Letters);

    // Longest first: letter pairs that were one sound.
    private static readonly string[] Pairs = ["th", "ng", "ck", "ch", "ph", "qu", "aa"];

    public static IReadOnlyList<Step> Carve(RuneRow row, string name)
    {
        var text = name.ToLowerInvariant();
        var steps = new List<Step>();
        for (var i = 0; i < text.Length;)
        {
            if (char.IsWhiteSpace(text[i]) || text[i] == '-')
            {
                if (steps.Count > 0 && steps[^1].From != " ") steps.Add(new(" ", "᛫", " "));
                i++;
                continue;
            }

            var from = Pairs.FirstOrDefault(p => string.CompareOrdinal(text, i, p, 0, p.Length) == 0) ?? text[i].ToString();
            i += from.Length;
            var letters = Spell(row, from);
            if (letters.Length == 0) continue;

            // Carvers seldom doubled a letter within a word.
            if (steps.Count > 0 && steps[^1].Letters == letters)
            {
                steps[^1] = steps[^1] with { From = steps[^1].From + from };
                continue;
            }
            steps.Add(new(from, row.ToRunes(letters), letters));
        }
        if (steps.Count > 0 && steps[^1].From == " ") steps.RemoveAt(steps.Count - 1);
        return steps;
    }

    private static string Spell(RuneRow row, string from)
    {
        var sound = from switch
        {
            "th" => "þ",
            "ng" => row.ByLetter('ŋ') is not null ? "ŋ" : "ng",
            "ck" or "ch" or "q" => "k",
            "ph" => "f",
            "qu" => "kv",
            "aa" => "å",
            "x" => "ks",
            "é" or "è" or "ê" or "ë" => "e",
            "á" or "à" or "â" or "ã" => "a",
            "í" or "ì" or "î" => "i",
            "ó" or "ò" or "ô" or "õ" => "o",
            "ú" or "ù" or "û" => "u",
            "ý" => "y",
            "ä" => "æ",
            "ö" or "œ" => "ø",
            "ü" => "y",
            "ç" => "s",
            "ñ" => "n",
            "ß" => "s",
            "c" => "k",
            _ => from,
        };
        return string.Concat(sound.Select(c => Fit(row, c)));
    }

    /// <summary>Uses the letter if the row has a rune for it, and otherwise its nearest neighbour.</summary>
    private static string Fit(RuneRow row, char c)
    {
        if (row.ByLetter(c) is not null) return c.ToString();
        var near = c switch
        {
            'v' => "wuf", 'w' => "vu", 'j' => "i", 'y' => "ui", 'å' => row.Id == "medieval" ? "o" : "a",
            'æ' => row.Id == "elder" ? "e" : "a", 'ø' => "ou", 'o' => "u", 'e' => "i",
            'g' => "k", 'd' => "t", 'p' => "b", 'z' => "s", 'ð' => "þ",
            _ => "",
        };
        foreach (var n in near)
            if (row.ByLetter(n) is not null) return n.ToString();
        return "";
    }
}
