public class Solution {
    public int SubarraySum(int[] nums, int k) {
        var dict = new Dictionary<int, int>() {[0] = 1};
        int res = 0, currSum = 0;

        foreach(var num in nums){
            currSum += num;
            res += dict.GetValueOrDefault(currSum - k);
            dict[currSum] = dict.GetValueOrDefault(currSum) + 1; 
        }

        return res;     
    }
}