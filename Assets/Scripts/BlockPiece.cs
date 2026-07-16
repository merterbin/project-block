using UnityEngine;
using System.Collections.Generic;

public class BlockPiece : MonoBehaviour
{
    public Color blockColor;
    public Vector2Int[] shapePositions;

    [SerializeField] private float unitSize = 0.58f; // senin kare sprite’larýnýn boyutu

    private void Awake()
    {
        CalculateShape();
    }

    void CalculateShape()
    {
        List<Vector2Int> shape = new List<Vector2Int>();

        foreach (Transform child in transform)
        {
            Vector2 local = child.localPosition;

            int x = Mathf.RoundToInt(local.x / unitSize);
            int y = Mathf.RoundToInt(local.y / unitSize);

            shape.Add(new Vector2Int(x, y));
        }

        shapePositions = shape.ToArray();
    }
    public Vector2 GetPivotOffset()
    {
        // En küçük X ve Y deðerini bul
        int minX = int.MaxValue;
        int minY = int.MaxValue;

        foreach (Vector2Int pos in shapePositions)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.y < minY) minY = pos.y;
        }

        return new Vector2(minX, minY);
    }

}
