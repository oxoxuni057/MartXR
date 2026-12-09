using UnityEngine;
using UnityStandardAssets.Utility;

// 상품마다 붙인다. 담기면 Follow Target을 켜서 줄 끝을 따라가게 한다.
[RequireComponent(typeof(FollowTarget))]
public class ShopItem : MonoBehaviour
{
    public string itemName = "상품";
    [HideInInspector] public bool picked;
    [HideInInspector] public FollowTarget follow;

    void Awake()
    {
        follow = GetComponent<FollowTarget>();
        follow.enabled = false; // 담기기 전에는 꺼 둔다
    }

    public void OnPicked(Transform leader)
    {
        picked = true;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
        follow.target = leader;
        follow.enabled = true;
    }
}