using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;  // new!

public class PlayerMovement : MonoBehaviour
{
    bool alive = true;
    public float speed = 5;
    [SerializeField] Rigidbody rb;
    public float speedIncreasePerPoint = 0.1f;
    [SerializeField] float jumpForce = 400f;
    [SerializeField] LayerMask groundMask;

    float horizontalInput;
    [SerializeField] float horizontalMultiplier = 2;

    void Jump() {
        float height = GetComponent<Collider>().bounds.size.y;
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, (height/2)+0.1f,groundMask);
        
        if(isGrounded) {
            rb.AddForce(Vector3.up * jumpForce);
        }
    }

    private void FixedUpdate() {
        if(!alive) return;

        Vector3 forwardMove = transform.forward * speed * Time.fixedDeltaTime;
        Vector3 horizontalMove = transform.right * horizontalInput * speed * Time.fixedDeltaTime * horizontalMultiplier;
        rb.MovePosition(rb.position + forwardMove + horizontalMove);
    }

    private void Update() {
        horizontalInput = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1;

        if (transform.position.y < -5) {
            Die();
        }

        if(Keyboard.current.spaceKey.isPressed) {
            Jump();
        }
    }

    public void Die () {
        alive = false;
        Invoke("Restart", 2);
    }

    void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

