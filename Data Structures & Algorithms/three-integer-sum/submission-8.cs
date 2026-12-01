public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
       List<List<int>> res = new List<List<int>>();
       int l = 0;
       int m = l+1;
       int r = nums.Length -1;
       Array.Sort(nums);
       while(l<=r-2){
          if (l > 0 && nums[l] == nums[l - 1]) {
                l++;
                continue;
            }

          for(int i = l+1;i<nums.Length;i++){
                // Skip duplicate second values
                if (i > l + 1 && nums[i] == nums[i - 1])
                    continue;
                for(int j = i+1;j<nums.Length;j++){
                    // Skip duplicate third values
                    if (j > i + 1 && nums[j] == nums[j - 1])
                        continue;
                    if(nums[l] + nums[i] + nums[j] == 0){
                        List<int> sub = new List<int>(){nums[l] , nums[i] , nums[j]};
                        res.Add(sub);
                    }

                }
          }
          l++;
       }
    
       return res;

    }
}
