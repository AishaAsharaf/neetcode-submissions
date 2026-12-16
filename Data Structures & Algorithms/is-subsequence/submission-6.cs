public class Solution {
    public bool IsSubsequence(string s, string t) {
        int i = 0;

        if(s == "" || (s == "" && t == "")){
            return true;
        }

        for(int j = 0; j < t.Length ; j++)
        {
            if(s[i] == t[j] && i < s.Length){
                i++;
            }
            if(i == s.Length)
            {
                return true;
            }

        }
       
        return false;
    }
}