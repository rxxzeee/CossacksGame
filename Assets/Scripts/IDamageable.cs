using UnityEngine;

public interface IDamageable
{
    int TeamId {get;} //0 - player 1 - enemy
    float Health {get;}
    void TakeDamage(float amount, Unit attacker);
    Transform transform {get;} // to find target
}
