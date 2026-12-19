public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var set = new HashSet<string>();
        
        for(int i = 0; i < 9; i++){
            for(int j = 0; j < 9; j++){
                if(board[i][j] != '.')
                    if(!set.Add($"block-{i/3}:{j/3}-{board[i][j]}") 
                    || !set.Add($"col-{j}-{board[i][j]}")
                    || !set.Add($"row-{i}-{board[i][j]}"))
                        return false;
            }
        }

        return true;
    }
}
