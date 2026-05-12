using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class CardBoardController : MonoBehaviour
{
    [Header("UI ссылки")]
    [SerializeField] private Canvas uiCanvas;
    [SerializeField] private Transform cardsParent;
    [SerializeField] private RectTransform trashSlot;
    [SerializeField] private Image trashImage;
    [SerializeField] private Transform dragLayer;

    [Header("Tilemap")]
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private SpriteTile genericTile;

    [Header("Префаб карточки")]
    [SerializeField] private UICard cardPrefab;

    private bool trashAvailable = true;

    public Canvas UICanvas => uiCanvas;
    public Transform DragLayer => dragLayer;

    private void Start()
    {
        InitCards();
        UpdateTrashVisual();
    }

    private void InitCards()
    {
        if (cardsParent == null)
        {
            return;
        }

        foreach (Transform child in cardsParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < 9; i++)
        {
            UICard card = Instantiate(cardPrefab, cardsParent);
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.localScale = Vector3.one;

            int cardId = i + 1;
            card.Init(cardId, this, cardsParent);
        }
    }

    private void UpdateTrashVisual()
    {
        if (trashImage == null)
            return;

        if (trashAvailable)
            trashImage.color = Color.white;
        else
            trashImage.color = new Color(1f, 1f, 1f, 0.3f);
    }

    public bool IsPointerOverTrash(PointerEventData eventData)
    {
        if (!trashAvailable || trashSlot == null || uiCanvas == null)
            return false;

        return RectTransformUtility.RectangleContainsScreenPoint(
            trashSlot,
            eventData.position,
            uiCanvas.worldCamera
        );
    }

    public void OnCardDroppedInTrash(UICard card)
    {
        if (!trashAvailable || card == null)
            return;

        trashAvailable = false;
        UpdateTrashVisual();

        Transform homeSlot = card.HomeSlot;
        Destroy(card.gameObject);

        UICard newCard = Instantiate(cardPrefab, homeSlot);
        RectTransform rt = newCard.GetComponent<RectTransform>();
        rt.localScale = Vector3.one;
        newCard.Init(10, this, homeSlot);
    }

    public bool TryPlaceCardOnTilemap(UICard card, PointerEventData eventData)
    {
        if (grid == null || tilemap == null || card == null)
            return false;

        Camera worldCamera = Camera.main;
        if (worldCamera == null)
        {
            return false;
        }

        Vector3 screenPos = eventData.position;
        float distance = -worldCamera.transform.position.z;
        Vector3 worldPos = worldCamera.ScreenToWorldPoint(
            new Vector3(screenPos.x, screenPos.y, distance)
        );
        worldPos.z = 0f;
        Vector3Int cellPos = grid.WorldToCell(worldPos);

        PlaceTileFromCard(card, cellPos);
        Destroy(card.gameObject);
        return true;
    }

    private void PlaceTileFromCard(UICard card, Vector3Int cellPos)
    {
        if (genericTile == null)
        {
            return;
        }

        Sprite sprite = AssetsManager.GetImage(card.CardId);

        SpriteTile tileInstance = ScriptableObject.CreateInstance<SpriteTile>();
        tileInstance.sprite = sprite;

        tilemap.SetTile(cellPos, tileInstance);

        float angle = 90f * card.RotationIndex;
        Matrix4x4 m = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -angle));
        tilemap.SetTransformMatrix(cellPos, m);
    }
}
