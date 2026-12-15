public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var set = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++){
            if(set.ContainsKey(target-nums[i]))
                return new int[] {set[target-nums[i]], i};
            else 
                if (!set.ContainsKey(nums[i]))
                    set.Add(nums[i], i);
        }

        return new int[] {0, 0};
    }
}
