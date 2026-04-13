using UnityEngine;

public class BallScript : MonoBehaviour
{
    private float ballspeed;
    [SerializeField] private Vector3 firstForce = new Vector3(5.0f, 8.0f, 0f);
    private Rigidbody rb;
    void Start()
    {
        //ボールのRigidbodyを取得
        rb = GetComponent<Rigidbody>();

        // 最初に力を加えてボールを動かす
        rb.AddForce(firstForce, ForceMode.Impulse);
        ballspeed = firstForce.magnitude;
    }
    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude < ballspeed)//もしも減速した場合
        {
            //速さだけ元に戻す
            rb.linearVelocity = rb.linearVelocity.normalized * ballspeed;
        }
    }
}
