using UnityEngine;

public class InputDebugger : MonoBehaviour
{
    void Update()
    {
        // Detecta qualquer tecla apertada
        if (Input.anyKeyDown)
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    Debug.Log("Tecla pressionada: " + key);
                }
            }
        }
    }
}