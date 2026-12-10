public class Solution {
    public string MergeAlternately(string word1, string word2) {
        StringBuilder res = new StringBuilder("");
        int min = Math.Min(word1.Length,word2.Length);
        int lenOne = word1.Length;
        int lenTwo = word2.Length;

        for(int i = 0 ; i < min ;i++){
            res.Append(word1[i]);
            res.Append(word2[i]);
        }
        if(word1.Length > word2.Length)
        {

            
            for(int i = min ; i < lenOne ; i++ ){
                res.Append(word1[i]);
            }

        }
        else if(word1.Length < word2.Length)
        {

           
            for(int i = min ; i < lenTwo; i++ )
            {
                res.Append(word2[i]);
            }

        }
        return res.ToString();

        
    }
}