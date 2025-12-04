using System.Collections.Generic;
using UnityEngine;

public class BuildingGhost : MonoBehaviour
{
    // Список перешкод, які зараз "всередині" привида
    private List<Collider> obstacles = new List<Collider>();
    
    private Renderer[] renderers;
    private Material originalMat; // Щоб запам'ятати оригінальний матеріал
    
    // Колір помилки (напівпрозорий червоний)
    public Color errorColor = new Color(1f, 0f, 0f, 0.5f);
    // Колір успіху (напівпрозорий зелений)
    public Color validColor = new Color(0f, 1f, 0f, 0.5f);

    public bool CanBuild { get { return obstacles.Count == 0; } }

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        UpdateColor();
    }

    void UpdateColor()
    {
        Color targetColor = CanBuild ? validColor : errorColor;

        foreach (Renderer r in renderers)
        {
            // Увага: змінюємо колір матеріалу. 
            // Для URP/Standard шейдера це зазвичай "_BaseColor" або "_Color"
            r.material.color = targetColor;
        }
    }

    // Коли щось входить в зону будівництва
    private void OnTriggerEnter(Collider other)
    {
        // Ігноруємо землю (Terrain/Ground), бо на ній будувати МОЖНА
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground")) return;

        if (!obstacles.Contains(other))
        {
            obstacles.Add(other);
        }
    }

    // Коли щось виходить із зони
    private void OnTriggerExit(Collider other)
    {
        if (obstacles.Contains(other))
        {
            obstacles.Remove(other);
        }
    }
}