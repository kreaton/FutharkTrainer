namespace FutharkTrainer.Data;

public static class RuneRows
{
    // The half-lines are from the Old Norwegian rune poem (13th century); the English is a plain paraphrase.
    private static readonly Dictionary<string, (string Norse, string English)> Poem = new()
    {
        ["fé"] = ("Fé vældr frænda róge", "Wealth causes strife between kinsmen"),
        ["úr"] = ("Úr er af illu jarne", "Slag comes from bad iron"),
        ["þurs"] = ("Þurs vældr kvinna kvillu", "The giant brings women sickness"),
        ["óss"] = ("Óss er flæstra færða fǫr", "The river mouth is the way of most journeys"),
        ["reið"] = ("Ræið kveða rossom væsta", "Riding, they say, is worst for the horses"),
        ["kaun"] = ("Kaun er barna bǫlvan", "The sore is the bane of children"),
        ["hagall"] = ("Hagall er kaldastr korna", "Hail is the coldest of grains"),
        ["nauð"] = ("Nauðr gerer næppa koste", "Need leaves little choice"),
        ["íss"] = ("Ís kǫllum brú bræiða", "Ice we call the broad bridge"),
        ["ár"] = ("Ár er gumna góðe", "A good harvest is men's blessing"),
        ["sól"] = ("Sól er landa ljóme", "The sun is the light of the lands"),
        ["týr"] = ("Týr er æinendr ása", "Týr is the one-handed god"),
        ["bjarkan"] = ("Bjarkan er laufgrønstr líma", "Birch has the greenest leaves"),
        ["maðr"] = ("Maðr er moldar auki", "Man is an increase of the dust"),
        ["lǫgr"] = ("Lǫgr er, fællr ór fjalle foss", "Water is where a fall drops from the mountain"),
        ["ýr"] = ("Ýr er vetrgrønstr viða", "Yew is the greenest wood in winter"),
    };

    private static Rune Norse(char glyph, char letter, string name, string meaning, string sounds, string hook) =>
        new(glyph, letter, name, meaning, sounds, hook, Poem[name].Norse, Poem[name].English);

    private static readonly RuneRow Elder = new("elder", "Elder Futhark", "Older", "rune-elder", "c. 150–750",
        "The oldest rune row, 24 runes in three groups of eight called ættir. It was used across the Germanic world, on combs, spearheads, gold bracteates and the first rune stones. The names are reconstructed by linguists, so they carry a star.",
        "BabelStone Runic Elder Futhark",
        [
            new('ᚠ', 'f', "*fehu", "cattle, wealth", "f as in fee", "Two horns raised on one side: cattle, the old measure of wealth."),
            new('ᚢ', 'u', "*ūruz", "aurochs, the wild ox", "u as in rule", "The high shoulders and lowered head of a wild ox."),
            new('ᚦ', 'þ', "*þurisaz", "giant", "th as in thing", "A thorn on a stem. English scribes kept it as the letter þ, thorn."),
            new('ᚨ', 'a', "*ansuz", "a god", "a as in father", "An F whose arms have dropped: the god's cloak in the wind."),
            new('ᚱ', 'r', "*raidō", "ride, journey", "r, rolled", "Almost our R, one leg stepping forward on a journey."),
            new('ᚲ', 'k', "*kaunan", "perhaps a sore, or a torch", "k as in keel", "A small corner, like the angle of a K without its stem."),
            new('ᚷ', 'g', "*gebō", "gift", "g as in gift", "Two sticks crossed: a gift binds two people."),
            new('ᚹ', 'w', "*wunjō", "joy", "w as in win", "A pennant at the top of the mast, flown for joy."),
            new('ᚺ', 'h', "*hagalaz", "hail", "h as in hail", "Our H with its bar knocked aslant by hail."),
            new('ᚾ', 'n', "*naudiz", "need", "n as in need", "Two sticks rubbed together to light the need-fire."),
            new('ᛁ', 'i', "*īsaz", "ice", "i as in machine", "A single icicle."),
            new('ᛃ', 'j', "*jēra", "year, good harvest", "y as in year", "Two halves turning round each other, summer and winter."),
            new('ᛇ', 'ï', "*īhwaz", "yew", "uncertain, near i", "A stem hooked both ways, like a bow stave of yew."),
            new('ᛈ', 'p', "*perþō", "meaning unknown", "p as in port", "A cup lying on its side. One old guess is a dice cup."),
            new('ᛉ', 'z', "*algiz", "perhaps elk", "z, later close to r", "Antlers raised."),
            new('ᛊ', 's', "*sōwilō", "sun", "s as in sun", "A sunbeam breaking in zigzag."),
            new('ᛏ', 't', "*tīwaz", "the god Týr", "t as in Tuesday", "A spear point up, for the god who gave Tuesday its name."),
            new('ᛒ', 'b', "*berkanan", "birch", "b as in birch", "Our B, cut with straight strokes only."),
            new('ᛖ', 'e', "*ehwaz", "horse", "e as in bed", "Looks like M but says e: a horse with a dip in its back."),
            new('ᛗ', 'm', "*mannaz", "man, human", "m as in man", "Two people with their arms across each other's shoulders."),
            new('ᛚ', 'l', "*laguz", "water, lake", "l as in lake", "A wave about to break."),
            new('ᛜ', 'ŋ', "*ingwaz", "the god Ing", "ng as in sing", "A closed diamond for Ing, whose name holds the sound."),
            new('ᛞ', 'd', "*dagaz", "day", "d as in day", "Two triangles tip to tip: dawn and dusk meeting at noon."),
            new('ᛟ', 'o', "*ōþalan", "inherited land", "o as in home", "A plot of land with two paths leading out."),
        ]);

