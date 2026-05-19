using UnityEngine;

public class CheckGround : MonoBehaviour
{
    public bool isGrounded;

    [SerializeField] LayerMask _whatIsGround;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if ((_whatIsGround.value & (1 << collision.gameObject.layer)) != 0)
        {
            isGrounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if ((_whatIsGround.value & (1 << collision.gameObject.layer)) != 0)
        {
            isGrounded = false;
        }
    }
}
