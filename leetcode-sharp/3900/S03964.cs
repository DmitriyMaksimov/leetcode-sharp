namespace leetcode_sharp;

// 3964. Minimum Lights to Illuminate a Road
// https://leetcode.com/problems/minimum-lights-to-illuminate-a-road
public class S03964
{
    public int MinLights(int[] lights)
    {
        var n = lights.Length;
        var diff = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (lights[i] <= 0)
            {
                continue;
            }

            var left = Math.Max(0, i - lights[i]);
            var right = Math.Min(n - 1, i + lights[i]);

            diff[left] += 1;

            if (right + 1 < n)
            {
                diff[right + 1] -= 1;
            }
        }

        for (var i = 1; i < n; i++)
        {
            diff[i] += diff[i - 1];
        }

        var result = 0;

        for (var i = 0; i < n; i++)
        {
            if (lights[i] != 0 || diff[i] != 0)
            {
                continue;
            }

            result++;

            diff[i] = 1;

            if (i + 1 < n)
            {
                diff[i + 1] = 1;
            }

            if (i + 2 < n)
            {
                diff[i + 2] = 1;
            }
        }

        return result;
    }
}