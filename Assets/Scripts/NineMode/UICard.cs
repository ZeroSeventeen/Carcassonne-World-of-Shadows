using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UICard : MonoBehaviour,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private Image image;

    private int cardId;
    private int rotationIndex;

    private CardBoardController boardController;
    private Transform homeSlot;
    private RectTransform rectTransform;

    public void Init(int id, CardBoardController controller, Transform slot)
    {
        if (image == null)
            image = GetComponent<Image>();

        rectTransform = GetComponent<RectTransform>();

        cardId = id;
        boardController = controller;
        homeSlot = slot;

        image.sprite = AssetsManager.GetImage(cardId);
        image.raycastTarget = true;

        rotationIndex = 0;
        transform.rotation = Quaternion.identity;

        transform.SetParent(homeSlot, worldPositionStays: false);
        rectTransform.anchoredPosition = Vector2.zero;
    }

    public int CardId => cardId;
    public int RotationIndex => rotationIndex;
    public Transform HomeSlot => homeSlot;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        rotationIndex = (rotationIndex + 1) % 4;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f * rotationIndex);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (boardController == null)
            return;

        transform.SetParent(boardController.DragLayer, worldPositionStays: true);
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (boardController == null)
            return;

        RectTransform canvasRect = (RectTransform)boardController.UICanvas.transform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            boardController.UICanvas.worldCamera,
            out Vector2 localPoint))
        {
            rectTransform.localPosition = localPoint;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (boardController == null)
            return;

        image.raycastTarget = true;

        if (boardController.IsPointerOverTrash(eventData))
        {
            boardController.OnCardDroppedInTrash(this);
            return;
        }

        if (boardController.TryPlaceCardOnTilemap(this, eventData))
        {
            return;
        }

        ReturnToHomeSlot();
    }

    public void ReturnToHomeSlot()
    {
        transform.SetParent(homeSlot, worldPositionStays: false);
        rectTransform.anchoredPosition = Vector2.zero;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f * rotationIndex);
    }
}

