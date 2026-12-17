using UnityEngine;
//openai
public class ForceBumper : MonoBehaviour
{
    public float launchForce = 20f;
    public float upwardForce = 2f;

    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player =
            collision.collider.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();

        if (playerRb == null || playerRb.isKinematic)
            return;

        Vector3 direction =
            playerRb.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        direction.Normalize();

        // Pylon hit sound
        if (GameManager1.Instance != null)
            GameManager1.Instance.PlayPylonHitSfx();

        player.ApplyKnockback(direction, launchForce);

        playerRb.AddForce(
            Vector3.up * upwardForce,
            ForceMode.Impulse
        );
    }
}