using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 빈 오브젝트 GameManager에 붙인다.
// 시작할 때 고정 상품 + 랜덤 상품으로 장보기 목록을 뽑아 화면에 띄우고, 담으면 체크한다.
// 랜덤 후보는 장면에 있는 ShopItem의 Item Name에서 고른다.
public class ShoppingList : MonoBehaviour
{
    public string[] fixedItems = { "대파", "수박", "생선" };  // 항상 들어가는 상품
    public int randomCount = 2;                               // 랜덤으로 더 뽑을 개수
    public Text listText;                                     // 목록을 보여 줄 Legacy Text

    List<string> list = new List<string>();
    HashSet<string> done = new HashSet<string>();

    void Awake()
    {
        list.AddRange(fixedItems);

        List<string> pool = new List<string>();
        foreach (ShopItem item in FindObjectsByType<ShopItem>(FindObjectsSortMode.None))
            if (!list.Contains(item.itemName) && !pool.Contains(item.itemName))
                pool.Add(item.itemName);

        for (int i = 0; i < randomCount && pool.Count > 0; i++)
        {
            int r = Random.Range(0, pool.Count);
            list.Add(pool[r]);
            pool.RemoveAt(r);
        }
        Refresh();
    }

    // 목록에 있고 아직 안 담은 상품만 담을 수 있다.
    public bool Wants(string itemName)
    {
        return list.Contains(itemName) && !done.Contains(itemName);
    }

    public void Check(string itemName)
    {
        done.Add(itemName);
        Refresh();
    }

    void Refresh()
    {
        string s = "장보기 목록\n";
        foreach (string n in list)
            s += done.Contains(n) ? "<color=#9A9A9A>[V] " + n + "</color>\n" : "[  ] " + n + "\n";
        listText.text = s;
    }
}
