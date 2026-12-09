using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MagicCircleDrawer : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    // 그려야할 마법진 비율
    [SerializeField] private float passRatio = 0.7f;
    // 디버그 텍스트
    [SerializeField] private ParticleSystem magicDrawEffect;
    [SerializeField] private Camera arCam;
    [SerializeField] private FireBallSpawn fireBallSpawn;

    private float effectDistance = 1.3f;
    private bool[] visited;
    public int NodeCount{get; private set;}
    private MagicCircleData activeCircle;

    void Awake()
    {
        // int maxNodeLength = Mathf.Max(flameNodes.Length, thunderNodes.Length, AquaNodes.Length);
        // 최대 길이 제한
        visited = new bool[38];
        magicDrawEffect.Stop();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // debug2.text = "마법 대기";
        CheckNodeHit(eventData);
        MoveEffect(eventData.position);
        magicDrawEffect.Play();
    }

    public void OnDrag(PointerEventData eventData)
    {
        CheckNodeHit(eventData);
        MoveEffect(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        magicDrawEffect.Stop();
        // 노드 길이에 통과 비율을 곱해 정수로 변환 후 크기 비교
        if (NodeCount >= Mathf.CeilToInt(activeCircle.nodes.Length * passRatio))
        {
            // debug2.text = "마법 발동";
            fireBallSpawn.SpawnEffect();
            ResetNodes();
        }
    }

    private void CheckNodeHit(PointerEventData eventData)
    {
        for(int i = 0; i < activeCircle.nodes.Length; i++)
        {
            if(visited[i]) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(activeCircle.nodes[i], eventData.position, eventData.pressEventCamera))
            {
                visited[i] = true;
                NodeCount++;
            }
        }
    }

    public void ResetNodes()
    {
        NodeCount = 0;

        for (int i = 0; i < activeCircle.nodes.Length; i++)
        {
            visited[i] = false;
        }
    }

    // eventData.position으로 터치 좌표 받아 파티클 이동
    private void MoveEffect(Vector2 screenPos)
    {
        Vector3 targetScreenPos = new Vector3(screenPos.x, screenPos.y, effectDistance);
        magicDrawEffect.transform.position = arCam.ScreenToWorldPoint(targetScreenPos);
    }
    // void Update()
    // {
    //     debug1.text = NodeCount.ToString();
    // }

    public void SetActiveCircle(MagicCircleData targetCircle)
    {
        activeCircle = targetCircle;
    }
}
