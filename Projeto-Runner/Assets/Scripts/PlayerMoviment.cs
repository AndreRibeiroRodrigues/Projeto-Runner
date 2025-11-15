using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMoviment : MonoBehaviour
{

    bool alive = true;
    public float speed = 5;
    public Rigidbody rb;
    float horizontalInput;
    float jumpInput;
    public float horizontalMultiplier = 2;


    private void FixedUpdate()
    {
        if (!alive) return;
        Vector3 forwardMove = transform.forward * speed * Time.fixedDeltaTime;
        Vector3 horizotalMove = transform.right * horizontalInput * speed * Time.fixedDeltaTime * horizontalMultiplier;
        Vector3 jumpMove = Vector3.up * jumpInput * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + forwardMove + horizotalMove + jumpMove);

    }


    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        jumpInput = Input.GetAxis("Jump");
        if(transform.position.y < -5)
        {
            Die();
        }
    }
    public void Die()
    {
        alive = false;
        GameManager.instance.GameOver();
    }

    // void Restart()
    // {
    //     SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    // }
}
