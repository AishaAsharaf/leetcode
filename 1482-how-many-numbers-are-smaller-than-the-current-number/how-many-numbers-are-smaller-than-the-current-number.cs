public class Solution {
    public int[] SmallerNumbersThanCurrent(int[] nums) {
       
       int[] temp = new int[101];

       for(int i =0;i<nums.Length;i++){
          temp[nums[i]]++;
       }

       for(int i =0;i<nums.Length;i++){
          int sum = 0;
          int val = nums[i];
          for(int j =0;j<val;j++){
              sum = sum + temp[j];
          
          }
          nums[i] =  sum;
       }

       return nums;
    }
}