public class Solution {
    public int Trap(int[] height) {
        if(height.Length < 3) return 0;

        int[] rightMax = new int[height.Length];
        int res = 0;

        int lastRightMax = 0;
        for(int i = height.Length - 1; i >= 0; i--){
            lastRightMax = Math.Max(lastRightMax, height[i]);
            rightMax[i] = lastRightMax;
        }

        int leftMaxHeight = height[0];
        for(int i = 1; i < height.Length; i++){
            leftMaxHeight = Math.Max(leftMaxHeight, height[i]);
            res = res += Math.Min(leftMaxHeight, rightMax[i]) - height[i];
        }

        return res;
    }
}
