using UnityEngine;

public class GridCell : MonoBehaviour
{
    public Vector2 gridIndex; // Store where the particular cell is in the grid

    public bool cellFull = false; // Check if cell is occupied

    public GameObject objectInCell; // Store the object in the cell
}
