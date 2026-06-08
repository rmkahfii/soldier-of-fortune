using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] protected float damage;
    [Header("SFX")]
    [SerializeField] private AudioClip hitSound;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            collision.GetComponent<Health>().TakeDamage(damage);
            SoundManager.instance.PlaySound(hitSound);
        }
    }
}
