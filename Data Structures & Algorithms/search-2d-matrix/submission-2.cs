public class Solution {
    public bool SearchMatrix(int[][] matrix, int target)
    {
        int Left = 0;
        int Right = (matrix.Length * matrix[0].Length) - 1;
        int IndexValue = 0;
        int mid = 0;

        while(Left <= Right)
        {
           mid = Left + (Right - Left) / 2;

           IndexValue = matrix[mid / matrix[0].Length][mid %  matrix[0].Length];

           if(target == IndexValue)
                return true;
           else if(target < IndexValue)
                Right = mid - 1;
           else if(target > IndexValue)
                Left = mid + 1;
        }

        return false;
    }
}
