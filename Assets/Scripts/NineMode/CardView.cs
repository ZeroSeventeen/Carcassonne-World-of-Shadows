using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public CardData Data { get; private set; }

    [SerializeField] private Image cardImage;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private int _rotationStage;

    private RectTransform rectTransform;
    private Canvas rootCanvas;
    private CardsController controller;

    public Transform PanelParent { get; private set; }

    private Transform dragOriginalParent;
    private Vector3 dragOriginalPosition;

    public int RotationStage => _rotationStage;

    public void Init(CardData data, CardsController controller)
    {
        this.Data = data;
        this.controller = controller;
        rectTransform = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();

        PanelParent = transform.parent;

        _rotationStage = 0;
        ResetRotation();

        UpdateSprite();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragOriginalParent = transform.parent;
        dragOriginalPosition = rectTransform.position;

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(rootCanvas.transform, true);
    }

    public void ReturnToPanel()
    {
        ResetRotation();
        transform.SetParent(PanelParent, false);
    }

    public void ReturnToDragOriginal()
    {
        transform.SetParent(dragOriginalParent, false);
        rectTransform.position = dragOriginalPosition;
    }

    public void UpdateSprite()
    {
        cardImage.sprite = AssetsManager.GetTile(Data.cardId);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _rotationStage = (_rotationStage + 1) % 4;
        ApplyRotation();
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            rootCanvas.transform as RectTransform,
            eventData.position, eventData.pressEventCamera,
            out var worldPoint);

        rectTransform.position = worldPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        controller.HandleCardDrop(this, eventData);
    }

    public void SnapTo(Transform parent, Vector3 worldPosition)
    {
        rectTransform.position = worldPosition;
        rectTransform.SetParent(parent, true);
    }

    public void ApplyRotation()
    {
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f * _rotationStage);
    }

    public void ResetRotation()
    {
        _rotationStage = 0;
        ApplyRotation();
    }
}
