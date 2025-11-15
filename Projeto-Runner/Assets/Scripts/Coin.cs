using UnityEngine;

public class Coin : MonoBehaviour
{
    public float turnspeed = 90f;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[COIN] Trigger com: " + other.gameObject.name + " | Tag: " + other.tag);
        // Debug.Log("[COIN] Algo entrou no trigger: " + other.gameObject.name);

        // // Se bater em obstáculo, destruir moeda
        if (other.gameObject.GetComponent<Obstacle>() != null)
        {
            Debug.Log("[COIN] Colidiu com Obstáculo, destruindo moeda.");
            Destroy(gameObject);
            return;
        }

        // Usar TAG em vez de name
        if (!other.CompareTag("Player"))
        {
            Debug.Log("[COIN] Não é o Player, saindo...");
            return;
        }
        
        if (other.CompareTag("Player"))
        {
        Debug.Log("[COIN] Player pegou a moeda!");
            GameManager.instance.IncrementScore();
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, turnspeed * Time.deltaTime);
    }
}
