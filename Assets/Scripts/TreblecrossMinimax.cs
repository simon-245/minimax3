using System;
using System.Collections.Generic;

public static class TreblecrossMinimax
{
    private static Dictionary<string, int> cache = new Dictionary<string, int>();

    public static int Minimax(string board, Treblecross.Player currentPlayer)
    {
        string key = Treblecross.EncodeState(currentPlayer, board);
        if (cache.TryGetValue(key, out int cached))
            return cached;

        int value = ComputeMinimax(board, currentPlayer);
        cache[key] = value;
        return value;
    }

    private static int ComputeMinimax(string board, Treblecross.Player currentPlayer)
    {
        if (Treblecross.IsWin(board))
            return -1; // previous player just won → loss for current

        if (Treblecross.IsFull(board))
            return 0;

        var moves = Treblecross.GetLegalMoves(board);
        int bestValue = int.MinValue;

        foreach (int move in moves)
        {
            string newBoard = Treblecross.ApplyMove(board, move);

            if (Treblecross.IsWin(newBoard))
            {
                bestValue = Math.Max(bestValue, 1);
            }
            else
            {
                var nextPlayer = Treblecross.Switch(currentPlayer);
                int opponentValue = Minimax(newBoard, nextPlayer);
                int ourValue = -opponentValue; // zero-sum
                if (ourValue > bestValue)
                    bestValue = ourValue;
            }
        }

        return bestValue;
    }

    // Always from A's perspective (useful for analysis/Graphviz).
    public static int ValueForA(string board, Treblecross.Player currentPlayer)
    {
        int v = Minimax(board, currentPlayer);
        return currentPlayer == Treblecross.Player.A ? v : -v;
    }
}
