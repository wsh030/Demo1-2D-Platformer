using UnityEngine;

public class TouchControlsSwitcher : MonoBehaviour//AI提供，手机端激活触屏按钮UI,电脑端失活。
{
    [SerializeField] private GameObject leftButton;
    [SerializeField] private GameObject rightButton;
    [SerializeField] private GameObject upButton;

#if UNITY_EDITOR
    [Tooltip("在编辑器里模拟手机端，方便测试触屏按钮")]
    [SerializeField] private bool simulateMobile;
#endif

    private void Awake()
    {
        // Android/iOS 为 true；PC、WebGL 以及编辑器下为 false
        bool isMobile = Application.isMobilePlatform;

#if UNITY_EDITOR
        if (simulateMobile) isMobile = true;
#endif

        leftButton.SetActive(isMobile);
        rightButton.SetActive(isMobile);
        upButton.SetActive(isMobile);
    }
}