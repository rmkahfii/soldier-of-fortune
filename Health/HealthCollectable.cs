using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    [SerializeField] private float healthValue;
    [Header ("SFX")]
    [SerializeField] private AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.GetComponent<Health>().AddHeal(healthValue);
            SoundManager.instance.PlaySound(collectSound);
            gameObject.SetActive(false);
        }
    }
}
