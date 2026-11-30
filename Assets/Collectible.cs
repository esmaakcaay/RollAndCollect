
using UnityEngine;

public class Collectible : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(30 * Time.deltaTime,
                         60 * Time.deltaTime,
                         30 * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            gameObject.SetActive(false);

            FindFirstObjectByType<GameManagerr>().AddScore();

            Destroy(gameObject);
        }
    }
}
