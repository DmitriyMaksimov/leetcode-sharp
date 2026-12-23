namespace leetcode_sharp;

// 2262. Total Appeal of A String
// https://leetcode.com/problems/total-appeal-of-a-string
public class S02262
{
    public long AppealSum(string s)
    {
        var last = new int[26];
        var result = 0L;

        for (var i = 0; i < s.Length; ++i)
        {
            last[s[i] - 'a'] = i + 1;
            result += last.Sum();
        }

        return result;
    }
}