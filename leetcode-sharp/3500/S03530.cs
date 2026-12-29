using System.Numerics;

namespace leetcode_sharp;

// 3530. Maximum Profit from Valid Topological Order in DAG
// https://leetcode.com/problems/maximum-profit-from-valid-topological-order-in-dag
public class S03530
{
    public int MaxProfit(int n, int[][] edges, int[] score)
    {
        var need = new int[n];

        foreach (var e in edges)
        {
            var i = e[0];
            var j = e[1];
            need[j] |= (1 << i);
        }

        var dp = Enumerable.Repeat(-1, 1 << n).ToArray();
        dp[0] = 0;

        for (var mask = 0; mask < (1 << n); ++mask)
        {
            if (dp[mask] == -1)
            {
                continue;
            }

            var pos = BitOperations.PopCount((uint)mask) + 1;

            for (var i = 0; i < n; ++i)
            {
                if (((mask >> i) & 1) == 0 && (mask & need[i]) == need[i])
                {
                    var mask2 = mask | (1 << i);

                    dp[mask2] = Math.Max(dp[mask2], dp[mask] + score[i] * pos);
                }
            }
        }

        return dp[(1 << n) - 1];
    }
}