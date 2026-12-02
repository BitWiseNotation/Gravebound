using System.Collections.Generic;

public static class RuneAlphabet
{
    static readonly string[] Runes =
    {
        "ᚨ", "ᛒ", "ᚲ", "ᛞ", "ᛖ", "ᚠ", "ᚷ", "ᚺ", "ᛁ", "ᛃ", "ᚲ", "ᛚ", "ᛗ",
        "ᚾ", "ᛟ", "ᛈ", "ᚲ", "ᚱ", "ᛊ", "ᛏ", "ᚢ", "ᚡ", "ᚹ", "ᚲᛊ", "ᛁ", "ᛉ"
    };

    public static int Count
    {
        get { return Runes.Length; }
    }

    public static string RuneAt(int index)
    {
        return Runes[index];
    }

    public static string ToRune(char c)
    {
        char upper = char.ToUpperInvariant(c);
        if (upper < 'A' || upper > 'Z') return null;
        return Runes[upper - 'A'];
    }

    public static List<string> ToRuneList(string word)
    {
        List<string> list = new List<string>();
        foreach (char c in word)
        {
            string rune = ToRune(c);
            if (rune != null) list.Add(rune);
        }
        return list;
    }
}