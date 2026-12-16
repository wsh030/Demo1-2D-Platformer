
using UnityEngine;

public class JoyStickBoxMove : MonoBehaviour
{
    private HorizontalJoyStick joyStick;

    [Tooltip("死区：inputVector.x 的绝对值小于这个值时输出 0")]
    [Range(0f, 0.9f)]
    [SerializeField] private float deadZone = 0.15f;

    public float value
    {
        get
        {
            if (joyStick == null || !joyStick.isActiveAndEnabled)
                return 0f;
            float x = joyStick.inputVector.x;
            return Mathf.Abs(x) < deadZone ? 0f:Mathf.Sign(x);
        }
    }


    private void Awake()
    {
        if (joyStick == null)
            joyStick = GetComponent<HorizontalJoyStick>();
    }

}
