using UnityEngine;

public class Missile : MonoBehaviour
{
    public Vector3 direction = Vector3.zero;
    public float speed = 5;

    // Update is called once per frame
    void Update()
    {
        if (direction == Vector3.zero) return;
        transform.position += direction * speed * Time.deltaTime;
        if (gameObject != null)

        {
            Destroy(gameObject, 2f);
        }
    }
}