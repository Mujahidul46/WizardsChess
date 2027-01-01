using UnityEngine;
using System.Collections.Generic;

// This class will be responsible for deciding which moves are legal.
public class ChessRules : MonoBehaviour
{
    private ChessBoard chessBoard;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        chessBoard = GetComponent<ChessBoard>();
        
    }

    public Vector2Int? FindPiecePosition(ChessPiece piece)
    {
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if (chessBoard.GetPiece(row, col) == piece)
                {
                    return new Vector2Int(row, col);
                }
            }
        }
        return null;
    }
}
