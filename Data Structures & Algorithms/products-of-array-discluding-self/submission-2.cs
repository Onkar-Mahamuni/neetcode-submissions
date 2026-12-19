public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        if(nums.Length < 2) return nums;

        var rightProd = new int[nums.Length];
        var leftProd = new int[nums.Length];
        var res = new int[nums.Length];

        leftProd[0] = nums[0];
        for(int i = 1; i < nums.Length; i++){
            leftProd[i] = leftProd[i-1] * nums[i];
        }

        rightProd[nums.Length - 1] = nums[nums.Length - 1];
        for(int i = nums.Length - 2; i >= 0; i--){
            rightProd[i] = rightProd[i+1] * nums[i];
        }

        res[0] = rightProd[1];
        for(int i = 1; i < nums.Length - 1; i++){
            res[i] = leftProd[i - 1] * rightProd[i + 1];
        }
        res[nums.Length - 1] = leftProd[nums.Length - 2];

        return res;        
    }
}
