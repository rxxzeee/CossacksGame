using UnityEngine;

public class Building : MonoBehaviour, IInteractable
{
    [Header("Stats")]
    public float maxHealth = 1000f;
    public float currentHealth = 0f;
    public bool isFinished = false;

    [Header("Visuals")]
    // 0.0 = повністю над землею
    // 0.5 = наполовину під землею
    // 0.8 = майже повністю під землею
    [Range(0f, 1f)] 
    public float visualBurrowDepth = 0.5f; // <--- ЗМІНИЛИ ТУТ (було хардкод 0.8)

    private float finalYPosition; 
    public new Transform transform => base.transform;
    public Collider collider => GetComponent<Collider>();
    public Renderer myRenderer; 
    public Color defaultColor = Color.red; // Або який там у тебе колір казарми
    public Color selectedColor = Color.yellow;

    public HealthBar healthBar;

    private void Start()
    {
        finalYPosition = transform.position.y;
        myRenderer = GetComponentInChildren<Renderer>();

        if (!isFinished)
        {
            currentHealth = 1f;
            UpdateVisuals();
        }
        else
        {
            currentHealth = maxHealth;
        }
    }

    public void Interact(Unit unit)
    {
        if (!isFinished)
        {
            unit.SetState(UnitState.MoveToBuild, this);
        }
    }

    public void Construct(float amount)
    {
        if (isFinished) return;

        currentHealth += amount;
        UpdateVisuals();
        if (healthBar != null) healthBar.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
            isFinished = true;
            OnFinished();
        }
    }

    void UpdateVisuals()
    {
        float progress = currentHealth / maxHealth;
        float buildingHeight = transform.localScale.y;

        // Використовуємо нашу нову змінну visualBurrowDepth
        float startY = finalYPosition - (buildingHeight * visualBurrowDepth); 
        float newY = Mathf.Lerp(startY, finalYPosition, progress);

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnFinished()
    {
        Debug.Log("Будівництво завершено!");
        transform.position = new Vector3(transform.position.x, finalYPosition, transform.position.z);

        // --- ДОДАЙ ЦЕ ---
        // Якщо ця будівля була виділена під час будівництва - оновлюємо меню
        // Але спочатку треба перевірити, чи це ми зараз виділені (через UIManager)
        
    }
    public void Select()
    {
        // Тут ми потім увімкнемо UI
        Debug.Log($"Будівлю {name} обрано!");
        // myRenderer.material.color = selectedColor; // (Опціонально підсвітити)
        
        // --- МАГІЯ UI ---
        // Знаходимо наш UI Manager і кажемо йому: "Покажи меню для цієї будівлі"
        UIManager.instance.ShowBuildingMenu(this); 
    }

    public void Deselect()
    {
        // myRenderer.material.color = defaultColor;
        // Ховаємо меню
    }

    public void TakeDamage(float amount, Unit attacker)
    {
        // Будівлі просто втрачають HP (можна додати ефект вогню пізніше)
        currentHealth -= amount;
        Debug.Log($"Будівля {name} атакована! HP: {currentHealth}");
        
        if (healthBar != null) healthBar.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Destroy(gameObject); // Або анімація руйнування
        }
    }
    
    // Також додай TeamId, якщо інтерфейс цього вимагає
    public int TeamId => 0; // Будівлі поки нейтральні або свої
    public float Health => currentHealth;
}