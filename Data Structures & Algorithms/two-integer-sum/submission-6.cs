public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++){
            var complement = target - nums[i];
            if (dict.TryGetValue(complement, out var index)){
                return new int[] {index, i};
            } else {
                dict[nums[i]] = i;
            }
        }

        return new int[2];
    }
}
