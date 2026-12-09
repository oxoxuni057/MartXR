using UnityEngine;

// 수박에 붙인다. 주인공이 가까이 오면 그때부터 굴러떨어지게 한다.
public class WatermelonRoll : MonoBehaviour
{
    public float triggerDistance = 4f;               // 주인공이 이 거리 안에 오면 출발
    public Vector3 push = new Vector3(-1f, 0f, 0f);  // 출발할 때 통로 쪽으로 살짝 미는 힘

    Rigidbody rb;
    ShopItem item;
    Transform player;
    bool started;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        item = GetComponent<ShopItem>();
        rb.isKinematic = true;  // 출발 전에는 경사대 위에 가만히 있는다
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (started || player == null || item.picked) return;
        if (Vector3.Distance(player.position, transform.position) <= triggerDistance)
        {
            started = true;
            rb.isKinematic = false;
            rb.AddForce(push, ForceMode.VelocityChange);
        }
    }
}
