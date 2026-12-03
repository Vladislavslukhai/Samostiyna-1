public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        var result = new System.Text.StringBuilder();
        bool startOfWord = true;

        foreach (char c in phrase)
        {
            if (c == '-' || char.IsWhiteSpace(c))
            {
                startOfWord = true;
            }
            else if (char.IsLetter(c))
            {
                if (startOfWord)
                {
                    result.Append(char.ToUpperInvariant(c));
                    startOfWord = false;
                }
            }
        }

        return result.ToString();
    }
}