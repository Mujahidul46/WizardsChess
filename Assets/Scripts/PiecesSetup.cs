using System.Diagnostics;
using UnityEngine;

public class PiecesSetup : MonoBehaviour
{
    public Material whitePiece;
    public Material blackPiece;

    // A prefab is a pre-ready object which you can instantiate.
    // It is a reusable template for a game object.

    public GameObject piecePrefab;
    public GameObject whitePawnPrefab;
    public GameObject blackPawnPrefab;
    public GameObject whiteRookPrefab;
    public GameObject blackRookPrefab;
    public GameObject whiteKnightPrefab;
    public GameObject blackKnightPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject blackBishopPrefab;
    public GameObject whiteKingPrefab;
    public GameObject blackKingPrefab;
    public GameObject whiteQueenPrefab;
    public GameObject blackQueenPrefab;

    private ChessBoard chessBoard;
    private ChessRules chessRules;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chessBoard = GetComponent<ChessBoard>();
        chessRules = GetComponent<ChessRules>();
        SetupPieces();
    }

    void SetupPieces()
    {
        // Put one WHITE piece on the board
        //Instantiate(piecePrefab, new Vector3(-3.5f, -0.5f, -3.5f), Quaternion.identity);
        //piecePrefab.GetComponent<Renderer>().material = whitePiece;

        // Put one BLACK piece on the board
        //Instantiate(piecePrefab, new Vector3(-3.5f, -0.5f, 3.5f), Quaternion.identity);
        //piecePrefab.GetComponent<Renderer>().material = blackPiece;

        // Put (16) black pieces on the board
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                float x = (col * 2.5f) - 8.75f; // could make these constants
                float z = 8.75f - (row * 2.5f);
                ChessPieceType pieceType = GetPieceType(row, col);
                GameObject selectedPrefab = GetPrefab(pieceType, false);
                GameObject piece = Instantiate(selectedPrefab, new Vector3(x, -0.9f, z), Quaternion.Euler(0, 180, 0)); // Quaternion.identity means the object starts with zero rotation.
                if (selectedPrefab == piecePrefab)
                {
                    piece.GetComponent<Renderer>().material = blackPiece;
                }
                ChessPiece chessPiece = piece.GetComponent<ChessPiece>();
                chessPiece.isWhite = false;
                chessPiece.pieceType = pieceType;
                chessBoard.AddPiece(row, col, chessPiece);
            }
        }

        // Put (16) white pieces on the board
        for (int row = 6; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                float x = (col * 2.5f) - 8.75f;
                float z = 8.75f - (row * 2.5f);
                ChessPieceType pieceType = GetPieceType(row, col);
                GameObject selectedPrefab = GetPrefab(pieceType, true);
                GameObject piece = Instantiate(selectedPrefab, new Vector3(x, -0.9f, z), Quaternion.identity); // Quaternion.identity means the object starts with zero rotation.
                if (selectedPrefab == piecePrefab)
                {
                    piece.GetComponent<Renderer>().material = whitePiece;
                }
                ChessPiece chessPiece = piece.GetComponent<ChessPiece>();
                chessPiece.isWhite = true;
                chessPiece.pieceType = pieceType;
                chessBoard.AddPiece(row, col, chessPiece);
            }
        }

        //TESTING
        //chessBoard.MovePiece(1, 0, 3, 0); // black pawn moving from a7 to a5
        ChessPiece blackBishop = chessBoard.GetPiece(0, 2);
        UnityEngine.Debug.Log($"Testing IsSquareOccupied method: EXPECTED: true {chessRules.IsSquareOccupied(0, 2)}");
        UnityEngine.Debug.Log($"Testing IsSquareOccupied method: EXPECTED: false {chessRules.IsSquareOccupied(3, 2)}");
        //Vector2Int? coords = chessRules.FindPiecePosition(blackBishop);
        //Debug.Log($"TESTING FindPiecePosition method - EXPECTED: (row 0, col 2). Result: {(blackBishop.isWhite ? "White" : "Black")} {blackBishop.pieceType}, coords {coords}");
        //Debug.Log($"TESTING get piece method - Should be black bishop. Result: {blackBishop.pieceType}, {(blackBishop.isWhite ? "White" : "Black")}");
        //chessBoard.RemovePiece(0, 2);
        //ChessPiece nullPiece = chessBoard.GetPiece(0, 2);
        //Debug.Log($"TESTING remove piece method - Should be null. Result: {nullPiece?.pieceType}");
        //END TESTING

    }

    private ChessPieceType GetPieceType(int row, int col)
    {
        // The 2nd and 7th rows are just pawns
        if (row == 1 || row == 6)
        {
            return ChessPieceType.Pawn;
        }

        if (row == 0 || row == 7)
        {
            // Rook
            if (col == 0 || col == 7)
            {
                return ChessPieceType.Rook;
            }

            // Knight
            if (col == 1 || col == 6)
            {
                return ChessPieceType.Knight;
            }

            // Bishop
            if (col == 2 || col == 5)
            {
                return ChessPieceType.Bishop;
            }

            // Queen
            if (col == 3)
            {
                return ChessPieceType.Queen;
            }

            // King
            if (col == 4)
            {
                return ChessPieceType.King;
            }
        }

        // Invalid col/row was given to this method
        return ChessPieceType.Invalid;
    }

    private GameObject GetPrefab(ChessPieceType pieceType, bool isWhite)
    {
        if (pieceType == ChessPieceType.Knight)
        {
            if (isWhite)
            {
                return whiteKnightPrefab;
            }
            return blackKnightPrefab;
        }
        else if (pieceType == ChessPieceType.Pawn)
        {
            if (isWhite)
            {
                return whitePawnPrefab;
            }
            return blackPawnPrefab;
        }
        else if (pieceType == ChessPieceType.Rook)
        {
            if (isWhite)
            {
                return whiteRookPrefab;
            }
            return blackRookPrefab;
        }
        else if (pieceType == ChessPieceType.Bishop)
        {
            if (isWhite)
            {
                return whiteBishopPrefab;
            }
            return blackBishopPrefab;
        }
        else if (pieceType == ChessPieceType.Queen)
        {
            if (isWhite)
            {
                return whiteQueenPrefab;
            }
            return blackQueenPrefab;
        }
        else if (pieceType == ChessPieceType.King)
        {
            if (isWhite)
            {
                return whiteKingPrefab;
            }
            return blackKingPrefab;
        }
        else
        {
            return piecePrefab;
        }
    }
}
