using UnityEngine;

// 입구에 붙인다. 주인공이 가까이 오면 문 두 짝이 양옆으로 열린다.
public class AutoDoor : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;
    public float openDistance = 3f;
    public float slide = 2f;
    public float speed = 3f;

    Transform player;
    Vector3 leftClosed, rightClosed;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        leftClosed = leftDoor.localPosition;
        rightClosed = rightDoor.localPosition;
    }

    void Update()
    {
        bool open = Vector3.Distance(player.position, transform.position) <= openDistance;
        Vector3 leftTarget = leftClosed + (open ? Vector3.left * slide : Vector3.zero);
        Vector3 rightTarget = rightClosed + (open ? Vector3.right * slide : Vector3.zero);
        leftDoor.localPosition = Vector3.MoveTowards(leftDoor.localPosition, leftTarget, speed * Time.deltaTime);
        rightDoor.localPosition = Vector3.MoveTowards(rightDoor.localPosition, rightTarget, speed * Time.deltaTime);
    }
}