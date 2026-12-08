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
        ResetNodes();
    }

    public void OnDrag(PointerEventData eventData)
    {
        ResetNodes();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetNodes();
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

    private void ResetNodes()
    {
        NodeCount = 0;

        for (int i = 0; i < activeNode.Length; i++)
        {
            visited[i] = false;
        }
    }
    void Update()
    {
        debug1.text = NodeCount.ToString();
    }
}
