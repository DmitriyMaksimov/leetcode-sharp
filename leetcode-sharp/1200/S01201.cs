namespace leetcode_sharp;

// 1201. Ugly Number III
// https://leetcode.com/problems/ugly-number-iii
public class S01201
{
    private const int MaxResult = 2_000_000_000;

    public int NthUglyNumber(int n, int a, int b, int c)
    {
        var left = 0;
        var right = MaxResult;
        var result = 0;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (Count(mid, a, b, c) >= n)
            {
                result = mid;
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
            }
        }

        return result;
    }

    private long Count(long num, long a, long b, long c)
    {
        return num / a + num / b + num / c
               - num / Lcm(a, b)
               - num / Lcm(b, c)
               - num / Lcm(a, c)
               + num / Lcm(a, Lcm(b, c));
    }

    private static long Gcd(long a, long b)
    {
        return a == 0 ? b : Gcd(b % a, a);
    }

    private static long Lcm(long a, long b)
    {
        return a / Gcd(a, b) * b;
    }
}