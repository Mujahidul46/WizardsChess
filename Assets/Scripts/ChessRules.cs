using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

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
        List<Vector2Int> legalMoves = new List<Vector2Int>();

        if (piece == null)
        {
            return legalMoves;
        }

        if (piece.pieceType != ChessPieceType.Pawn)
        {
            return legalMoves;
        }

        Vector2Int? currentPosition = FindPiecePosition(piece); // e.g. (3,4)
        if (!currentPosition.HasValue)
        {
            return legalMoves;
        }

        int pieceRow = currentPosition.Value.x;
        int pieceCol = currentPosition.Value.y;
        bool isWhitePawn = piece.isWhite;
        int direction = isWhitePawn ? -1 : 1;
        int startingRow = isWhitePawn ? 6 : 1;

        // Board boundary check: If pawn on row 0 (white) or row 7 (black), no legal moves. Should be promoted.
        if ((pieceRow == 0 && isWhitePawn) || (pieceRow == 7 && !isWhitePawn))
        {
            return legalMoves;
        }

        // Move 1 square
        if (!IsSquareOccupied(pieceRow + direction, pieceCol))
        {
            legalMoves.Add(new Vector2Int(pieceRow + direction, pieceCol));
        }

        // Move 2 squares
        if (pieceRow == startingRow && piece.hasMoved == false)
        {
            // if pawn has nothing in square in front and nothing in square 2 squares in front
            if (!IsSquareOccupied(pieceRow + direction, pieceCol) && !IsSquareOccupied(pieceRow + (direction * 2), pieceCol))
            {
                legalMoves.Add(new Vector2Int(pieceRow + (direction * 2), pieceCol));
            }
        }

        // Add diagonal
        // if square occupied in row-1, col+1, add that coord to legal moves
        if (pieceCol != 7 && IsSquareOccupied(pieceRow + direction, pieceCol + 1))
        {
            ChessPiece pieceDiagonallyInFront = chessBoard.GetPiece(pieceRow + direction, pieceCol + 1);
            bool isPieceDiagonallyInFrontWhite = pieceDiagonallyInFront.isWhite;
            // only add to legalMoves if the piece on that diagonal square is enemy
            if (isWhitePawn != isPieceDiagonallyInFrontWhite)
            {
                legalMoves.Add(new Vector2Int(pieceRow + direction, pieceCol + 1));

            }
        }

        // if square occupied in row-1, col-1, add that coord to legal moves
        if (pieceCol != 0 && IsSquareOccupied(pieceRow + direction, pieceCol - 1))
        {
            ChessPiece pieceDiagonallyInFront = chessBoard.GetPiece(pieceRow + direction, pieceCol - 1);
            bool isPieceDiagonallyInFrontWhite = pieceDiagonallyInFront.isWhite;
            // only add to legalMoves if the piece on that diagonal square is enemy
            if (isWhitePawn != isPieceDiagonallyInFrontWhite)
            {
                legalMoves.Add(new Vector2Int(pieceRow + direction, pieceCol - 1));
            }
        }

        // En passant - START
        // if a pawn moves 2 squares directly next to opposition pawn, then for that turn and that turn ONLY, the opposing pawn can capture it diagonally
        ChessPiece pawnThatMovedTwoSquares = chessBoard.GetLastMovedPawnTwoSquares();
        Vector2Int? lastMovedPawnStartPos = chessBoard.LastMovedPawnStartPos();
        Vector2Int? lastMovedPawnEndPos = chessBoard.LastMovedPawnEndPos();
        if (pawnThatMovedTwoSquares != null &&
            lastMovedPawnStartPos.HasValue &&
            lastMovedPawnEndPos.HasValue
            )
        {
            if (lastMovedPawnEndPos.Value.y != 7) // board edge, no need to check adjactent square outside board
            {
                if ((chessBoard.GetPiece(lastMovedPawnEndPos.Value.x, lastMovedPawnEndPos.Value.y + 1) == piece) && // ... adjacent square is the current pawn
                piece.isWhite != pawnThatMovedTwoSquares.isWhite)
                {
                    if (!IsSquareOccupied(lastMovedPawnEndPos.Value.x + direction, lastMovedPawnEndPos.Value.y))
                    {
                        legalMoves.Add(new Vector2Int(lastMovedPawnEndPos.Value.x + direction, lastMovedPawnEndPos.Value.y));
                    }
                }
            }

            if (lastMovedPawnEndPos.Value.y != 0) // board edge, no need to check adjactent square outside board
            {
                if ((chessBoard.GetPiece(lastMovedPawnEndPos.Value.x, lastMovedPawnEndPos.Value.y - 1) == piece) && // ... adjacent square is the current pawn
                piece.isWhite != pawnThatMovedTwoSquares.isWhite)
                {
                    if (!IsSquareOccupied(lastMovedPawnEndPos.Value.x + direction, lastMovedPawnEndPos.Value.y))
                    {
                        legalMoves.Add(new Vector2Int(lastMovedPawnEndPos.Value.x + direction, lastMovedPawnEndPos.Value.y));
                    }
                }
            }
            
        }
        // En Passant - END
        

        return legalMoves;
    }

    public bool IsPromotionMove(ChessPiece piece, int destinationRow)
    {
        if (piece == null)
        {
            return false;
        }

        if (piece.pieceType != ChessPieceType.Pawn)
        {
            return false;
        }

        if (piece.isWhite && destinationRow == 0)
        {
            return true;
        }

        if (!piece.isWhite && destinationRow == 7)
        {
            return true;
        }

        return false;
    }

    public bool IsValidPromotionChoice(ChessPieceType pieceType)
    {
        return pieceType == ChessPieceType.Queen ||
            pieceType == ChessPieceType.Knight ||
            pieceType == ChessPieceType.Bishop ||
            pieceType == ChessPieceType.Rook;
    }
}
