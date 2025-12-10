using System.Collections.Generic;
using UnityEngine;

public static class TreblecrossAI
{
    // Finds a soft AI move: sometimes random
    public static int FindBestMoveSoft(string board, float randomChance = 0.3f)
    {
        List<int> legalMoves = GetLegalMoves(board);
        if (legalMoves.Count == 0) return -1;

        if (Random.value < randomChance)
        {
            // Make a random move
            int index = Random.Range(0, legalMoves.Count);
            return legalMoves[index];
        }
        else
        {
            // Choose optimal move via minimax
            return FindOptimalMove(board);
        }
    }

    public static List<int> GetLegalMoves(string board)
    {
        List<int> moves = new List<int>();
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == '.')
                moves.Add(i);
        }
        return moves;
    }

    // Placeholder: your existing minimax or perfect-move logic
    public static int FindOptimalMove(string board)
    {
        // For demo, just pick first empty cell (replace with real minimax)
        List<int> legal = GetLegalMoves(board);
        if (legal.Count == 0) return -1;
        return legal[0];
    }
}
