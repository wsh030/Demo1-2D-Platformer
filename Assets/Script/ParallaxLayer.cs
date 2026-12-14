using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField, Range(0f, 1f)] private float parallaxMultiplier = 0.1f; // 值越小，移动越慢，感觉越远

    private Vector3 _startPosition;
    private Vector3 _camStartPosition;

    void Start()
    {
        if (cam == null) cam = Camera.main.transform;
        _startPosition = transform.position;
        _camStartPosition = cam.position;
    }

    void LateUpdate()
    {
        // 计算相机从开始到现在的位移
        Vector3 delta = cam.position - _camStartPosition;

        // 背景的新位置 = 初始位置 + (相机位移 * 视差系数)
        transform.position = _startPosition + delta * parallaxMultiplier;
    }
}