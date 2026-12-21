using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSound : MonoBehaviour
{
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource runSound;

    private PlayerJump jump;
    private PlayerStateMachine state;

    private void Awake()
    {
        jump = GetComponent<PlayerJump>();
        state = GetComponent<PlayerStateMachine>();
    }

    private void OnEnable()
    {
        jump.Jumped += OnJumped;
        state.StateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        jump.Jumped -= OnJumped;
        state.StateChanged -= OnStateChanged;
    }

    private void OnJumped(JumpResult r) => jumpSound.Play();

    private void OnStateChanged(PlayerState s)
    {
        bool running = s == PlayerState.Run;
        if (running && !runSound.isPlaying) runSound.Play();
        else if (!running && runSound.isPlaying) runSound.Stop();
    }

    public void StopAll()
    {
        jumpSound.Stop();
        runSound.Stop();
    }
}