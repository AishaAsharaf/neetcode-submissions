public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        List<int> list = new List<int>();
        int left = 0;
        int minLen = int.MaxValue;
        int sum = 0;
        for(int i = 0;i<nums.Length;i++){
           sum = sum + nums[i];
          
           while(sum >= target){
              minLen = Math.Min(minLen, i-left+1);
              sum = sum - nums[left];
              left++;
           }

           
        }
        return minLen == int.MaxValue ? 0 : minLen;
    }
}