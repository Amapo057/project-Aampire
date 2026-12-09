using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrystalHp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField]private int Hp = 15;
    private void OnTriggerEnter(Collider other)
    {
        // 상위 리지드바드 검색
        Rigidbody targetRb = other.attachedRigidbody;
        if(targetRb != null && targetRb.CompareTag("Enemy"))
        {
            if(targetRb.TryGetComponent<Enemy>(out var enemy))
            {
                Destroy(enemy.gameObject);
            }
            Hp--;
        }
    }
    void Update()
    {
        if(Hp <= 0)
        {
            SceneManager.LoadScene("30.Fail");
        }
        hpText.text = $"Player HP: {Hp}";
    }
}
