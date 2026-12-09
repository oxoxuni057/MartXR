using UnityEngine;

// 조명에 붙인다. 불규칙하게 어두워졌다 밝아지며 '어딘가 이상한 마트' 느낌을 낸다.
[RequireComponent(typeof(Light))]
public class FlickerLight : MonoBehaviour
{
    public float minWait = 0.05f;      // 깜빡임 사이 최소 간격(초)
    public float maxWait = 0.6f;       // 최대 간격(초)
    public float dimIntensity = 0.2f;  // 어두워질 때 밝기

    Light lt;
    float baseIntensity;
    float timer;

    void Start()
    {
        lt = GetComponent<Light>();
        baseIntensity = lt.intensity;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        lt.intensity = lt.intensity > dimIntensity ? dimIntensity : baseIntensity;
        timer = Random.Range(minWait, maxWait);
    }
}