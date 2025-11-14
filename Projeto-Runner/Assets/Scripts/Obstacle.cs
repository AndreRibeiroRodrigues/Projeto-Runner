using UnityEngine;

public class Obstacle : MonoBehaviour
{
    PlayerMoviment playerMoviment;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMoviment = GameObject.FindObjectOfType<PlayerMoviment>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.name == "Player")
        {
            playerMoviment.Die();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
