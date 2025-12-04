using UnityEngine;

public interface IInteractable
{
    Transform transform {get;}
    Collider collider {get;}
   void Interact(Unit unit);
}
