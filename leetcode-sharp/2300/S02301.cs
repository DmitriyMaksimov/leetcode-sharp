namespace leetcode_sharp;

// 2301. Match Substring After Replacement
// https://leetcode.com/problems/match-substring-after-replacement
public class S02301
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        var canMap = new bool[128, 128];

        for (var c = 0; c < 128; c++)
        {
            canMap[c, c] = true;
        }

        foreach (var mapping in mappings)
        {
            canMap[mapping[0], mapping[1]] = true;
        }

        var n = s.Length;
        var m = sub.Length;

        for (var i = 0; i <= n - m; i++)
        {
            var j = 0;

            while (j < m && canMap[sub[j], s[i + j]])
            {
                j++;
            }

            if (j == m)
            {
                return true;
            }
        }

        return false;
    }
}