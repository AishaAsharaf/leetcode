public class Solution {
    public int LongestMountain(int[] arr) {
        
        if(arr.Length < 3)return 0;
        int max = 0;

        

        for(int i = 1; i < arr.Length -1 ; i++){
           int l = 0;
           int r = 0;
           if(arr[i] > arr[i-1] && arr[i]>arr[i+1])
           {
            l = i;
            r = i;
           }else{
            continue;
           }

           while(l > 0 && arr[l]>arr[l-1])
           {
              l--;
           }

            while(r < arr.Length -1 && arr[r]>arr[r+1])
           {
              r++;
           }
           max = Math.Max(max, r-l+1);
           
        }
        return max;
    }
}