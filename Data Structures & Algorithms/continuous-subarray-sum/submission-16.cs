public class Solution {
    public bool CheckSubarraySum(int[] nums, int k) {
        if(nums.Length < 2) return false;

        var dict = new Dictionary<int, int>();
        int currSum = 0;

        for (int i = 0; i < nums.Length; i++){
            currSum = currSum + nums[i];
            if(i > 0 && nums[i] == 0 && nums[i - 1] == 0) return true;
            int rem = currSum % k;
            if(rem == 0) return true;

            if(dict.TryGetValue(rem, out var index)){
                if(i - index >= 2) return true;
            }
            else
                dict[rem] = i;
        }

        return false;
    }
}