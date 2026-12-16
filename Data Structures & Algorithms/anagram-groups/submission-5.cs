public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dict = new Dictionary<string, List<string>>();
        var lst = new List<List<string>>();

        for (int i = 0; i < strs.Length; i++){
            string str = strs[i];
            int[] counts = new int[26];

            for(int j = 0; j < str.Length; j++){
                int count = str[j] - 'a';
                counts[count]++;
            }

            var key = string.Join(",", counts);

            if (dict.ContainsKey(key)){
                dict[key].Add(str);  
            } else {
                dict.Add(key, new List<string>() { str });
            }
        }

        foreach (var v in dict.Values)
            lst.Add(v);

        return lst;
    }
}
