public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++){
            if (dict.TryGetValue(target - nums[i], out var index))
                return new int[] {index, i};

            dict[nums[i]] = i;
        }

        throw new InvalidOperationException("No solution");
    }
}
