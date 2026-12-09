using UnityEngine;

public class MagicCircleChanger : MonoBehaviour
{
    [SerializeField] private MagicCircleData[] magicCirlces;
    [SerializeField] private MagicCircleDrawer drawer;

    public MagicCircleData ActiveCircle{get; private set;}

    void Start()
    {
        ChangeToFlame();
    }

    public void ChangeToFlame()
    {
        if(ActiveCircle != null && ActiveCircle.type == MagicType.Flame) return;

        for(int i = 0; i < magicCirlces.Length; i++)
        {
            magicCirlces[i].magicCircleObject.SetActive(magicCirlces[i].type == MagicType.Flame);
            if(magicCirlces[i].type == MagicType.Flame)
            {
                ActiveCircle = magicCirlces[i];
            }
        }
        if(drawer != null)
        {
            drawer.SetActiveCircle(ActiveCircle);
        }
    }
    public void ChangeToThunder()
    {
        if(ActiveCircle != null && ActiveCircle.type == MagicType.Thunder) return;

        for(int i = 0; i < magicCirlces.Length; i++)
        {
            magicCirlces[i].magicCircleObject.SetActive(magicCirlces[i].type == MagicType.Thunder);
            if(magicCirlces[i].type == MagicType.Thunder)
            {
                ActiveCircle = magicCirlces[i];
            }
        }
        if(drawer != null)
        {
            drawer.SetActiveCircle(ActiveCircle);
        }
    }
    public void ChangeToAqua()
    {
        if(ActiveCircle != null && ActiveCircle.type == MagicType.Aqua) return;

        for(int i = 0; i < magicCirlces.Length; i++)
        {
            magicCirlces[i].magicCircleObject.SetActive(magicCirlces[i].type == MagicType.Aqua);
            if(magicCirlces[i].type == MagicType.Aqua)
            {
                ActiveCircle = magicCirlces[i];
            }
        }
        if(drawer != null)
        {
            drawer.SetActiveCircle(ActiveCircle);
        }
    }

    
}
