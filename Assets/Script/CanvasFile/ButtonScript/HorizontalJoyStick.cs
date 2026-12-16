using UnityEngine;
using UnityEngine.EventSystems;

public class HorizontalJoyStick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public RectTransform handle;//控制点/为什么不用transform,因为要使用anchoredPosition属性
    public Vector2 inputVector;//输入向量
    public float magnitude = 100f;//摇杆距离中心最大距离

    private Vector2 originalPosition;//操控的原始起点(本地坐标)

    private RectTransform BaseRect =>(RectTransform)transform;

    private void Awake()
    {
        if (handle != null)
        {
            originalPosition = handle.anchoredPosition;//anchoredPosition是UI的position,不受缩放影响
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        //屏幕坐标转底盘局部坐标
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            BaseRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint
            ))
            return;

        Vector2 dir = localPoint- BaseRect.rect.center;
        if (dir.magnitude > magnitude)
        {
            inputVector = dir.normalized;//方向不变，距离归1
        }
        else
        {
            inputVector = dir / magnitude; 
        }
        handle.anchoredPosition = originalPosition + inputVector * magnitude;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        handle.anchoredPosition = originalPosition;
    }
}
