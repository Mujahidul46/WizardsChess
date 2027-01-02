using UnityEngine;
public class ChessBoard : MonoBehaviour
{
    ChessPiece[,] board = new ChessPiece[8, 8];
    private ChessRules chessRules;
    private PiecesSetup piecesSetup;
    private ChessPiece lastMovedPawnTwoSquares;
    private Vector2Int? lastMovedPawnStartPos;
    private Vector2Int? lastMovedPawnEndPos;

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

    public void EnPassantCapture()
    {
        if (!lastMovedPawnEndPos.HasValue)
        {
            return;
        }
        ChessPiece pieceToRemove = GetPiece(lastMovedPawnEndPos.Value.x, lastMovedPawnEndPos.Value.y);
        if (pieceToRemove != null)
        {
            RemovePiece(lastMovedPawnEndPos.Value.x, lastMovedPawnEndPos.Value.y);
            Destroy(pieceToRemove.gameObject);
        }
    }

    public void CapturePiece(int endRow, int endCol)
    {
        if (chessRules.IsSquareOccupied(endRow, endCol))
        {
            ChessPiece pieceToRemove = GetPiece(endRow, endCol);
            if (pieceToRemove != null)
            {
                RemovePiece(endRow, endCol);
                Destroy(pieceToRemove.gameObject);
            }
        }
    }
    
    public void MovePiece(int startRow, int startCol, int endRow, int endCol)
    {
        ChessPiece pieceToMove = GetPiece(startRow, startCol);

        // En passant detection
        if (pieceToMove.pieceType == ChessPieceType.Pawn &&
            Mathf.Abs(startRow - endRow) == 1 &&
            Mathf.Abs(startCol - endCol) == 1 &&
            !chessRules.IsSquareOccupied(endRow, endCol) &&
            lastMovedPawnTwoSquares != null &&
            lastMovedPawnEndPos.HasValue &&
            lastMovedPawnStartPos.HasValue &&
            pieceToMove.isWhite != lastMovedPawnTwoSquares.isWhite &&
            startRow == lastMovedPawnEndPos.Value.x &&
            Mathf.Abs(startCol - lastMovedPawnEndPos.Value.y) == 1
        )
        {
            EnPassantCapture();
        }

        // TESTING MovePiece method - Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s STARTING row: {startRow}, STARTING col {startCol}");
        RemovePiece(startRow, startCol);
        CapturePiece(endRow, endCol);
        if (chessRules.IsPromotionMove(pieceToMove, endRow)) {
            PromotePawn(pieceToMove, endRow, endCol, ChessPieceType.Queen); // hard code promotion to queen for now
        }
        else
        {
            AddPiece(endRow, endCol, pieceToMove);
            pieceToMove.gameObject.transform.position = new Vector3(
                (endCol * 2.5f) - 8.75f, 
                -0.9f,
                8.75f - (endRow * 2.5f));
        }

        // En Passant START
        lastMovedPawnTwoSquares = null;
        lastMovedPawnStartPos = null;
        lastMovedPawnEndPos = null;
        if (pieceToMove.pieceType == ChessPieceType.Pawn && ((endRow - startRow == 2) || (startRow - endRow == 2)))
        {
            lastMovedPawnTwoSquares = pieceToMove;
            lastMovedPawnStartPos = new Vector2Int(startRow, startCol);
            lastMovedPawnEndPos = new Vector2Int(endRow, endCol);
        }
        // En Passant END

        // TESTING MovePiece method - Debug.Log($"{(pieceToMove.isWhite ? "White" : "Black")} {pieceToMove.pieceType}'s ENDING row: {endRow}, ENDING col {endCol}");
    }

    public ChessPiece GetLastMovedPawnTwoSquares()
    {
        return lastMovedPawnTwoSquares;
    }

    public Vector2Int? LastMovedPawnStartPos()
    {
        return lastMovedPawnStartPos;
    }

    public Vector2Int? LastMovedPawnEndPos()
    {
        return lastMovedPawnEndPos;
    }
}
