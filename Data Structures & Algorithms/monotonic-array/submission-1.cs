public class Solution {
    public bool IsMonotonic(int[] nums) {
        int j = 0;
        int incre = 0;
        int decre = 0;
        int[] arr = new int[nums.Length];
        for(int i = 1;i<nums.Length;i++){
           if(nums[i] > nums[j]){
             incre = 1;
             j++;
           }else if(nums[j] > nums[i]){
             decre = 1;
             j++;
           }else{
            j++;
           }
        }
        if(incre == 0 || decre == 0)return true;
        return false;
    }
}