public class Solution {
    public int CharacterReplacement(string s, int k) {
        Dictionary<char,int> dict = new Dictionary<char,int>();
        int l = 0;
        int res = 0;
        int maxFreq = 0;
        for(int r  = 0; r < s.Length; r++){
            if(dict.ContainsKey(s[r])){
                dict[s[r]]++;
            }else{
                dict[s[r]] = 1;
            }
            maxFreq = Math.Max(dict[s[r]], maxFreq);

            while((r - l + 1) - maxFreq > k ){
                dict[s[l]]--;
                l++;
            }

            res = Math.Max(res,r-l+1);
        }

        return res;
    }
}
