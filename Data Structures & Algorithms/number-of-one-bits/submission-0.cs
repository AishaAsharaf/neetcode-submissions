public class Solution {
    public int HammingWeight(uint n) {
        uint rem = 0;
        uint num = n;
        int res = 0;
        uint qoutient = n;
        while(qoutient>0){
            rem = num % 2;
            qoutient  = qoutient / 2;
            num = qoutient;
            if(rem == 1)res++;
        }
        return res;
    }
}
