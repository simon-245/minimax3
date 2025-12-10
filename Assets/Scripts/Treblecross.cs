using System;
using System.Collections.Generic;

public static class Treblecross
{
    public const int BoardSize = 5;

    public enum Player
    {
        A = 1,
        B = -1
    }

    public static string EncodeState(Player current, string board)
    {
        return (current == Player.A ? "A" : "B") + ":" + board;
    }

    public static bool IsWin(string board)
    {
        for (int i = 0; i <= BoardSize - 3; i++)
        {
            if (board[i] == 'X' && board[i + 1] == 'X' && board[i + 2] == 'X')
                return true;
        }
        return false;
    }

    public static bool IsFull(string board)
    {
        return !board.Contains(".");
    }

    public static List<int> GetLegalMoves(string board)
    {
        var moves = new List<int>();
        if (IsWin(board) || IsFull(board))
            return moves;

        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == '.')
                moves.Add(i);
        }
        return moves;
    }

    public static string ApplyMove(string board, int index)
    {
        char[] chars = board.ToCharArray();
        chars[index] = 'X';
        return new string(chars);
    }

    public static Player Switch(Player p)
    {
        return (p == Player.A) ? Player.B : Player.A;
    }
}
