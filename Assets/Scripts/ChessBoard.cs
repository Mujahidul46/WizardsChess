using UnityEngine;

public class ChessBoard : MonoBehaviour
{
    ChessPiece[,] board = new ChessPiece[8, 8];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void AddPiece(int row, int col, ChessPiece piece)
    {
        board[row, col] = piece;
        //Debug.Log($"Added piece: {(piece.isWhite ? "White" : "Black")} {piece.pieceType} at row: {row+1}, column: {col+1}.");
    }

    public ChessPiece GetPiece(int row, int col)
    {
        return board[row, col];
    }

    public void RemovePiece(int row, int col)
    {
        board[row, col] = null;
    }
    
    public void MovePiece(int startRow, int startCol, int endRow, int endCol)
    {
        ChessPiece pieceToMove = GetPiece(startRow, startCol);
        Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s STARTING row: {startRow}, STARTING col {startCol}");
        RemovePiece(startRow, startCol);
        AddPiece(endRow, endCol, pieceToMove);
        Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s ENDING row: {endRow}, ENDING col {endCol}");
    }
}
