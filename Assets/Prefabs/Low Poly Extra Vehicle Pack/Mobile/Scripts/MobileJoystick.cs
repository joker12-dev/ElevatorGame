/*   Script created by: Awbmegames
     Thank you for purchasing this package! 
     This script is designed to help you imorve your project and make your development process smoother.
     If you have any questions or need support, feel free to reach out
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;



public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public RectTransform background;
    public RectTransform handle;
    public float handleLimit = 1f;

    private Vector2 input = Vector2.zero;
    private Vector2 center = Vector2.zero;

    public Vector2 InputDirection => input;

    void Start()
    {
        center = background.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position = Vector2.zero;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out position);

        position = position / (background.sizeDelta / 2);
        input = new Vector2(position.x, position.y);
        input = (input.magnitude > 1) ? input.normalized : input;

        handle.anchoredPosition = new Vector2(input.x * (background.sizeDelta.x / 2) * handleLimit,
                                               input.y * (background.sizeDelta.y / 2) * handleLimit);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    // optional getters
    public float Horizontal => input.x;
    public float Vertical => input.y;
}


