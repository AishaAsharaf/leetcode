public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
        int j = 0;

        if(m + n == 1 && n==1){
            Array.Copy(nums2, nums1, nums2.Length);
            return;
        }else if(m + n == 1 && m==1){
            return;
        }

        int[] res = new int[m+n];

        for(int i = 0; i < m+n ; i++){
           if(i >= m){
             nums1[i] = nums2[j];
             j++;
           }
        }
        
        Array.Sort(nums1);

       
    }
}