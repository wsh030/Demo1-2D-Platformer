using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurikenMove : MonoBehaviour
{
    public Transform BeginPos;
    public Transform EndPos;
    private Transform TargetPos;
    [SerializeField] private float MoveSpeed = 1f;

    public Vector2 SurikenSpeed { get; private set; }

    private Rigidbody2D rb;

    void Awake()
    {
        rb = this.GetComponent<Rigidbody2D>();
        //rb.bodyType = RigidbodyType2D.Kinematic;//刚体类型：只保留碰撞检测


        TargetPos = BeginPos;
    }


    private void FixedUpdate()
    {

        //平台通过刚体的API移动
        Vector2 next = Vector2.MoveTowards(rb.position, TargetPos.position, MoveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(next);//下一帧移动
                              //print(transform.position);


        SurikenSpeed = (next - rb.position) / Time.fixedDeltaTime;//一帧位移除一帧时间->一帧速度
        //print(PlatformSpeed);
        //判断是否到目的点
        if ((rb.position - (Vector2)TargetPos.position).sqrMagnitude <= 0.0001f)//即两者距离<0.01f
        {
            TargetPos = (TargetPos == BeginPos) ? EndPos : BeginPos;
        }

    }
}
