namespace leetcode_sharp;

// 3738. Longest Non-Decreasing Subarray After Replacing at Most One Element
// https://leetcode.com/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element
public class S03738
{
    public int LongestSubarray(int[] nums)
    {
        var n = nums.Length;
        var left = Enumerable.Repeat(1, n).ToArray();
        var right = Enumerable.Repeat(1, n).ToArray();

        for (var i = 1; i < n; i++)
        {
            if (nums[i - 1] <= nums[i])
            {
                left[i] = left[i - 1] + 1;
            }
        }

        for (var i = n - 2; i >= 0; i--)
        {
            if (nums[i] <= nums[i + 1])
            {
                right[i] = right[i + 1] + 1;
            }
        }

        var result = Math.Min(left.Max() + 1, n);

        for (var i = 1; i < n - 1; i++)
        {
            if (nums[i - 1] <= nums[i + 1])
            {
                result = Math.Max(result, left[i - 1] + 1 + right[i + 1]);
            }
        }

        return result;
    }
}