public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var seen = new Dictionary<int, int>();
        var counts = new List<int>[nums.Length + 1];
        var res = new int[k];

        foreach(var num in nums)
            if(seen.TryGetValue(num, out var count))
                seen[num] = count + 1;
            else
                seen[num] = 1;

        foreach(var (key, val) in seen){
            if(counts[val] is null)
                counts[val] = new List<int>();

            counts[val].Add(key);
        }
        
        int index = 0;
        for(int i = nums.Length; i > 0; i--)
            if(counts[i] is not null){
                foreach(var digt in counts[i]){
                    res[index] = digt;
                    index++;

                    if(index == k) return res;
                }
            }
        
        return res;
    }
}
