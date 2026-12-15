namespace Dsa.HashMaps;

// Problem: Two Sum (LeetCode 1) | Easy
// Approach: store each number's index in a dictionary; look up target - current.
// Time: O(n) | Space: O(n)
public static class TwoSum
{
    public static int[] Solve(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];
            if (seen.TryGetValue(need, out int j)) return new[] { j, i };
            seen[nums[i]] = i;
        }
        return Array.Empty<int>();
    }
}