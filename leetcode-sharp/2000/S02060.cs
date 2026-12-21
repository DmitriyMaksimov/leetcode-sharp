namespace leetcode_sharp;

// 2060. Check if an Original String Exists Given Two Encoded Strings
// https://leetcode.com/problems/check-if-an-original-string-exists-given-two-encoded-strings
public class S02060
{
    private const int MaxLength = 40;
    private const int MaxDifference = 1000;
    private const int DifferenceOffset = MaxDifference;
    private const int DifferenceRange = MaxDifference * 2 + 1;
    private readonly bool[,,] _visited = new bool[MaxLength + 1, MaxLength + 1, DifferenceRange];

    public bool PossiblyEquals(string s1, string s2)
    {
        return _possiblyEquals(s1, s2);
    }

    private bool _possiblyEquals(string s1, string s2, int i = 0, int j = 0, int diff = 0)
    {
        if (i == s1.Length && j == s2.Length)
        {
            return diff == 0;
        }

        var diffIndex = DifferenceOffset + diff;

        if (_visited[i, j, diffIndex])
        {
            return false;
        }

        _visited[i, j, diffIndex] = true;

        if (i < s1.Length && char.IsDigit(s1[i]))
        {
            return ProcessDigits(s1, ref i, -1);
        }

        if (j < s2.Length && char.IsDigit(s2[j]))
        {
            return ProcessDigits(s2, ref j, 1);
        }

        if (diff > 0)
        {
            return i < s1.Length && _possiblyEquals(s1, s2, i + 1, j, diff - 1);
        }

        if (diff < 0)
        {
            return j < s2.Length && _possiblyEquals(s1, s2, i, j + 1, diff + 1);
        }

        return i < s1.Length && j < s2.Length && s1[i] == s2[j] && _possiblyEquals(s1, s2, i + 1, j + 1, diff);

        bool ProcessDigits(string s, ref int p, int sign)
        {
            var value = 0;

            while (p < s.Length && char.IsDigit(s[p]))
            {
                value = value * 10 + (s[p++] - '0');

                if (_possiblyEquals(s1, s2, i, j, diff + value * sign))
                {
                    return true;
                }
            }

            return false;
        }
    }
}