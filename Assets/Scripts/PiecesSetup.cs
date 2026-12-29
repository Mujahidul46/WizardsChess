using UnityEngine;

public class PiecesSetup : MonoBehaviour
{
    public Material whitePiece;
    public Material blackPiece;

    // A prefab is a pre-ready object which you can instantiate.
    // It is a reusable template for a game object.

    public GameObject piecePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
                float x = col - 3.5f;
                float z = 3.5f - row;
                GameObject piece = Instantiate(piecePrefab, new Vector3(x, -0.5f, z), Quaternion.identity); // Quaternion.identity means it can't rotate.
                piece.GetComponent<Renderer>().material = blackPiece;
            }
        }

        // Put (16) white pieces on the board
        for (int row = 6; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                float x = col - 3.5f;
                float z = 3.5f - row;
                GameObject piece = Instantiate(piecePrefab, new Vector3(x, -0.5f, z), Quaternion.identity);
                piece.GetComponent<Renderer>().material = whitePiece;
            }
        }
    }
}
