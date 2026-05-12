using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ChipImageEntry : MonoBehaviour, IPointerClickHandler
{
    public Image _image;
    public CameraMover _cameraMover;

    private Sprite _activeSprite;
    private bool _isActive = true;
    private Vector3 _position;

    void Start()
    {
        _cameraMover = Camera.main.GetComponent<CameraMover>();
    }

    public void SetActive()
    {
        _image.sprite = _activeSprite;
        _isActive = true;
    }

    public void SetInactive(GameObject ingameInstance)
    {
        _image.sprite = AssetsManager.InactiveChip;
        _isActive = false;
        _position = ingameInstance.transform.position;
    }
    
    public void SetActiveSprite(Sprite sprite)
    {
        _activeSprite = sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_isActive)
            return;

        _cameraMover.MoveCameraToTarget(_position);
    }
}
