
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallReset : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -5)
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }
    }
}
