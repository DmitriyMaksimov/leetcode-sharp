namespace leetcode_sharp;

// 3872. Longest Arithmetic Sequence After Changing At Most One Element
// https://leetcode.com/problems/longest-arithmetic-sequence-after-changing-at-most-one-element
public class S03872
{
    public int LongestArithmetic(int[] nums)
    {
        var n = nums.Length;
        if (n <= 2)
        {
            return n;
        }

        var result = 2;
        var left = Enumerable.Repeat(2, n).ToArray();
        var right = Enumerable.Repeat(2, n).ToArray();


        for (var i = 2; i < n; i++)
        {
            if (nums[i] - nums[i - 1] == nums[i - 1] - nums[i - 2])
            {
                left[i] = left[i - 1] + 1;
            }
        }

        for (var i = n - 3; i >= 0; i--)
        {
            if (nums[i + 2] - nums[i + 1] == nums[i + 1] - nums[i])
            {
                right[i] = right[i + 1] + 1;
            }
        }

        for (var i = 0; i < n; i++)
        {
            result = Math.Max(result, Math.Max(left[i], right[i]));

            if (i == 0)
            {
                result = Math.Max(result, 1 + right[i + 1]);
            }
            else if (i == n - 1)
            {
                result = Math.Max(result, 1 + left[i - 1]);
            }
            else
            {
                result = Math.Max(result, 1 + left[i - 1]);
                result = Math.Max(result, 1 + right[i + 1]);

                var diff = nums[i + 1] - nums[i - 1];

                if (diff % 2 != 0)
                {
                    continue;
                }

                var req = diff / 2;
                var leftLen = 1;
                var rightLen = 1;

                if (i >= 2 && nums[i - 1] - nums[i - 2] == req)
                {
                    leftLen = left[i - 1];
                }

                if (i < n - 2 && nums[i + 2] - nums[i + 1] == req)
                {
                    rightLen = right[i + 1];
                }

                result = Math.Max(result, 1 + leftLen + rightLen);
            }
        }

        return result;
    }
}