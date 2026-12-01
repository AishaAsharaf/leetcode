public class Solution {
    public int MaxProfit(int[] prices) {
        int max = 0;
        int j = 1;
        int i = 0;
        int n= prices.Length;
        while(j!=n){
            int diff = 0;
            if(prices[i] < prices[j]){
              diff = prices[j] - prices[i];
              max = Math.Max(max,diff);
            }else{
                i = j;
            }
            j++;

        }
        return max;
    }
}