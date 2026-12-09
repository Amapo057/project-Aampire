using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI remainEnemeyText;
    [SerializeField] private int remainEnemy = 10;

    // Update is called once per frame
    void Update()
    {
        if(remainEnemy <= 0)
        {
            SceneManager.LoadScene("40.Clear");
        }
        remainEnemeyText.text = $"RemainEnemy: {remainEnemy}";
    }

    public void ReduceRemainEnemy()
    {
        remainEnemy--;
    }

}
