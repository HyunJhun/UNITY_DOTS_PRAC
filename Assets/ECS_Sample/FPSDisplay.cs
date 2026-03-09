using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;

    // 업데이트 주기 (너무 자주 바꾸면 숫자가 너무 빠르게 바뀌어서 읽기 어려움)
    private float updateInterval = 0.5f;
    private float timer;
    private int frameCount;
    private float fps;

    private void Update()
    {
        frameCount++;
        timer += Time.deltaTime;

        if (timer >= updateInterval)
        {
            fps = frameCount / timer;
            fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";

            // 초기화
            frameCount = 0;
            timer = 0f;
        }
    }
}