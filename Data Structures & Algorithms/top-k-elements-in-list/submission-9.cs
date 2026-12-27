public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new List<int>[nums.Length + 1];
        var dict = new Dictionary<int, int>();
        var res = new int[k];

        foreach(var num in nums)
            dict[num] = dict.GetValueOrDefault(num) + 1;

        foreach(var (key, val) in dict)
        {
            if(counts[val] is null){
                counts[val] = new List<int>();
            }
            counts[val].Add(key);
        }
        
        int resLen = 0;
        for(int i = nums.Length; resLen < k && i > 0; i--){
            if(counts[i] is not null){
                foreach(var ele in counts[i]){
                    res[resLen] = ele;
                    resLen++;
                }
            }
        }

        return res;
    }
}
