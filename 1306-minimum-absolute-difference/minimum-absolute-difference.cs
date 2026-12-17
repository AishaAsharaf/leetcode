public class Solution {
    public IList<IList<int>> MinimumAbsDifference(int[] arr) {
       IList<IList<int>> list = new List<IList<int>>();
       Array.Sort(arr);
       int min = arr[arr.Length - 1] - arr[0];
       
       for(int i = 1; i < arr.Length;i++){
          List<int> sub = new List<int>();
          if(arr[i] - arr[i-1] < min){
             list.Clear();
             sub.Add(arr[i-1]);
             sub.Add(arr[i]);
             list.Add(sub);
             min = arr[i] - arr[i-1];
          }
          else if(arr[i] - arr[i-1] == min)
          {
              sub.Add(arr[i-1]);
              sub.Add(arr[i]);
              list.Add(sub);
          }

       }
       return list;
    }
}