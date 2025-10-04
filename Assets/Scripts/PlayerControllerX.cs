using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class PlayerControllerX : MonoBehaviour
{
    public bool gameOver;
    public float upperLimit = 5.0f; // You can tweak this value
    private bool isLowEnough;
 
 
    public float floatForce;
    private float gravityModifier = 1.5f;
    private Rigidbody playerRb;
 
    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;
 
    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;
    public AudioClip bounceSound; // ← add this at the top
 
 
    // Start is called before the first frame update
    void Start()
    {
        // Get components first and check for null
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();
        
        if (playerRb == null)
        {
            Debug.LogError("Rigidbody component is missing on " + gameObject.name);
            return;
        }
        
        Physics.gravity *= gravityModifier;
 
        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);
 
    }
 
    // Update is called once per frame
    void Update()
    {
        isLowEnough = transform.position.y < upperLimit;
        // While space is pressed and player is low enough, float up
        if (Input.GetKey(KeyCode.Space) && !gameOver && isLowEnough)
        {
            // Remove bounce sound from here - it should only play when bouncing off ground
            playerRb.AddForce(Vector3.up * floatForce);
            playerAudio.PlayOneShot(bounceSound, 0.3f);
        }
        if (transform.position.y > upperLimit)
        {
            // Optional: Zero out upward velocity
            playerRb.velocity = new Vector3(playerRb.velocity.x, 0, playerRb.velocity.z);
 
            // Optional: Clamp the position
            transform.position = new Vector3(transform.position.x, upperLimit, transform.position.z);
        }
        
 
        
    }
 
    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        }
 
        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            fireworksParticle.transform.position = transform.position;
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 3.0f);
            Destroy(other.gameObject);
 
        }
        else if (other.gameObject.CompareTag("Ground") && !gameOver)
        {
            // Give an upward bounce force
            playerRb.AddForce(Vector3.up * floatForce, ForceMode.Impulse);
 
            // Play bounce sound when hitting the ground
            if (bounceSound != null && playerAudio != null)
            {
                
            }
        }
 
 
    }
 
}