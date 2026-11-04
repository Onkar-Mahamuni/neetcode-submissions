public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        if (strs.Length == 0 || strs[0].Length == 0)
            return "";

        StringBuilder opt = new StringBuilder();

        for(int i = 0; i < strs[0].Length; i++){
            char curr = strs[0][i];

            for(int j = 0; j < strs.Length; j++){
                if(strs[j].Length <= i || strs[j][i] != curr) 
                    return opt.ToString();
            }

            opt.Append(curr);
        }

        return opt.ToString();
    }
}