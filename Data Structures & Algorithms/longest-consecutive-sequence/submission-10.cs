public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length <= 1) return nums.Length;

        var set = new HashSet<int>();
        foreach(var num in nums) set.Add(num);

        int currCnt = 1, currNum, max = 1;
        foreach(var num in set){ //Iterating the set remove duplicate starting points case
            if(set.Contains(num - 1)) continue;

            currCnt = 1; 
            currNum = num;
            while(set.Contains(currNum + 1)){
                currCnt = currCnt + 1;
                max = Math.Max(currCnt, max);
                currNum++;            
            }
        }

        return max;
    }
}
