public class Solution {
    public int Trap(int[] height) {
        if(height.Length < 3) return 0;

        int res = 0, lmax = 0, rmax = 0, l = 0, r = height.Length - 1;

        while(l < r){
            // Cover top height case
            if(lmax <= height[l])
            { 
                lmax = height[l];
                l++;
                continue;
            }

            if(rmax <= height[r])
            {
                rmax = height[r];
                r--;
                continue;
            }

            if(lmax < rmax)
            {
                int currRes = Math.Min(lmax, rmax) - height[l];
                if(currRes > 0) res += currRes;
                l++;
                continue;
            }


            int currentRes = Math.Min(lmax, rmax) - height[r];
            if(currentRes > 0) res += currentRes;
            r--;
            continue;
        }

        if(l == r)
        {
            int currentRes = Math.Min(lmax, rmax) - height[r];
            if(currentRes > 0)
                res += currentRes;
        }

        return res;
    }
}
