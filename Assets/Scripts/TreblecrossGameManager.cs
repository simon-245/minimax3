using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TreblecrossGameManager : MonoBehaviour
{
    [Header("UI References")]
    public Button[] cellButtons;           // 5 board buttons, assign in Inspector
    public TextMeshProUGUI statusText;     // assign in Inspector

    [Header("AI Settings")]
    [Range(0f, 1f)]
    public float aiRandomMoveChance = 0.3f; // 0 = perfect AI, 1 = fully random

    private string board = ".....";
    private bool gameOver = false;
    private bool isHumanTurn = true;

    private void Start()
    {
        SetupButtons();
        UpdateUI();

        // Randomly decide who starts
        isHumanTurn = Random.value > 0.5f;
        if (!isHumanTurn)
        {
            statusText.text = "AI starts!";
            Invoke(nameof(AITurn), 0.5f);
        }
        else
        {
            statusText.text = "Your turn!";
        }
    }

    private void SetupButtons()
    {
        for (int i = 0; i < cellButtons.Length; i++)
        {
            int index = i; // capture correct index
            cellButtons[i].onClick.AddListener(() => OnHumanClick(index));
        }
    }

    private void OnHumanClick(int index)
    {
        if (gameOver) return;
        if (!isHumanTurn) return;
        if (board[index] != '.') return;

        // Human move
        board = Treblecross.ApplyMove(board, index);
        CheckGameStateAfterMove(isHuman: true);

        if (!gameOver)
        {
            // AI turn
            isHumanTurn = false;
            Invoke(nameof(AITurn), 0.3f);
        }
    }

    private void AITurn()
    {
        if (gameOver) return;

        int move = TreblecrossAI.FindBestMoveSoft(board, aiRandomMoveChance);
        if (move < 0) return;

        board = Treblecross.ApplyMove(board, move);
        CheckGameStateAfterMove(isHuman: false);

        if (!gameOver)
        {
            isHumanTurn = true;
            statusText.text = "Your turn";
        }
    }

    private void CheckGameStateAfterMove(bool isHuman)
    {
        UpdateUI();

        if (Treblecross.IsWin(board))
        {
            gameOver = true;
            statusText.text = isHuman ? "You win!" : "AI wins!";
            SetButtonsInteractable(false);
        }
        else if (Treblecross.IsFull(board))
        {
            gameOver = true;
            statusText.text = "Draw!";
            SetButtonsInteractable(false);
        }
    }

    private void UpdateUI()
    {
        for (int i = 0; i < cellButtons.Length; i++)
        {
            char c = board[i];
            var label = cellButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = (c == '.') ? "." : "X";
            }
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        foreach (var btn in cellButtons)
        {
            btn.interactable = interactable;
        }
    }
}
