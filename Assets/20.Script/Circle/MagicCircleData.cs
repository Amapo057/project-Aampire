using UnityEngine;
using UnityEngine.UI;

public enum MagicType{Flame, Thunder, Aqua}

[System.Serializable]
public class MagicCircleData
{
    // 마법진 이름
    public string magicName;
    // 마법진 실제 타입
    public MagicType type;
    // 마법진 이미지
    public Image magicCircleImage;
    // 마법진 오브젝트
    public GameObject magicCircleObject;
    // 마법진 터치 노드
    public RectTransform[] nodes;
}