    private static readonly RuneRow LongBranch = new("long", "Younger Futhark, long-branch", "Long-branch", "rune-long", "c. 800–1100",
        "The Viking Age row, cut down to 16 runes just as the language gained new sounds, so most runes stand for several. This long-branch form is the Danish one, seen on the Jelling stones.",
        "BabelStone Runic Long Branch",
        [
            Norse('ᚠ', 'f', "fé", "wealth, cattle", "f, v", "Two horns raised on one side: cattle, the old measure of wealth."),
            Norse('ᚢ', 'u', "úr", "slag, or drizzle", "u, o, y, ø, w", "A bent back under the rain."),
            Norse('ᚦ', 'þ', "þurs", "giant", "th as in thing or this", "A thorn on a stem, the giant's weapon."),
            Norse('ᚬ', 'ą', "óss", "god, or river mouth", "nasal a, later o", "Two slanting strokes right through the stem."),
            Norse('ᚱ', 'r', "reið", "riding", "r", "Almost our R, one leg stepping forward."),
            Norse('ᚴ', 'k', "kaun", "sore, ulcer", "k, g, ng", "A stem with one raised arm. It also does the work of g."),
            Norse('ᚼ', 'h', "hagall", "hail", "h", "A six-pointed hailstone."),
            Norse('ᚾ', 'n', "nauð", "need", "n", "One slanting stroke through the stem, falling to the right."),
            Norse('ᛁ', 'i', "íss", "ice", "i, e, j", "A single icicle."),
            Norse('ᛅ', 'a', "ár", "good year, harvest", "a, æ, e", "Like n, but the stroke through the stem rises to the right."),
            Norse('ᛋ', 's', "sól", "sun", "s", "A sunbeam with one sharp break."),
            Norse('ᛏ', 't', "týr", "the god Týr", "t, d, nd", "A spear point up. It also does the work of d."),
            Norse('ᛒ', 'b', "bjarkan", "birch", "b, p, mb", "Our B, almost unchanged. It also does the work of p."),
            Norse('ᛘ', 'm', "maðr", "man", "m", "A round head on a body: a man, drawn as a ring on a stem."),
            Norse('ᛚ', 'l', "lǫgr", "water", "l", "One stroke falling from the stem, like water off a ledge."),
            Norse('ᛦ', 'ʀ', "ýr", "yew", "a late r, from older z", "Three roots spreading at the foot of the yew."),
        ]);

    private static readonly RuneRow ShortTwig = new("short", "Younger Futhark, short-twig", "Short-twig", "rune-short", "c. 800–1000",
        "The same 16 runes with the branches trimmed to twigs, quicker to cut. Used mostly in Sweden and Norway; the Rök stone is its masterpiece.",
        "BabelStone Runic Short Twig",
        [
            Norse('ᚠ', 'f', "fé", "wealth, cattle", "f, v", "Two horns raised on one side: cattle, the old measure of wealth."),
            Norse('ᚢ', 'u', "úr", "slag, or drizzle", "u, o, y, ø, w", "A bent back under the rain."),
            Norse('ᚦ', 'þ', "þurs", "giant", "th as in thing or this", "A round bow on a stem: the giant's thorn, worn smooth."),
            Norse('ᚭ', 'ą', "óss", "god, or river mouth", "nasal a, later o", "Two twigs falling, on the right side of the stem only."),
            Norse('ᚱ', 'r', "reið", "riding", "r", "Almost our R, one leg stepping forward."),
            Norse('ᚴ', 'k', "kaun", "sore, ulcer", "k, g, ng", "A stem with one raised arm. It also does the work of g."),
            Norse('ᚽ', 'h', "hagall", "hail", "h", "The hailstone worn down to one short bar across the middle."),
            Norse('ᚿ', 'n', "nauð", "need", "n", "Half a stroke, on the right side and falling."),
            Norse('ᛁ', 'i', "íss", "ice", "i, e, j", "A single icicle."),
            Norse('ᛆ', 'a', "ár", "good year, harvest", "a, æ, e", "One twig rising on the right side of the stem."),
            Norse('ᛌ', 's', "sól", "sun", "s", "Only the top half of a stem: the shortest rune of all."),
            Norse('ᛐ', 't', "týr", "the god Týr", "t, d, nd", "Half a spear point, on the left side."),
            Norse('ᛓ', 'b', "bjarkan", "birch", "b, p, mb", "Two twigs rising on the right, all that is left of the bows of B."),
            Norse('ᛙ', 'm', "maðr", "man", "m", "A short bar near the top, like a cross. In h the bar sits in the middle."),
            Norse('ᛚ', 'l', "lǫgr", "water", "l", "A wave about to break."),
            Norse('ᛧ', 'ʀ', "ýr", "yew", "a late r, from older z", "Only the bottom half of a stem: s moved down to the ground."),
        ]);

