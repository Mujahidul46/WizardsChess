using UnityEngine;
public class ChessBoard : MonoBehaviour
{
    ChessPiece[,] board = new ChessPiece[8, 8];
    private ChessRules chessRules;
    private PiecesSetup piecesSetup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        chessRules = GetComponent<ChessRules>();
        piecesSetup = GetComponent<PiecesSetup>();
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

    public void PromotePawn(ChessPiece pieceToPromote, int destinationRow, int destinationCol, ChessPieceType pieceToPromoteTo)
    {
        if (chessRules.IsValidPromotionChoice(pieceToPromoteTo))
        {
            // create the new piece
            GameObject newPiecePrefab = piecesSetup.GetPrefab(pieceToPromoteTo, pieceToPromote.isWhite);
            GameObject newPiece = Instantiate(newPiecePrefab, new Vector3((destinationCol * 2.5f) - 8.75f, -0.9f, 8.75f - (destinationRow * 2.5f)), pieceToPromote.isWhite ? Quaternion.identity : Quaternion.Euler(0, 180, 0));
            ChessPiece newChessPiece = newPiece.GetComponent<ChessPiece>();
            newChessPiece.isWhite = pieceToPromote.isWhite;
            newChessPiece.pieceType = pieceToPromoteTo;
            AddPiece(destinationRow, destinationCol, newChessPiece);
            //destroy the pawn gameobject
            Destroy(pieceToPromote.gameObject);
        }
    }
    
    public void MovePiece(int startRow, int startCol, int endRow, int endCol)
    {
        ChessPiece pieceToMove = GetPiece(startRow, startCol);
        // TESTING MovePiece method - Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s STARTING row: {startRow}, STARTING col {startCol}");
        RemovePiece(startRow, startCol);
        if (chessRules.IsPromotionMove(pieceToMove, endRow)) {
            PromotePawn(pieceToMove, endRow, endCol, ChessPieceType.Queen); // hard code promotion to queen for now
        }
        else
        {
            AddPiece(endRow, endCol, pieceToMove);
        }
        
        // TESTING MovePiece method - Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s ENDING row: {endRow}, ENDING col {endCol}");
    }
}
