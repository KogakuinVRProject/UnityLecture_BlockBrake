using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f;  //プレイヤーの移動スピード
    private Rigidbody rb;  
    void Start()
    {
        rb = GetComponent<Rigidbody>();  //プレイヤーのRigidbodyを取得
    }

    private void Update()
    {
    }
    void FixedUpdate()
    {
        //左右の入力で移動
        rb.linearVelocity = new Vector3(Input.GetAxisRaw("Horizontal") * speed, 0f, 0f);
    }
}
