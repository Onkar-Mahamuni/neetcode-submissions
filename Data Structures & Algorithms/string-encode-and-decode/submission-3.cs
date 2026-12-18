public class Solution {

    public string Encode(IList<string> strs) {
        var encodedList = new StringBuilder();

        foreach(var str in strs){            
            encodedList.Append($"{str.Length}:{str}");
        }

        return encodedList.ToString();
    }

    public List<string> Decode(string s) {
        var words = new List<string>();
        StringBuilder str = new StringBuilder();

        while(s.Length > 0){
            int index = s.IndexOf(':');
            int cnt = int.Parse(s.Substring(0, index));
            s = s.Remove(0, index + 1);
            string word = s.Substring(0, cnt);
            words.Add(word);
            s = s.Remove(0, cnt);
        }

        return words;
   }
}
