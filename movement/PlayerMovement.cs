// Portfolio demo version
// Full version available for freelance work
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontalimput * playervelocidade, Time.deltaTime);
    }
}
