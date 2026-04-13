using UnityEngine;

public class BlockScript : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BallTag"))
        {
            Destroy(this.gameObject);
        }
    }
}
