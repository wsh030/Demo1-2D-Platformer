using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.CullingGroup;

public class PlayerViews : MonoBehaviour
{
    private PlayerInput input;
    private PlayerStateMachine state;
    private PlayerJump jump;

    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        state = GetComponent<PlayerStateMachine>();
        jump = GetComponent<PlayerJump>();
    }
    
    private void OnEnable()
    {
        state.StateChanged += OnStateChanged;
        jump.Jumped += OnJumped;
        animator.SetInteger("isState", (int)state.Current);
    }
    private void OnDisable()
    {
        state.StateChanged -= OnStateChanged;
        jump.Jumped -= OnJumped;
    }
    private void Update()
    {
        if (input.MoveX > 0f) spriteRenderer.flipX = false;
        else if (input.MoveX < 0f) spriteRenderer.flipX = true;
    }
    private void OnStateChanged(PlayerState s)
    {
        animator.SetInteger("isState", (int)s);
    }
    private void OnJumped(JumpResult r)
    {
        if (r.Kind == JumpKind.Air)
            animator.SetTrigger("isDoubleJump");
    }
    
}
