namespace FutharkTrainer.Data;

public enum QuestionKind { Meet, NameTheRune, FindTheRune }

public sealed record Question(QuestionKind Kind, Rune Rune, IReadOnlyList<Rune> Choices);

/// <summary>
/// Decides what comes next in Learn. Runes are met in the order of the row, a few at a time, and each gains or
/// loses strength with every answer. A rune is learned at <see cref="Learned"/>.
/// </summary>
public sealed class Lesson(RuneRow row, Dictionary<string, int> strength, Random rng)
{
    public const int Learned = 4;
    private const int FirstBatch = 3, ReadyForMore = 2;

    private Rune? _last;

    public int Strength(Rune rune) => strength.GetValueOrDefault(rune.Letter.ToString(), -1);
    public bool IsMet(Rune rune) => Strength(rune) >= 0;
    public bool IsLearned(Rune rune) => Strength(rune) >= Learned;
    public int LearnedCount => row.Runes.Count(IsLearned);

    public Question Next()
    {
        var met = row.Runes.Where(IsMet).ToList();
        var unmet = row.Runes.FirstOrDefault(r => !IsMet(r));
        if (unmet is not null && (met.Count < FirstBatch || met.All(r => Strength(r) >= ReadyForMore)))
            return new(QuestionKind.Meet, unmet, []);

        // Weak runes come up most often, and never the same one twice in a row.
        var pool = met.Where(r => r != _last).ToList();
        var rune = PickWeighted(pool);
        _last = rune;

        // Wrong answers come from runes already met, topped up from the rest of the row.
        var others = met.Where(r => r != rune).OrderBy(_ => rng.Next())
            .Concat(row.Runes.Where(r => !IsMet(r)).OrderBy(_ => rng.Next()))
            .Take(3);
        var choices = others.Append(rune).OrderBy(_ => rng.Next()).ToList();
        return new(rng.Next(2) == 0 ? QuestionKind.NameTheRune : QuestionKind.FindTheRune, rune, choices);
    }

    private Rune PickWeighted(List<Rune> pool)
    {
        int Weight(Rune r) => (Learned + 1 - Strength(r)) * (Learned + 1 - Strength(r));
        var roll = rng.Next(pool.Sum(Weight));
        foreach (var r in pool)
        {
            roll -= Weight(r);
            if (roll < 0) return r;
        }
        return pool[^1];
    }

    public void Meet(Rune rune) => strength.TryAdd(rune.Letter.ToString(), 0);

    public void Answer(Rune rune, bool right) =>
        strength[rune.Letter.ToString()] = Math.Clamp(Strength(rune) + (right ? 1 : -1), 0, Learned);
}
