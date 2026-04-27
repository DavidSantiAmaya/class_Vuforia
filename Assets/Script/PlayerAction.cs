using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    public Rigidbody PlayerRd;
    public float Jumpforce = 0.0005f;

    public void Jump()
    {
        if (IsGrounded())
        {
            PlayerRd.AddForce(Vector3.up * Jumpforce, ForceMode.Impulse);
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}
