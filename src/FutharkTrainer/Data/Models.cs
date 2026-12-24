namespace FutharkTrainer.Data;

/// <summary>One rune. <paramref name="Letter"/> is its transliteration, unique within a row.</summary>
public sealed record Rune(char Glyph, char Letter, string Name, string Meaning, string Sounds, string Hook, string Poem = "", string PoemEnglish = "");

/// <summary>A rune row (futhark): its runes in their traditional order, and the web font that draws them.</summary>
public sealed record RuneRow(string Id, string Name, string ShortName, string CssClass, string Era, string Description, string FontName, IReadOnlyList<Rune> Runes)
{
    public Rune? ByLetter(char letter) => Runes.FirstOrDefault(r => r.Letter == letter);

    /// <summary>Turns a transliteration into runes. Word spaces become the ᛫ divider.</summary>
    public string ToRunes(string transliteration) =>
        string.Concat(transliteration.Select(c => c == ' ' ? '᛫' : ByLetter(c)?.Glyph ?? c));
}

/// <summary>A word or an inscription, stored as its transliteration.</summary>
public sealed record Inscription(string[] Rows, string Text, string English, string Source)
{
    public bool IsPhrase => Text.Contains(' ');
}
