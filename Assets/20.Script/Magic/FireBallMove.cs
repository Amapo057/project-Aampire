using UnityEngine;


public class FireBallMove : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 10;
    [SerializeField] private ParticleSystem impactEffect;

    private Rigidbody rb;
    private bool isHit;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Vector3 dir = transform.forward + Vector3.up * 0.1f;
        rb.AddForce(dir * speed, ForceMode.Impulse);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(isHit) return;
        isHit = true;
        // 상위 리지드바드 검색
        Rigidbody targetRb = other.attachedRigidbody;
        if(targetRb != null && targetRb.CompareTag("Enemy"))
        {
            if(targetRb.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.TakeDamage(damage);
            }
        }
        // 충돌 임펙트가 충분히 나올 수 잇도록 분리후 파괴
        if(impactEffect != null)
        {
            impactEffect.transform.SetParent(null);
            impactEffect.Play();
            Destroy(impactEffect.gameObject, 1.5f);
        }
        Destroy(gameObject);
    }
}
