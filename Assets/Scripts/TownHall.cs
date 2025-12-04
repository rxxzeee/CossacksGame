using System.Collections.Generic;
using UnityEngine;

public class TownHall : MonoBehaviour
{
    // Список всіх баз, щоб юніти знали, куди бігти
    public static List<TownHall> AllBases = new List<TownHall>();

    private void OnEnable() => AllBases.Add(this);
    private void OnDisable() => AllBases.Remove(this);
}