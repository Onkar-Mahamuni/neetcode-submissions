public class Solution {

    public string Encode(IList<string> strs) {
        var sb = new StringBuilder();

        foreach(var str in strs)
            sb.Append($"{str.Length}:{str}");

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        List<string> res = new List<string>();

        int i = 0;
        while(i < s.Length){
            var iCol = s.IndexOf(':', i);
            var len = int.Parse(s[i..iCol]);
            StringBuilder sb = new StringBuilder();

            i = iCol + 1;
            while(i <= iCol + len){
                sb.Append(s[i]);
                i++;
            }

            res.Add(sb.ToString());
        }

        return res;
   }
}
