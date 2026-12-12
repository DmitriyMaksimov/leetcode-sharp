namespace leetcode_sharp;

// 3732. Maximum Product of Three Elements After One Replacement
// https://leetcode.com/problems/maximum-product-of-three-elements-after-one-replacement
public class S03732
{
    public long MaxProduct(int[] nums)
    {
        var n = nums.Length;
        Array.Sort(nums);
        var result = (long)nums[n - 1] * nums[n - 2] * 100000L;
        result = Math.Max(result, nums[0] * -100000L * nums[n - 1]);
        result = Math.Max(result, (long)nums[0] * nums[1] * 100000L);
        return result;
    }
}
