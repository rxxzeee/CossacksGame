using UnityEngine;

public class Resource : MonoBehaviour, IInteractable
{
    public string resourceName = "Gold";
    public int amount = 1000;

    // Реалізація з інтерфейсу (автоматично повертає transform цього об'єкта)
    public new Transform transform => base.transform;
    public Collider collider => GetComponent<Collider>();

    public void Interact(Unit unit)
    {
        // Замість логу, ми кажемо юніту встановити цей ресурс як ціль
        unit.SetTarget(this);
    }
}