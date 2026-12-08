using UnityEngine;
using UnityEngine.SocialPlatforms;

public class FloatingMove : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    // 출렁이는 위아래 폭
    [SerializeField] private float floatAmplitude = 0.2f;
    // 출렁이는 속도
    [SerializeField] private float floatSpeed = 2.5f;

    private float localY;
    private float phaseOffset;

    void Awake()
    {
        localY = visualRoot.localPosition.y;
        // 사인 한주기인 2pi를 최대값으로 두어 한 주기 중 랜덤한 값 배정
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
        
    }

    // Update is called once per frame
    void Update()
    {
        // 사인 사용해 더할 값 계산
        float offsetY = Mathf.Sin(Time.time * floatSpeed + phaseOffset) * floatAmplitude;
        // 현재 로컬 포지션 받기
        Vector3 pos = visualRoot.localPosition;
        // 현재 y에 계산된 더할 y 더해 저장
        pos.y = localY + offsetY;
        // 최종 목표 Y로 이동
        visualRoot.localPosition = pos;
        
    }
}
