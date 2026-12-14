
using UnityEngine;


[RequireComponent(typeof(PlayerInput), typeof(PlayerGroundCheck))]
[RequireComponent(typeof(PlayerMotor), typeof(PlayerStateMachine))]
[RequireComponent(typeof(PlayerJump), typeof(PlayerViews))]
[RequireComponent(typeof(PlayerSound),typeof(PlayerWallCheck))]
public class PlayerController : MonoBehaviour
{
    private PlayerInput input;
    private PlayerGroundCheck ground;
    private PlayerJump jump;
    private PlayerMotor motor;
    private PlayerStateMachine state;
    private PlayerViews views;
    private PlayerSound sound;
    private PlayerWallCheck wall;
    void Start()
    {
        input = GetComponent<PlayerInput>();
        ground = GetComponent<PlayerGroundCheck>();
        jump = GetComponent<PlayerJump>();
        motor = GetComponent<PlayerMotor>();
        state = GetComponent<PlayerStateMachine>();
        views = GetComponent<PlayerViews>();
        sound = GetComponent<PlayerSound>();
        wall = GetComponent<PlayerWallCheck>();
    }


    void Update()
    {
        input.Tick();
    }
    private void FixedUpdate()
    {
        ground.Tick();
        wall.Tick();// 感知
        jump.Tick();// 计时 + 决策
        motor.Tick();// 执行（唯一写速度）
        state.Tick();// 状态

    }


}
