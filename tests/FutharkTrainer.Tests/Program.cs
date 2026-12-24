using FutharkTrainer.Data;

var failed = 0;
var checks = 0;
void Check(bool ok, string what)
{
    checks++;
    if (ok) return;
    failed++;
    Console.WriteLine("FAIL " + what);
}

// Rows
Check(RuneRows.Get("elder").Runes.Count == 24, "elder has 24 runes");
Check(RuneRows.Get("long").Runes.Count == 16, "long-branch has 16 runes");
Check(RuneRows.Get("short").Runes.Count == 16, "short-twig has 16 runes");
Check(RuneRows.Get("long").Runes.Select(r => r.Letter).SequenceEqual(RuneRows.Get("short").Runes.Select(r => r.Letter)), "both younger forms have the same order");
Check(RuneRows.Get("nonsense").Id == "elder", "an unknown row falls back to elder");
foreach (var row in RuneRows.All)
{
    Check(row.Runes.Select(r => r.Letter).Distinct().Count() == row.Runes.Count, $"{row.Id}: letters are unique");
    Check(row.Runes.Select(r => r.Glyph).Distinct().Count() == row.Runes.Count, $"{row.Id}: glyphs are unique");
    Check(row.Runes.All(r => r.Glyph is >= '\u16A0' and <= '\u16F0'), $"{row.Id}: glyphs are in the Runic block");
    Check(Inscriptions.For(row).Any(i => i.IsPhrase) && Inscriptions.For(row).Any(i => !i.IsPhrase), $"{row.Id}: has words and lines");
    foreach (var i in Inscriptions.For(row))
        Check(i.Text.All(c => c == ' ' || row.ByLetter(c) is not null), $"{row.Id}: every letter of \"{i.Text}\" has a rune");
    var used = Inscriptions.For(row).SelectMany(i => i.Text).ToHashSet();
    foreach (var r in row.Runes) Check(used.Contains(r.Letter), $"{row.Id}: {r.Letter} occurs in a word");
}
Check(RuneRows.Get("elder").ToRunes("alu ek") == "ᚨᛚᚢ᛫ᛖᚲ", "transliteration to runes");

// Lessons: a perfect pupil learns every row; a pupil who guesses never breaks it.
foreach (var row in RuneRows.All)
{
    foreach (var skill in new[] { 1.0, 0.25 })
    {
        var rng = new Random(7);
        var lesson = new Lesson(row, [], rng);
        Rune? last = null;
        var steps = 0;
        for (; steps < 5000 && lesson.LearnedCount < row.Runes.Count; steps++)
        {
            var q = lesson.Next();
            if (q.Kind == QuestionKind.Meet) { lesson.Meet(q.Rune); continue; }
            if (q.Choices.Count != 4 || q.Choices.Distinct().Count() != 4 || !q.Choices.Contains(q.Rune)) Check(false, $"{row.Id}: four different choices with the answer among them");
            if (q.Rune == last) Check(false, $"{row.Id}: the same rune twice in a row");
            last = q.Rune;
            lesson.Answer(q.Rune, rng.NextDouble() < skill);
        }
        if (skill == 1.0) Check(lesson.LearnedCount == row.Runes.Count, $"{row.Id}: a perfect pupil finishes (took {steps} steps)");
    }
}

// Names
string Carve(string row, string name) => string.Concat(NameCarver.Carve(RuneRows.Get(row), name).Select(s => s.Letters));
Check(Carve("long", "Gorm") == "kurm", "Gorm in long-branch is kurm, as at Jelling");
Check(Carve("elder", "Thor") == "þor", "th becomes þ");
Check(Carve("elder", "Inga") == "iŋa", "ng becomes ŋ in elder");
Check(Carve("long", "Inga") == "ika" || Carve("long", "Inga") == "inka", "ng without its own rune");
Check(Carve("medieval", "Anna") == "ana", "doubled letters are cut once");
Check(Carve("medieval", " Per  Hansen 7!") == "per hansen", "spaces and digits");
Check(Carve("medieval", "") == "", "an empty name");
foreach (var row in RuneRows.All)
    foreach (var c in "abcdefghijklmnopqrstuvwxyzæøåäöüéðþ")
        Check(Carve(row.Id, c.ToString()).Length > 0, $"{row.Id}: '{c}' can be carved");

Console.WriteLine($"{checks - failed} of {checks} checks passed");
return failed;
