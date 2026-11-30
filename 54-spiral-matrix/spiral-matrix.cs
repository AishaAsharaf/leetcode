public class Solution {
    public IList<int> SpiralOrder(int[][] matrix) {
        if (matrix.Length == 0)
        return new List<int>();
        int col = matrix[0].Length;
        int row = matrix.Length;
        
        int count = 0;
        int total = row * col;
        List<int> res = new List<int>();

        List<List<int>> quest =  new List<List<int>>();
        
        for(int i =0;i<matrix.Length;i++){
            quest.Add(matrix[i].ToList());
        }

        while(quest.Count > 0 && quest[0].Count > 0){
            
            for(int i = 0;i<quest[0].Count;i++){
                res.Add(quest[0][i]);
                count++;
            }
            quest.RemoveAt(0);
            if (quest.Count == 0 || quest[0].Count == 0)
                break;

            
            int m = quest[0].Count - 1;
            for(int i = 0;i<quest.Count;i++){
                
                res.Add(quest[i][m]);
                quest[i].RemoveAt(m);
                count++;
            }
            
            int n = quest.Count - 1;

            for(int i = quest[n].Count - 1; i >= 0; i--){
                 res.Add(quest[n][i]);
                 quest[n].RemoveAt(i);
                 count++;
            }
            quest.RemoveAt(n);
            if (quest.Count == 0 || quest[0].Count == 0)
                break;


            for(int i = quest.Count - 1;i>=0;i--){
                res.Add(quest[i][0]);
                quest[i].RemoveAt(0);
                count++;
            }

        }

        return res;

    }
}