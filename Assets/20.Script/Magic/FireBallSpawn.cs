using UnityEngine;

public class FireBallSpawn : MonoBehaviour
{
   [SerializeField] GameObject fireballEffect;
   [SerializeField] private Camera arCame;
   public void SpawnEffect()
    {
        Vector3 effectPosition = arCame.ScreenToWorldPoint(new Vector3(Screen.width/2, Screen.height/2, 0.3f));
        GameObject obj = Instantiate(fireballEffect, effectPosition, arCame.transform.rotation);
    }
}