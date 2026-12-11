namespace leetcode_sharp;

// 3983. Subsequence After One Replacement
// https://leetcode.com/problems/subsequence-after-one-replacement
public class S03983
{
    public bool CanMakeSubsequence(string s, string t)
    {
        var i = 0;
        var j = 0;
        var n = s.Length;
        foreach (var c in t)
        {
            j = Math.Max(j + (j < n && c == s[j] ? 1 : 0), i + 1);
            i += (i < n && c == s[i] ? 1 : 0);
        }

        return j >= n;
    }
}