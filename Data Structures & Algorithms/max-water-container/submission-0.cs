public class Solution {
    public int MaxArea(int[] heights) {
        if(heights.Length < 2) return 0;

        int max = 0, l = 0, r = heights.Length - 1;
        while(l < r){
            int cap = Math.Min(heights[l], heights[r]) * (r - l);
            max = Math.Max(max, cap);

            if(heights[l] < heights[r]){
                l++;
            } 
            else if(heights[l] > heights[r]){
                r--;
            }
            else {
                l++;
                r--;
            }
        }

        return max;
    }
}