    private static readonly RuneRow Medieval = new("medieval", "Medieval runes", "Medieval", "rune-medieval", "c. 1100–1500",
        "After the conversion, carvers dotted and split the old runes until there was one for nearly every Latin letter. Merchants in Bergen used them for love notes, prayers and ownership tags, and a Danish law book was written in them.",
        "BabelStone Runic Dotted",
        [
            Norse('ᚠ', 'f', "fé", "wealth, cattle", "f", "Two horns raised on one side: cattle, the old measure of wealth."),
            new('ᚡ', 'v', "dotted fé", "f with a dot", "v", "Take f and add a dot: the voice switches on and f becomes v."),
            Norse('ᚢ', 'u', "úr", "slag, or drizzle", "u, w", "An arch: a bent back under the rain."),
            new('ᚤ', 'y', "dotted úr", "u with a dot", "y as in Danish by", "Take u and add a dot inside: the sound moves forward to y."),
            Norse('ᚦ', 'þ', "þurs", "giant", "th as in thing", "A thorn on a stem, the giant's weapon."),
            new('ᚧ', 'ð', "dotted þurs", "þ with a dot", "th as in this", "Take þ and add a dot: the soft, voiced th."),
            Norse('ᚮ', 'o', "óss", "river mouth", "o", "Two twigs on the left side of the stem."),
            new('ᚯ', 'ø', "crossed óss", "o with its twigs carried across", "ø", "Take o and let the twigs cross the stem, as our ø is an o struck through."),
            Norse('ᚱ', 'r', "reið", "riding", "r", "Almost our R, one leg stepping forward."),
            Norse('ᚴ', 'k', "kaun", "sore, ulcer", "k", "A stem with one raised arm."),
            new('ᚵ', 'g', "dotted kaun", "k with a dot", "g", "Take k and add a dot: k becomes g."),
            Norse('ᚼ', 'h', "hagall", "hail", "h", "A six-pointed hailstone."),
            Norse('ᚿ', 'n', "nauð", "need", "n", "Half a stroke, on the right side and falling."),
            Norse('ᛁ', 'i', "íss", "ice", "i, j", "A single icicle."),
            new('ᛂ', 'e', "dotted íss", "i with a dot", "e", "Take i and add a dot in the middle: i opens to e."),
            Norse('ᛆ', 'a', "ár", "good year, harvest", "a", "Half a stroke, on the left side of the stem."),
            new('ᛅ', 'æ', "crossed ár", "a with its twig carried across", "æ", "Take a and let the twig cross the stem."),
            Norse('ᛋ', 's', "sól", "sun", "s", "A sunbeam with one sharp break."),
            new('ᛍ', 'c', "dotted sól", "short s with a dot", "c, ts", "A short stem ending in a dot, for the c of church Latin."),
            new('ᛎ', 'z', "Latin z", "made for Latin and foreign words", "z, ts", "A short stem standing on a bar, rarely needed."),
            Norse('ᛐ', 't', "týr", "the god Týr", "t", "Half a spear point, on the left side."),
            new('ᛑ', 'd', "dotted týr", "t with a dot", "d", "Take t and add a dot: t becomes d."),
            Norse('ᛒ', 'b', "bjarkan", "birch", "b", "Our B, unchanged."),
            new('ᛔ', 'p', "dotted bjarkan", "b with dots", "p", "Take b and dot its bows: b becomes p."),
            Norse('ᛘ', 'm', "maðr", "man", "m", "A man with both arms raised."),
            Norse('ᛚ', 'l', "lǫgr", "water", "l", "A wave about to break."),
        ]);

    public static readonly IReadOnlyList<RuneRow> All = [Elder, LongBranch, ShortTwig, Medieval];

    public static RuneRow Get(string? id) => All.FirstOrDefault(r => r.Id == id) ?? Elder;
}
