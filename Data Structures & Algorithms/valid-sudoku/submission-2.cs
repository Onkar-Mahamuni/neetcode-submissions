public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var setBlock = new HashSet<string>();
        var setRow = new HashSet<string>();
        var setCol = new HashSet<string>();

        for(int i = 0; i < 9; i++){
            for(int j = 0; j < 9; j++){
                if(board[i][j] != '.')
                    if(!setBlock.Add($"{i/3}:{j/3}-{board[i][j]}") 
                    || !setRow.Add($"{j}-{board[i][j]}")
                    || !setCol.Add($"{i}-{board[i][j]}"))
                        return false;
            }
        }

        return true;
    }
}
