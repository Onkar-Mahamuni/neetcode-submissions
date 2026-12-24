public class Solution {
    public int SubarraySum(int[] nums, int k) {
        var dict = new Dictionary<int, int>();
        int runningSum = 0, res = 0;

        for(int i = 0; i < nums.Length; i++){
            runningSum += nums[i];
            if(runningSum == k){
                res++;
            }

            var complement = runningSum - k;
            if(dict.TryGetValue(complement, out var cnt)){
                res = res + cnt;
            }    

            dict[runningSum] = dict.GetValueOrDefault(runningSum) + 1;
        }

        return res;
    }
}