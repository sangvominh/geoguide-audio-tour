namespace GeoGuide.Shared;

/// <summary>Cuts a script into sentences, so the app can show which one is being read.</summary>
public static class Sentences
{
    /// <summary>The sentences together are exactly the text; the space after a sentence belongs to it.</summary>
    public static IReadOnlyList<string> Split(string text)
    {
        var sentences = new List<string>();
        var start = 0;
        for (var i = 1; i < text.Length; i++)
        {
            // "Ngô Viết Thụ. Ông" ends a sentence; "10.000", "tr. 5" and "v.v. và" do not.
            if (char.IsWhiteSpace(text[i - 1])
                && !char.IsWhiteSpace(text[i])
                && !char.IsLower(text[i])
                && !char.IsDigit(text[i])
                && EndsSentence(text.AsSpan(start, i - start)))
            {
                sentences.Add(text[start..i]);
                start = i;
            }
        }

        sentences.Add(text[start..]);
        return sentences;
    }

    private static bool EndsSentence(ReadOnlySpan<char> text)
    {
        var end = text.TrimEnd().TrimEnd("\"”’)");
        // A single letter before the dot is an initial, as in "J. Bourard".
        return end.Length > 0
            && (end[^1] is '!' or '?' or '…' || text[^1] == '\n'
                || (end[^1] == '.' && end.Length > 2 && !(char.IsUpper(end[^2]) && !char.IsLetterOrDigit(end[^3]))));
    }
}
