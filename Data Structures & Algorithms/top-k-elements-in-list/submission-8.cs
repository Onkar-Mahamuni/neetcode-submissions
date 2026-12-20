public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var buckets = new List<int>[nums.Length + 1];
        var dict = new Dictionary<int, int>();
        var res = new int[k];

        foreach(var num in nums){
            dict.TryGetValue(num, out var cnt);
            dict[num] = cnt + 1; // As cnt will be 0 by default
        }

        foreach(var (key, val) in dict){
            buckets[val] ??= new List<int>();            
            buckets[val].Add(key);
        }

        int kCount = 0;
        for(int i = nums.Length; i > 0; i--){
            if (buckets[i] is null) continue;

            foreach(var element in buckets[i]){
                res[kCount] =  element;
                kCount++;

                if(kCount == k) return res;
            }
        }

        return res;
    }
}
