public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

        var dict = new Dictionary<char, int>();

        for (int i = 0; i < t.Length; i++){
            dict[t[i]] = dict.GetValueOrDefault(t[i]) + 1;
            dict[s[i]] = dict.GetValueOrDefault(s[i]) - 1;
        }

        foreach (var (k, v) in dict)
            if(v != 0)
                return false;
        
        return true;
    }
}
