using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MagicCircleDrawer : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{

    // 마법진 경로 노드 배열
    [SerializeField] private RectTransform[] flameNodes;
    [SerializeField] private RectTransform[] thunderNodes;
    [SerializeField] private RectTransform[] AquaNodes;
    // 그려야할 마법진 비율
    [SerializeField] private float passRatio = 0.8f;
    // 디버그 텍스트
    [SerializeField] private TextMeshProUGUI debug1;
    [SerializeField] private TextMeshProUGUI debug2;
    [SerializeField] private ParticleSystem magicDrawEffect;
    [SerializeField] private Camera arCam;

    private float effectDistance = 1.15f;
    private bool[] visited;
    public int NodeCount{get; private set;}
    private RectTransform[] activeNode;

    void Awake()
    {
        int maxNodeLength = Mathf.Max(flameNodes.Length, thunderNodes.Length, AquaNodes.Length);
        visited = new bool[maxNodeLength];
        activeNode = flameNodes;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        debug2.text = "마법 대기";
        ResetNodes();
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
        if (NodeCount >= Mathf.CeilToInt(activeNode.Length * passRatio))
        {
            debug2.text = "마법 발동";
        }
    }

    private void CheckNodeHit(PointerEventData eventData)
    {
        for(int i = 0; i < activeNode.Length; i++)
        {
            if(visited[i]) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(activeNode[i], eventData.position, eventData.pressEventCamera))
            {
                visited[i] = true;
                NodeCount++;
            }
        }
    }

    public void ResetNodes()
    {
        NodeCount = 0;

        for (int i = 0; i < activeNode.Length; i++)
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
    void Update()
    {
        debug1.text = NodeCount.ToString();
    }
}
