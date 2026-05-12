using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class FreezeRemovePanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image _image;

    private RectTransform rectTransform;

    private bool _isDemiSpectator = false;

    public event Action<int> OnRemoveClicked;
    public event Action<int, bool> OnDemiSpectatorClicked;

    public int PlayerId { get; private set; }


    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        
        if (_image == null)
            _image = GetComponent<Image>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint))
        {
            return;
        }

        Rect r = rectTransform.rect;

        float x0 = r.xMin;
        float y0 = r.yMax;

        float x = localPoint.x - x0;
        float y = y0 - localPoint.y;

        float width = r.width;
        float height = r.height;

        float nx = x / width;
        float ny = y / height;

        if (ny <= nx)
        {
            // Левый верхний
            OnRemoveClicked?.Invoke(PlayerId);
        }
        else
        {
            // Правый-нижний
            _isDemiSpectator = !_isDemiSpectator;
            OnDemiSpectatorClicked?.Invoke(PlayerId, _isDemiSpectator);
        }
    }

    public void Init(MockPlayer player)
    {
        PlayerId = player.Id;
        _image.sprite = AssetsManager.GetExitSprite(player.Color);
    }
}