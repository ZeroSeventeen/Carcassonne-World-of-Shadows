using UnityEngine;

[System.Serializable]
public class CardData
{
    public int cardId;
    public bool isOnField;
    public Vector2Int fieldGridPos; // позиция в сетке, если на поле

    public CardData(int id)
    {
        cardId = id;
        isOnField = false;
        fieldGridPos = new Vector2Int(-1, -1);
    }
}
