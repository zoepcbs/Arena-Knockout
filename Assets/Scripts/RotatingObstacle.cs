
using UnityEngine;
using UnityEngine.InputSystem;
//OPENAI
public class RotatingObstacle : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public bool isActive = true;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

   

    void FixedUpdate()
    {
        if (!isActive)
            return;

        Quaternion rotation = Quaternion.Euler(
            0f,
            rotationSpeed * Time.fixedDeltaTime,
            0f
        );

        if (rb != null)
        {
            rb.MoveRotation(rb.rotation * rotation);
        }
        else
        {
            transform.rotation *= rotation;
        }
    }
}