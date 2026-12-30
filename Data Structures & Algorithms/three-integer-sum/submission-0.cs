public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        var res = new List<List<int>>();
        Array.Sort(nums);

        for(int i = 0; i < nums.Length - 2; i++){
            if(i > 0 && nums[i-1] == nums[i]) continue;
            int left = i + 1, right = nums.Length -1, target = 0 - nums[i];
            while(left < right){
                int sum = nums[left] + nums[right];
                if(sum == target) {
                    res.Add([nums[i], nums[left], nums[right]]);
                    left++;
                    right--;
                    while(left < right && nums[left] == nums[left - 1])
                        left++;
                    while(left < right && nums[right] == nums[right + 1])
                        right--;
                }
                else if(sum < target){
                        left++;
                }
                else{
                        right--;
                }
            }
        }

        return res;
    }
}