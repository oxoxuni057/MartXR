using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// 주인공(XR Origin (XR Rig))에 붙인다.
// 상품을 잡았다 놓으면 담고(XR), pickupRange가 0보다 크면 닿기만 해도 담는다(PC 3인칭 때 방식).
// 담은 뒤에는 주인공이 걸어간 길을 기록해 그 길 위에 상품을 일정 간격으로 놓는다.
// 상품을 실제로 옮기는 일은 각 상품의 Follow Target이 맡는다.
public class ShoppingTrail : MonoBehaviour
{
    public float pickupRange = 1.2f;  // 이 거리 안으로 닿으면 담긴다
    public float spacing = 1.5f;      // 길 위에서 상품 사이 간격
    public float recordStep = 0.2f;   // 걸어간 길을 기록하는 간격
    public float followSpeed = 8f;    // 자기 자리로 미끄러져 가는 속도
    public float itemHeight = 0.5f;   // 따라올 때 바닥에서의 높이
    public ShoppingList shoppingList;
    public bool bounce = true;        // 통통 튀기 켜기/끄기
    public float bounceHeight = 0.3f;
    public float bounceSpeed = 10f;
    

    public List<ShopItem> items = new List<ShopItem>();
    List<Vector3> path = new List<Vector3>();  // 걸어간 길 (최근 위치가 맨 앞)
    ShopItem[] allItems;

    void Start()
    {
        allItems = FindObjectsByType<ShopItem>(FindObjectsSortMode.None);
        path.Add(Flat(transform.position));

        // XR: 상품의 XR Grab Interactable에 '놓으면(Select Exited) 담기'를 연결한다.
        foreach (ShopItem item in allItems)
        {
            XRGrabInteractable grab = item.GetComponent<XRGrabInteractable>();
            if (grab == null) continue;
            ShopItem it = item;
            grab.selectExited.AddListener(args => Pick(it));
        }
    }

    void Update()
    {
        RecordPath();
        CheckPickup();
        UpdateOffsets();
    }

    Vector3 Flat(Vector3 p)
    {
        p.y = 0f;
        return p;
    }

    // 일정 거리를 걸을 때마다 위치를 기록하고, 필요 없는 오래된 길은 지운다.
    void RecordPath()
    {
        Vector3 p = Flat(transform.position);
        if (Vector3.Distance(p, path[0]) < recordStep) return;

        path.Insert(0, p);
        float need = spacing * (items.Count + 2);
        float len = 0f;
        for (int i = 1; i < path.Count; i++)
        {
            len += Vector3.Distance(path[i - 1], path[i]);
            if (len > need)
            {
                path.RemoveRange(i + 1, path.Count - i - 1);
                break;
            }
        }
    }

    // 주인공에게서 길을 따라 dist만큼 뒤에 있는 지점
    Vector3 PointOnPath(float dist)
    {
        Vector3 prev = Flat(transform.position);
        foreach (Vector3 p in path)
        {
            float d = Vector3.Distance(prev, p);
            if (d > 0f && d >= dist) return Vector3.Lerp(prev, p, dist / d);
            dist -= d;
            prev = p;
        }
        return prev - transform.forward * dist;  // 길이 아직 짧으면 뒤쪽으로 연장
    }

    // 주인공 가까이 닿은 상품을 담는다. 매대 위 상품도 옆에 서면 닿도록 높이는 무시한다.
    void CheckPickup()
    {
        if (pickupRange <= 0f) return;  // 0이면 닿기 담기를 끈다 (XR은 잡아서 담기)
        foreach (ShopItem item in allItems)
        {
            Vector3 d = item.transform.position - transform.position;
            d.y = 0f;
            if (d.magnitude <= pickupRange) Pick(item);
        }
    }

    // 상품 하나를 행렬에 담는다. 목록에 없거나 이미 담은 상품은 무시한다.
    public void Pick(ShopItem item)
    {
        if (item.picked || !item.enabled) return;
        if (shoppingList != null && !shoppingList.Wants(item.itemName)) return;
        item.OnPicked(transform);
        items.Add(item);
        if (shoppingList != null) shoppingList.Check(item.itemName);
    }

    // 각 상품의 Follow Target offset을 '길 위 자기 자리'로 맞춘다.
    void UpdateOffsets()
    {
        for (int i = 0; i < items.Count; i++)
        {
            ShopItem item = items[i];
            Vector3 spot = PointOnPath(spacing * (i + 1));
            float hop = bounce ? Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed + i)) * bounceHeight : 0f;
            spot.y = itemHeight + hop;

            Vector3 desired = spot - transform.position;
            Vector3 current = item.transform.position - transform.position;
            item.follow.offset = Vector3.Lerp(current, desired, followSpeed * Time.deltaTime);
        }
    }
     
    // 계산대 ActivateTrigger(Trigger 모드)가 보내는 신호를 받아 따라오던 행렬을 없앤다.
    void DoActivateTrigger()
    {
        foreach (ShopItem item in items) item.gameObject.SetActive(false);
        items.Clear();
    }
}