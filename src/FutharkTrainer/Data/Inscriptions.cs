namespace FutharkTrainer.Data;

/// <summary>
/// Words and lines to read and carve, as scholarly transliterations: one letter per rune.
/// "Spelling evened out" marks lines whose surviving runes are irregular or partly lost.
/// </summary>
public static class Inscriptions
{
    private static readonly string[] E = ["elder"], L = ["long"], S = ["short"], Y = ["long", "short"], M = ["medieval"];

    public static readonly IReadOnlyList<Inscription> All =
    [
        // Elder Futhark: words
        new(E, "alu", "ale, or a charm word", "On many gold bracteates and the Elgesem stone"),
        new(E, "laukaz", "leek, a plant of good luck", "Gold bracteates, 5th–6th century"),
        new(E, "laþu", "invitation", "Gold bracteates, 5th–6th century"),
        new(E, "auja", "good luck", "Skodborg bracteate, Jutland"),
        new(E, "ota", "terror, fear", "Gold bracteates"),
        new(E, "harja", "Harja, a name or “warrior”", "The Vimose comb, Funen, c. 160: the oldest certain runes"),
        new(E, "wagnijo", "Wagnijo, a smith's or owner's name", "Spearheads from Illerup and Vimose, c. 200"),
        new(E, "swarta", "the black one", "Shield mount from Illerup, c. 200"),
        new(E, "raunijaz", "the tester", "Spearhead from Øvre Stabu, Norway, c. 180"),
        new(E, "runoz", "runes", "The Järsberg stone, Sweden, and others"),
        new(E, "horna", "horn", "The golden horn of Gallehus, c. 400"),
        new(E, "ek", "I", "The golden horn of Gallehus, c. 400"),
        new(E, "fehu", "cattle, wealth", "Rune name, reconstructed"),
        new(E, "gebo", "gift", "Rune name, reconstructed"),
        new(E, "dagaz", "day", "Rune name, reconstructed"),
        new(E, "mannaz", "man", "Rune name, reconstructed"),
        new(E, "perþo", "meaning unknown", "Rune name, reconstructed"),
        new(E, "iŋwaz", "the god Ing", "Rune name, reconstructed"),
        new(E, "ïhwaz", "yew", "Rune name, reconstructed"),
        // Elder Futhark: lines
        new(E, "ek hlewagastiz holtijaz horna tawido", "I, Hlewagastiz of Holt, made the horn", "The golden horn of Gallehus, southern Jutland, c. 400"),
        new(E, "niþijo tawide", "Nithijo made this", "Shield grip from Illerup, Jutland, c. 200"),
        new(E, "gibu auja", "I give luck", "Bracteate from Køge, Zealand, 5th–6th century"),
        new(E, "runo faihido", "I painted the rune", "The Einang stone, Norway, 4th century"),
        new(E, "ek wiwaz after woduride", "I, Wiwaz, after Woduridaz", "The Tune stone, Norway, c. 400"),

        // Younger Futhark: words in either form
        new(Y, "kunukʀ", "king (konungr)", "The Jelling stones"),
        new(Y, "stain", "stone (steinn)", "On hundreds of rune stones"),
        new(Y, "runaʀ", "runes (rúnar)", "On hundreds of rune stones"),
        new(Y, "raisþi", "raised (reisti)", "On hundreds of rune stones"),
        new(Y, "faþur", "father (fǫður)", "On hundreds of rune stones"),
        new(Y, "bruþur", "brother (bróður)", "On hundreds of rune stones"),
        new(Y, "muþur", "mother (móður)", "The larger Jelling stone"),
        new(Y, "sun", "son (sun)", "On hundreds of rune stones"),
        new(Y, "kuþ", "god (guð)", "Christian rune stones, 11th century"),
        new(Y, "kubl", "monument (kumbl)", "Danish rune stones, 10th century"),
        new(Y, "þur", "Thor (Þórr)", "The Glavendrup stone and others"),
        new(Y, "haraltr", "Harald", "The larger Jelling stone"),
        new(Y, "aft", "in memory of (eptir)", "On many rune stones"),
        new(Y, "halfr", "half (hálfr)", "Practice word"),
        // Long-branch: lines
        new(L, "haraltr kunukʀ baþ kaurua kubl þausi", "King Harald ordered these monuments made", "The larger Jelling stone, Jutland, c. 965"),
        new(L, "aft kurm faþur sin", "in memory of Gorm, his father", "The larger Jelling stone, Jutland, c. 965"),
        new(L, "auk aft þąurui muþur sina", "and in memory of Thyra, his mother", "The larger Jelling stone, Jutland, c. 965"),
        new(L, "ias sąʀ uan tanmaurk ala auk nuruiak", "who won all Denmark for himself, and Norway", "The larger Jelling stone, Jutland, c. 965"),
        new(L, "þur uiki þasi runaʀ", "may Thor hallow these runes", "The Glavendrup stone, Funen, c. 900"),
        // Short-twig: lines
        new(S, "aft uamuþ stąnta runaʀ þaʀ", "in memory of Vámóðr stand these runes", "The Rök stone, Östergötland, c. 800"),
        new(S, "in uarin faþi faþiʀ", "and Varinn, the father, coloured them", "The Rök stone, Östergötland, c. 800"),
        new(S, "aft faikiąn sunu", "in memory of the son marked for death", "The Rök stone, Östergötland, c. 800"),

        // Medieval: words
        new(M, "maria", "Mary", "Common on church objects and amulets"),
        new(M, "kirkia", "church (kirkja)", "Practice word"),
        new(M, "bergen", "Bergen, where some 600 rune sticks were dug up", "Practice word"),
        new(M, "drøm", "dream", "Codex Runicus, Scania, c. 1300"),
        new(M, "ærlik", "fine, honourable", "Codex Runicus, Scania, c. 1300"),
        new(M, "silki", "silk", "Codex Runicus, Scania, c. 1300"),
        new(M, "pæl", "costly cloth", "Codex Runicus, Scania, c. 1300"),
        new(M, "gyþa", "Gyða, a woman's name", "Rune stick from Bryggen, Bergen"),
        new(M, "við", "with", "Practice word"),
        new(M, "lucia", "Saint Lucy", "Practice word"),
        new(M, "zakarias", "Zechariah", "Practice word"),
        new(M, "havn", "harbour", "Practice word"),
        new(M, "fiskr", "fish", "Practice word"),
        // Medieval: lines
        new(M, "ost min kis mik", "my love, kiss me", "Rune stick from Bryggen, Bergen"),
        new(M, "mun þu mik man ek þik", "remember me, I remember you", "Rune stick from Bryggen, Bergen; spelling evened out"),
        new(M, "gyþa sægir at þu gak hæim", "Gyða says you are to go home", "Rune stick from Bryggen, Bergen; spelling evened out"),
        new(M, "ave maria gracia plena", "hail Mary, full of grace", "Church bells and amulets across Scandinavia; spelling evened out"),
        new(M, "ecce crucem domini", "behold the cross of the Lord", "A common protective formula; spelling evened out"),
        new(M, "amor vincit omnia", "love conquers all", "Virgil, on a rune stick from Bryggen; spelling evened out"),
        new(M, "drømdæ mik æn drøm i nat", "I dreamt a dream last night", "Codex Runicus, Scania, c. 1300: the oldest Nordic song with music"),
        new(M, "um silki ok ærlik pæl", "of silk and costly cloth", "Codex Runicus, Scania, c. 1300"),
    ];

    public static IEnumerable<Inscription> For(RuneRow row) => All.Where(i => i.Rows.Contains(row.Id));
}
