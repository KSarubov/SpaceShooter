using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonScript : MonoBehaviour,IPointerDownHandler, IPointerUpHandler
{
    private bool _isPressed;
    public UnityEvent onButtonPressed;
    [SerializeField] private Sprite _imageButtonUp;
    [SerializeField] private Sprite _imageButtonDown;
    public Image _imageComp;
    public void OnPointerDown(PointerEventData pointerEventData)
    {
        _isPressed = true;
        _imageComp.sprite = _imageButtonDown;
    }
    public void OnPointerUp(PointerEventData pointerEventData)
    {
        _isPressed = false;
        _imageComp.sprite = _imageButtonUp;
    }
    void Update()
    {
        if (_isPressed) onButtonPressed.Invoke();
    }
}
