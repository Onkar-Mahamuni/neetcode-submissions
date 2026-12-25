public class Solution {
    public bool CheckSubarraySum(int[] nums, int k) {
        if(nums.Length < 2) return false;

        var dict = new Dictionary<int, int>() {[0] = -1};
        int currSum = 0;

        for (int i = 0; i < nums.Length; i++){
            currSum = currSum + nums[i];
            int rem = currSum % k;

            if(dict.TryGetValue(rem, out var index)){
                if(i - index >= 2) return true;
            } else {
                dict[rem] = i;
            }
        }

        return false;
    }
}