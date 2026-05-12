using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CardsController : MonoBehaviour
{
    private const int switchCount = 2;

    [Header("UI References")]
    [SerializeField] private RectTransform cardsContainer;
    [SerializeField] private RectTransform trashArea;
    [SerializeField] private RectTransform fieldArea;

    [Header("Prefabs")]
    [SerializeField] private CardView cardPrefab;

    [Header("Field Grid Settings")]
    public int gridColumns = 10;
    public int gridRows = 6;
    public readonly float cellSize = 150f;
    public Vector2 fieldOrigin; // левый нижний угол сетки в локальных координатах fieldArea

    private bool trashUsed = false;
    private Dictionary<Vector2Int, CardView> cardsOnField = new Dictionary<Vector2Int, CardView>();

    public Canvas rootCanvas;
    private Camera uiCamera = null;

    private int[] additional = new int[switchCount];
    private int additionalUsed = 0;

    private void Awake()
    {
        uiCamera = Camera.main;
        InitFieldGridParameters();
    }

    public void InitCards(int[] cardsId)
    {
        ResetAll();

        for (int i = 0; i < 9; i++)
        {
            var data = new CardData(cardsId[i]);
            var card = Instantiate(cardPrefab, cardsContainer);
            card.Init(data, this);
        }

        for (int i = 0; i < switchCount; i++)
        {
            additional[i] = cardsId[9 + i];
        }
    }

    public void ResetAll()
    {
        for (int i = cardsContainer.childCount - 1; i >= 0; i--)
        {
            Transform child = cardsContainer.GetChild(i);
            Destroy(child.gameObject);
        }
    }

    private void InitFieldGridParameters()
    {
        fieldOrigin = Vector2.zero;

        float width = fieldArea.rect.width;
        float height = fieldArea.rect.height;

        gridColumns = Mathf.FloorToInt(width / cellSize);
        gridRows = Mathf.FloorToInt(height / cellSize);
    }

    public void HandleCardDrop(CardView card, PointerEventData eventData)
    {
        Vector2 screenPos = eventData.position;

        TestPoint(eventData.position);

        if (!trashUsed && IsPointerOverRect(screenPos, trashArea))
        {
            HandleDropOnTrash(card);
            return;
        }

        if (IsPointerOverRect(screenPos, fieldArea))
        {

            if (TryPlaceCardOnField(card, screenPos))
            {
                return;
            }
        }

        ReturnCardToPanel(card);
    }

    private bool IsPointerOverRect(Vector2 screenPos, RectTransform rect)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPos, Camera.main);
    }

    private bool ScreenToGrid(Vector2 screenPos, out Vector2Int gridPos, out Vector3 worldSnapPosition)
    {
        gridPos = Vector2Int.zero;
        worldSnapPosition = Vector3.zero;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                fieldArea, screenPos, uiCamera, out var localPoint))
        {
            return false;
        }

        Vector2 fromOrigin = localPoint;

        int x = Mathf.FloorToInt(fromOrigin.x / cellSize);
        int y = Mathf.FloorToInt(fromOrigin.y / cellSize);

        if (x < 0 || x >= gridColumns || y < 0 || y >= gridRows)
            return false;

        gridPos = new Vector2Int(x, y);

        Vector2 cellCenterLocal = new Vector2(
            (x + 0.5f) * cellSize,
            (y + 0.5f) * cellSize
        );

        worldSnapPosition = fieldArea.TransformPoint(cellCenterLocal);
        return true;
    }

    private bool TryPlaceCardOnField(CardView card, Vector2 screenPos)
    {
        if (!ScreenToGrid(screenPos, out var gridPos, out var worldSnapPos)) 
        {
            return false;
        }

        if (cardsOnField.ContainsKey(gridPos))
        {
            return false;
        }

        bool hasAnyCardOnField = cardsOnField.Count > 0;
        if (hasAnyCardOnField)
        {
            bool hasNeighbor =
                cardsOnField.ContainsKey(gridPos + Vector2Int.up) ||
                cardsOnField.ContainsKey(gridPos + Vector2Int.down) ||
                cardsOnField.ContainsKey(gridPos + Vector2Int.left) ||
                cardsOnField.ContainsKey(gridPos + Vector2Int.right);

            if (!hasNeighbor)
            {
                return false;
            }
        }

        if (card.Data.isOnField)
        {
            cardsOnField.Remove(card.Data.fieldGridPos);
        }

        card.Data.isOnField = true;
        card.Data.fieldGridPos = gridPos;
        cardsOnField[gridPos] = card;

        card.SnapTo(fieldArea, worldSnapPos);
        return true;
    }

    private void HandleDropOnTrash(CardView card)
    {
        if (trashUsed)
            return;

        if (card.Data.isOnField)
        {
            cardsOnField.Remove(card.Data.fieldGridPos);
        }

        Transform slotForNewCard = card.PanelParent;

        Destroy(card.gameObject);

        if (additionalUsed == 0)
        {
            var newData = new CardData(additional[0]);
            var newCard = Instantiate(cardPrefab, slotForNewCard);
            newCard.Init(newData, this);
        }
        else if (additionalUsed == 1)
        {
            var newData = new CardData(additional[1]);
            var newCard = Instantiate(cardPrefab, slotForNewCard);
            newCard.Init(newData, this);
        }

        additionalUsed++;

        if (additionalUsed >= switchCount && trashArea != null)
        {
            trashArea.gameObject.SetActive(false);
            trashUsed = true;
        }
    }

    private void ReturnCardToPanel(CardView card)
    {
        if (card.Data.isOnField)
        {
            cardsOnField.Remove(card.Data.fieldGridPos);
            card.Data.isOnField = false;
            card.Data.fieldGridPos = new Vector2Int(-1, -1);
        }

        card.ReturnToPanel();
    }

    public void TestPoint(Vector2 screenPos)
    {
        bool contains = RectTransformUtility.RectangleContainsScreenPoint(
            fieldArea, screenPos, Camera.main);

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                fieldArea, screenPos, Camera.main, out var localPoint))
        {
        }
    }

    public IEnumerable<CardOnFieldState> GetCardsOnField()
    {
        var result = new List<CardOnFieldState>(cardsOnField.Count);

        foreach (var kvp in cardsOnField)
        {
            Vector2Int gridPos = kvp.Key;
            CardView cardView = kvp.Value;

            if (cardView == null || cardView.Data == null)
                continue;

            int cardId = cardView.Data.cardId;
            int rotation = cardView.RotationStage;

            result.Add(new CardOnFieldState(cardId, gridPos, rotation));
        }

        return result;
    }

    private void ClearFieldArea()
    {
        foreach (var kvp in cardsOnField)
        {
            CardView card = kvp.Value;
            if (card != null)
            {
                Destroy(card.gameObject);
            }
        }

        cardsOnField.Clear();
    }

    public void ResetForNextPlayer(int[] cardsForPlayer)
    {
        ClearFieldArea();
        additionalUsed = 0;
        InitCards(cardsForPlayer);
        trashArea.gameObject.SetActive(true);
        trashUsed = false;
    }
}