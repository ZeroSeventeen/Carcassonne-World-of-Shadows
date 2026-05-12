using UnityEngine;

public struct CardOnFieldState
{
    public int cardId;
    public Vector2Int gridPos;
    public int rotation;

    public CardOnFieldState(int cardId, Vector2Int gridPos, int rotation)
    {
        this.cardId = cardId;
        this.gridPos = gridPos;
        this.rotation = rotation;
    }
}
