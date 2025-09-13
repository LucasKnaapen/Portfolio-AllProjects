using UnityEngine;

public class PipeMove11 : MonoBehaviour
{
    public float speed = 0.5f;  // slower pipe movement

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -10)
        {
            Destroy(gameObject);
        }
    }
}
