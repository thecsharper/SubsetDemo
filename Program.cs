Console.WriteLine(CanPartition([15, 5, 20, 10, 35, 15, 10])); // True
Console.WriteLine(CanPartition([15, 5, 20, 10, 35]));         // False

static bool CanPartition(int[] nums)
{
    // Calculate total sum
    int totalSum = nums.Sum();

    // If total sum is odd, we can't partition into equal sums
    if (totalSum % 2 != 0)
        return false;

    int target = totalSum / 2;
    int n = nums.Length;

    // Create DP table: dp[i,j] represents if sum j is possible using elements up to index i
    bool[,] dp = new bool[n + 1, target + 1];

    // Empty subset can make sum 0
    for (int i = 0; i <= n; i++)
        dp[i, 0] = true;

    // Fill DP table
    for (int i = 1; i <= n; i++)
    {
        for (int j = 1; j <= target; j++)
        {
            if (nums[i - 1] <= j)
                dp[i, j] = dp[i - 1, j] || dp[i - 1, j - nums[i - 1]];
            else
                dp[i, j] = dp[i - 1, j];
        }
    }

    return dp[n, target];
}
