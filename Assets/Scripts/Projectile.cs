using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float speed;
    private float damage;
    private Unit shooter; // Хто стріляв (щоб не влучити в себе)
    private int targetTeamId;

    public void Setup(Vector3 direction, float speed, float damage, Unit shooter)
    {
        this.speed = speed;
        this.damage = damage;
        this.shooter = shooter;
        this.targetTeamId = (shooter.teamId == 0) ? 1 : 0; // Ціль - протилежна команда

        // Знищити кулю через 3 секунди, якщо вона ні в кого не влучила (щоб не засмічувати пам'ять)
        Destroy(gameObject, 3f);
        
        // Повертаємо кулю в напрямку пострілу
        transform.forward = direction;
    }

    void Update()
    {
        // Летимо вперед
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ігноруємо того, хто стріляв
        if (shooter != null && other.gameObject == shooter.gameObject) return;

        // Перевіряємо, чи влучили в щось живе
        IDamageable target = other.GetComponent<IDamageable>();

        if (target != null)
        {
            // Перевіряємо, чи це ворог
            if (target.TeamId == targetTeamId)
            {
                target.TakeDamage(damage, shooter);
                Destroy(gameObject); // Знищуємо кулю після влучання
            }
        }
        // Можна додати: знищення при влучанні в землю/стіни
        else if (!other.isTrigger) // Якщо це не тригер (зона огляду), а твердий об'єкт
        {
             Destroy(gameObject);
        }
    }
}