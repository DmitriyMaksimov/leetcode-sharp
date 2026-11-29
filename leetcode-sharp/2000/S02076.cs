namespace leetcode_sharp;

// 2076. Process Restricted Friend Requests
// https://leetcode.com/problems/process-restricted-friend-requests
public class S02076
{
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests)
    {
        var resLength = restrictions.Length;
        var reqLength = requests.Length;
        var result = new bool[reqLength];
        var parent = Enumerable.Range(0, n).ToArray();

        for (var i = 0; i < reqLength; i++)
        {
            var firstParent = FindParent(parent, requests[i][0]);
            var secondParent = FindParent(parent, requests[i][1]);

            if (firstParent == secondParent)
            {
                result[i] = true;
                continue;
            }

            var flag = true;

            for (var j = 0; j < resLength; j++)
            {
                var firstRestriction = FindParent(parent, restrictions[j][0]);
                var secondRestriction = FindParent(parent, restrictions[j][1]);

                if ((firstRestriction == firstParent && secondRestriction == secondParent) || (firstRestriction == secondParent && secondRestriction == firstParent))
                {
                    flag = false;
                    break;
                }
            }

            if (flag)
            {
                result[i] = true;
                parent[firstParent] = secondParent;
            }
        }

        return result;
    }

    private static int FindParent(int[] parent, int index)
    {
        while (true)
        {
            if (parent[index] == index)
            {
                return index;
            }

            index = parent[index];
        }
    }
}