public class Solution {
    public int SingleNumber(int[] nums) {
        Dictionary<int,int> dict = new Dictionary<int,int>();
        HashSet<int> set = new HashSet<int>();
        for(int i = 0;i<nums.Length;i++){
            if(dict.ContainsKey(nums[i])){
                dict[nums[i]] = 1;
                set.Remove(nums[i]);
            }else
            {
            dict[nums[i]] = 0;
            set.Add(nums[i]);
            }
        }
        int[] array = set.ToArray();
        return array[0];
    }
}
