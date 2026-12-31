public class Solution {
    public int MaxArea(int[] heights) {
        int max = 0, l = 0, r = heights.Length - 1;
        while(l < r){
            int h = Math.Min(heights[l], heights[r]);
            int cap = h * (r - l);
            max = Math.Max(max, cap);

            while(l < r && heights[l] <= h) l++; 
            while(l < r && heights[r] <= h) r--; 
        }

        return max;
    }
}