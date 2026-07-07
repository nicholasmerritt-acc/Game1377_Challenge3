using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public bool GameOver;
    [SerializeField] private int topBound = 13;
    private Rigidbody playerRb;

    [Header("Forces")]
    [SerializeField] private int initialForce = 5;
    [SerializeField] private float floatForce;
    [SerializeField] private float bounceForce;
    [SerializeField] private float gravityModifier = 1.5f;

    [Header("Effects")]
    public InputAction FloatAction;
    public ParticleSystem ExplosionParticle;
    public ParticleSystem FireworksParticle;

    [Header("Audio")]
    [SerializeField] private float audioDuration = 1.0f;
    private AudioSource playerAudio;
    public AudioClip MoneySound;
    public AudioClip ExplodeSound;
    public AudioClip BounceSound;


    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerAudio = GetComponent<AudioSource>();
        FloatAction.Enable();

        playerRb = GetComponent<Rigidbody>();
        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * initialForce, ForceMode.Impulse);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // While space is pressed and player is low enough, float up
        if (FloatAction.IsPressed() && !GameOver && transform.position.y < topBound)
        {
            playerRb.AddForce(Vector3.up * floatForce);
        }
        if (transform.position.y > topBound)
        {
            transform.position = new Vector3(transform.position.x, topBound, transform.position.z);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (GameOver)
        {
            return;
        }

        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            ExplosionParticle.Play();
            playerAudio.PlayOneShot(ExplodeSound, audioDuration);
            GameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        } 

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            FireworksParticle.Play();
            playerAudio.PlayOneShot(MoneySound, audioDuration);
            Destroy(other.gameObject);

        } 
        // if player collides with ground, bounce upwards
        else if (other.gameObject.CompareTag("Ground"))
        {
            playerRb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);
            playerAudio.PlayOneShot(BounceSound, audioDuration);
        }

    }

}
