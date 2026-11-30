public class Solution {
    public int MinTimeToVisitAllPoints(int[][] points) {
        int n = points.Length - 1;
        int time = 0;
        for(int i = 0;i < n;i++){
           int xdiff = points[i + 1][0] - points[i][0];
           int ydiff = points[i + 1][1] - points[i][1];
           time+= Math.Max(Math.Abs(xdiff) , Math.Abs(ydiff));
        }
        return time;
    }
}