using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static string LongestVowelSubsequenceAsJson(List<string> words)
{
    if (words == null || words.Count == 0)
        return JsonSerializer.Serialize(new List<object>());

    var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
    var result = new List<object>();

    foreach (var word in words)
    {
        string longestSequence = "";
        string currentSequence = "";

        foreach (char c in word)
        {
            if (vowels.Contains(c))
            {
                currentSequence += c;
            }
            else
            {
                if (currentSequence.Length > longestSequence.Length)
                {
                    longestSequence = currentSequence;
                }
                currentSequence = "";
            }
        }

        if (currentSequence.Length > longestSequence.Length)
        {
            longestSequence = currentSequence;
        }

        result.Add(new
        {
            word = word,
            sequence = longestSequence,
            length = longestSequence.Length
        });
    }

    return JsonSerializer.Serialize(result);
}