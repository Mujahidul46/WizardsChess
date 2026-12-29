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
        //Instantiate(piecePrefab, new Vector3(2.5f, -0.5f, -3.5f), Quaternion.identity);
        //piecePrefab.GetComponent<Renderer>().material = whitePiece;

        // Put one BLACK piece on the board
        //Instantiate(piecePrefab, new Vector3(-3.5f, -0.5f, 3.5f), Quaternion.identity);
        //piecePrefab.GetComponent<Renderer>().material = blackPiece;

        // Put (16) black pieces on the board
        for (int i = 0; i < 16; i++)
        {
            for (int row = 0; row < 2; i++)
            {
                for (int col = 0; col < 2; i++)
                {
                    float x = col - 3.5f;
                    float z = 3.5f - row;
                    Instantiate(piecePrefab, new Vector3(x, -0.5f, z), Quaternion.identity);
                    piecePrefab.GetComponent<Renderer>().material = blackPiece;
                }
            }
        }
    }
}
