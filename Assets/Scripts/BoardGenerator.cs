using UnityEngine;

// In this file, we generate the board by creating alternating light and dark squares.
// We set the position of the squares, and add appropriate scaling to each square.

public class BoardGenerator : MonoBehaviour
{
    // Light square's material
    public Material lightMaterial;

    // Light square's material
    public Material darkMaterial;

    // A prefab is a pre-ready object which you can instantiate.
    // It is a reusable template for a game object.
    //public GameObject squarePrefab;

    void Start()
    {
        GenerateBoard();
    }

    void GenerateBoard()
    {
        // Each square is 1 x 1
        // Board is 8.4 x 8.4

        for (int row = 0; row < 8; row++) {
            for (int col = 0; col < 8; col++)
            {
                // testing calculation
                // row 2, col 2. x = 2.5 z = -2.5 
                // row 3, col 4. x = 0.5, z = -1.5
                // verified
                float x = 3.5f - col;
                float z = row - 3.5f; //as row increases, z decreases by 1. 3.5, -2.5. row 2 --> -2.5
                GameObject square = GameObject.CreatePrimitive(PrimitiveType.Cube);
                square.transform.position = new Vector3(x, -0.9f, z);
                square.transform.localScale = new Vector3(1f, 0.1f, 1f);
                // To determine if a square should be light or dark, we add the row and column.
                // If total is even --> Light square
                // If total is odd --> Dark square
                bool isLight = (row + col) % 2 == 0;
                if (isLight)
                {
                    // add light material to square
                    square.GetComponent<Renderer>().material = lightMaterial;
                }
                else
                {
                    // add dark material to square
                    square.GetComponent<Renderer>().material = darkMaterial;
                }

                square.name = "Square_row_" + (row + 1) + "_col_" + (col + 1);

                // Make all 64 squares a child of BoardBase.
                square.transform.parent = transform;
            }
        }
    }
}
