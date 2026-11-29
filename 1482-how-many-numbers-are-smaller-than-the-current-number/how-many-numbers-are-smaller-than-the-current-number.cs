public class Solution {
    public int[] SmallerNumbersThanCurrent(int[] nums) {
        int[] res = new int[nums.Length];
        for(int i = 0; i < nums.Length;i++){
            int freq = 0;
            for(int j = 0;j<nums.Length;j++){
                if(i!=j){
                  if(nums[j] < nums[i]){
                    freq++;
                  }
                }
            }
            res[i] = freq;
        }

        return res;
    }
}