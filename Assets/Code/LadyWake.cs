using UnityEngine;
using UnityStandardAssets.Characters.ThirdPerson;

// 시식 아주머니에 붙인다. 처음엔 제자리에 있다가 주인공이 가까이 오면 따라오기 시작한다.
[RequireComponent(typeof(AICharacterControl))]
public class LadyWake : MonoBehaviour
{
    public float wakeDistance = 4f;

    AICharacterControl ai;
    Transform player;
    bool awake;

    void Start()
    {
        ai = GetComponent<AICharacterControl>();
        player = ai.target;      // Inspector에 넣어 둔 주인공을 기억해 두고
        ai.SetTarget(null);      // 처음엔 따라가지 않게 비운다
    }

    void Update()
    {
        if (awake || player == null) return;
        if (Vector3.Distance(transform.position, player.position) <= wakeDistance)
        {
            awake = true;
            ai.SetTarget(player);
        }
    }
}