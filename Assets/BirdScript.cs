using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapJump = 5f;
    public LogicScript logic;
    public bool birdIsAlive;

    public AudioSource jumpAudio;
    public AudioClip sfx1;
    public AudioSource deadAudio;
    public AudioClip deathClip;
    public AudioSource startAudio;
    public AudioClip startClip;

    public float baseGravity = 1.5f;

    void Awake()
    {
        if (!myRigidbody) myRigidbody = GetComponent<Rigidbody2D>();
        if (!jumpAudio) jumpAudio = GetComponent<AudioSource>();
        if (baseGravity <= 0f) baseGravity = Mathf.Max(1f, myRigidbody.gravityScale);
        EnterMenuState(); // no gravity until StartGame
    }

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        
        if (birdIsAlive && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            myRigidbody.linearVelocity = Vector2.up * flapJump;
            if (jumpAudio && sfx1) jumpAudio.PlayOneShot(sfx1);
        }

        if (!birdIsAlive) return;

        float y = transform.position.y;
        if (y < -12f || y > 12f)
            Die();
    }

    public void StartGame()
    {
        if (startAudio && startClip) startAudio.PlayOneShot(startClip);
        myRigidbody.simulated = true;
        myRigidbody.gravityScale = baseGravity;
        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        birdIsAlive = true;
    }

    public void EnterMenuState()
    {
        birdIsAlive = false;
        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        myRigidbody.simulated = false;  // stops gravity and collisions
        myRigidbody.gravityScale = 0f;
    }

    void OnCollisionEnter2D(Collision2D _)
    {
        if (birdIsAlive) Die();
    }

    void Die()
    {
        birdIsAlive = false;
        logic.gameOver();
        if (deadAudio && deathClip) deadAudio.PlayOneShot(deathClip);

        var ui = FindFirstObjectByType<UIController>();
        if (ui) ui.ShowGameOver();

        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        myRigidbody.simulated = false;
        myRigidbody.gravityScale = 0f;
    }
}