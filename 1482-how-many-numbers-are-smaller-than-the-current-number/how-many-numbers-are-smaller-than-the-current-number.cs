public class Solution {
    public int[] SmallerNumbersThanCurrent(int[] nums) {

        Dictionary<int,int> dict = new Dictionary<int,int>();

        int[] temp = nums.ToArray();
        Array.Sort(temp);

        for(int i = 0; i<temp.Length;i++){
            if(!dict.ContainsKey(temp[i])){
                dict[temp[i]] = i;
            }
        }

         for(int i = 0; i<nums.Length;i++){
            if(dict.ContainsKey(nums[i])){
                temp[i] = dict[nums[i]];
            }
        }
        
        return temp;
    }
}