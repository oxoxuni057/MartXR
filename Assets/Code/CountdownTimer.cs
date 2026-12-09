using UnityEngine;
using UnityEngine.UI;

// GameManager에 붙인다. 5분에서 거꾸로 세고, 0:00이 되면 숫자만 멈춘다(게임은 계속).
// 계산대 ActivateTrigger(Trigger 모드)가 신호를 보내면 시간이 멈춘다(결제 성공).
public class CountdownTimer : MonoBehaviour
{
    public float seconds = 300f;        // 제한 시간
    public Text timeText;               // 남은 시간을 보여 줄 Legacy Text
    public float warnAt = 30f;          // 이 시간부터 빨간 글자

    float left;
    bool stopped;

    void Start()
    {
        left = seconds;
        Show();
    }

    void Update()
    {
        if (stopped) return;
        left -= Time.deltaTime;
        if (left <= 0f)
        {
            left = 0f;
            stopped = true;
        }
        Show();
    }

    void Show()
    {
        int s = Mathf.CeilToInt(left);
        timeText.text = (s / 60) + ":" + (s % 60).ToString("00");
        timeText.color = left <= warnAt ? Color.red : Color.black;
    }

    // 계산대에서 결제하면 시간을 멈춘다.
    void DoActivateTrigger()
    {
        stopped = true;
    }
}
