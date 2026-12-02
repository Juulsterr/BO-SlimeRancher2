using UnityEngine;
using TMPro;

public class DayNightTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI clockText;
    [SerializeField] private float startMinutes = 14f;
    [SerializeField] private float startSeconds = 24f;

    void Start()
    {

    }

    void Update()
    {
        startSeconds += Time.deltaTime;
        clockText.text = Mathf.Floor(startMinutes).ToString() + ":" + Mathf.Floor(startSeconds).ToString("00");
        MinuteCheck();
    }

private void MinuteCheck()
    {
        if (startSeconds >= 60f)
        {
            startMinutes += 1f;
            startSeconds = 0f;
        }
    }
}

