using UnityEngine;

public class Cell : MonoBehaviour
{
    public Vector2Int gridPos;
    public bool isOccupied;

    public void SetColor(Color color)
    {
        GetComponent<SpriteRenderer>().color = color;
    }
}
