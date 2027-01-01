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

    public bool IsSquareOccupied(int row, int col)
    {
        ChessPiece piece = chessBoard.GetPiece(row, col);
        if (piece == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public List<Vector2Int> GetPawnMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if (piece == null)
        {
            return moves;
        }

        if (piece.pieceType != ChessPieceType.Pawn)
        {
            return moves;
        }

        Vector2Int? currentPosition = FindPiecePosition(piece); // e.g. (3,4)
        if (!currentPosition.HasValue)
        {
            return moves;
        }
        bool isWhitePawn = piece.isWhite;

        // white pawns go up the board, row number decreases
        // black pawns go down the board, row number increases
        if (isWhitePawn)
        {
            // it can move current position -1 row
            if (!IsSquareOccupied(currentPosition.Value.x - 1, currentPosition.Value.y))
            {
                moves.Add(new Vector2Int(currentPosition.Value.x - 1, currentPosition.Value.y));
            }
        }
        else
        {
            // it can move current position +1 row
            if (!IsSquareOccupied(currentPosition.Value.x + 1, currentPosition.Value.y))
            {
                moves.Add(new Vector2Int(currentPosition.Value.x + 1, currentPosition.Value.y));
            }
        }

        return moves;
    }
}
