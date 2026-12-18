namespace leetcode_sharp;

// 3500. Minimum Cost to Divide Array Into Subarrays
// https://leetcode.com/problems/minimum-cost-to-divide-array-into-subarrays
public class S03500
{
    public long MinimumCost(int[] nums, int[] cost, int k)
    {
        var n = nums.Length;
        var prefixNums = new long[n];
        var prefixCosts = new long[n];

        prefixNums[0] = nums[0];

        for (var i = 1; i < n; i++)
        {
            prefixNums[i] = prefixNums[i - 1] + nums[i];
        }

        prefixCosts[0] = cost[0];

        for (var i = 1; i < n; i++)
        {
            prefixCosts[i] = prefixCosts[i - 1] + cost[i];
        }

        var dp = new long?[n, n];

        return Solve(0, 0, k, prefixNums, prefixCosts, dp);
    }

    private static long Solve(int start, int end, int k, long[] prefixNums, long[] prefixCosts, long?[,] dp)
    {
        var n = prefixNums.Length;

        if (end == n)
        {
            if (start == n)
            {
                return 0;
            }

            return long.MaxValue;
        }

        if (dp[start, end].HasValue)
        {
            return dp[start, end]!.Value;
        }

        var currentNumsSum = prefixNums[end];
        var currentCostSum = prefixCosts[n - 1];

        if (start != 0)
        {
            currentNumsSum = prefixNums[end] - prefixNums[start - 1];
            currentCostSum = prefixCosts[n - 1] - prefixCosts[start - 1];
        }

        var currentSubarrayCost = (currentNumsSum + k) * currentCostSum;
        var costIfCutHere = currentSubarrayCost + Solve(end + 1, end + 1, k, prefixNums, prefixCosts, dp);
        var costIfExtend = Solve(start, end + 1, k, prefixNums, prefixCosts, dp);
        
        dp[start, end] = Math.Min(costIfCutHere, costIfExtend);

        return dp[start, end]!.Value;
    }
}