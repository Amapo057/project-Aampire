using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Image hpImage;
    public EnemyCount  enemyCount;
    private int currentHp;
    private int MaxHp = 10;

    void Start()
    {
        currentHp = MaxHp;
    }
    void Update()
    {
        if(hpImage != null)
        {
            hpImage.fillAmount = (float)currentHp / MaxHp;
        }
        if(currentHp <= 0)
        {
            enemyCount.ReduceRemainEnemy();
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
    }

    
}
