using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// 1. ОСЬ ЦЕ ВИЗНАЧЕННЯ БУЛО ВІДСУТНЄ
public enum UnitState
{
    Idle,
    Moving,
    MoveToInteract,
    Gathering,
    ReturningToBase,
    MoveToBuild,
    Building,
    Attacking // Додав новий стан для бою
}

public enum AttackType
{
    Melee,
    Ranged
}

// 2. Клас реалізує інтерфейси для отримання шкоди та взаємодії
public class Unit : MonoBehaviour, IDamageable, IInteractable
{
    public static List<Unit> AllUnits = new List<Unit>();

    [Header("Team & Health")]
    public int teamId = 0; // 0 = Гравець, 1 = Ворог
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Stats")]
    public float interactionRange = 3.0f;
    public float attackDamage = 10f;
    public float attackSpeed = 1.5f;

    [Header("Economy Stats")]
    public int carryCapacity = 10;
    public float workSpeed = 1.0f;
    public float buildPower = 50f;

    [Header("Debug Info")]
    public UnitState currentState = UnitState.Idle;
    public int currentResourceAmount = 0;

    [Header("AI Settings")]
    public float detectionRange = 10f; 
    public LayerMask unitLayer;

    [Header("UI")]
    public HealthBar healthBar; // Перетягни сюди HealthBarCanvas

    [Header("Combat Type")]
    public AttackType attackType = AttackType.Melee;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 20f;
    
    // --- Реалізація інтерфейсів ---
    public int TeamId => teamId;
    public float Health => currentHealth;
    public new Transform transform => base.transform; 
    public Collider collider => GetComponent<Collider>();
    // ------------------------------

    private NavMeshAgent agent;
    private Renderer myRenderer;
    private IInteractable currentTarget; 
    private TownHall nearestBase;

    public Color defaultColor = Color.white;
    public Color selectedColor = Color.green;

    private void OnEnable() => AllUnits.Add(this);
    private void OnDisable() => AllUnits.Remove(this);

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        myRenderer = GetComponent<Renderer>();
        currentHealth = maxHealth;

        // Фарбуємо ворогів у червоний
        if (teamId == 1)
        {
            myRenderer.material.color = Color.red;
            defaultColor = Color.red;
            selectedColor = new Color(1f, 0.5f, 0.5f);
        }
        else
        {
            Deselect();
        }
        
        StartCoroutine(DetectionRoutine());
    }

    private void Update()
    {
        switch (currentState)
        {
            case UnitState.MoveToInteract:
                HandleMoveToTarget(UnitState.Gathering); // За замовчуванням Gathering, але DecideAction змінить це
                break;

            case UnitState.MoveToBuild:
                HandleMoveToTarget(UnitState.Building);
                break;

            case UnitState.ReturningToBase:
                HandleReturnToBase();
                break;
        }
    }

    // --- ЛОГІКА РУХУ ДО ЦІЛІ ---
    void HandleMoveToTarget(UnitState nextState)
    {
        if (currentTarget == null || currentTarget.transform == null) 
        { 
            SetState(UnitState.Idle); return; 
        }

        agent.SetDestination(currentTarget.transform.position);

        // Рахуємо дистанцію, ігноруючи висоту (Y)
        Vector3 targetPoint = currentTarget.transform.position;
        
        // Якщо ціль має колайдер, беремо найближчу точку на ньому
        if (currentTarget is MonoBehaviour mb)
        {
             Collider col = mb.GetComponent<Collider>();
             if(col) targetPoint = col.ClosestPoint(transform.position);
        }

        Vector3 flatUnitPos = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 flatTargetPos = new Vector3(targetPoint.x, 0, targetPoint.z);
        
        if (Vector3.Distance(flatUnitPos, flatTargetPos) <= interactionRange)
        {
            agent.ResetPath();
            
            // Якщо ми йшли будувати - будуємо
            if (nextState == UnitState.Building)
            {
                StartCoroutine(BuildRoutine());
            }
            // Якщо ми йшли взаємодіяти - вирішуємо що робити (бити чи рубати)
            else
            {
                DecideAction();
            }
        }
    }

    void DecideAction()
    {
        if (currentTarget is Resource)
        {
            StartCoroutine(GatherRoutine());
        }
        else if (currentTarget is IDamageable damageableTarget)
        {
            // Якщо це ворог - атакуємо
            if (damageableTarget.TeamId != this.teamId)
            {
                StartCoroutine(AttackRoutine(damageableTarget));
            }
        }
    }

    // --- БІЙ ---
    IEnumerator AttackRoutine(IDamageable target)
    {
        currentState = UnitState.Attacking;

        while (target != null && target.Health > 0)
        {
            float dist = Vector3.Distance(transform.position, target.transform.position);
            
            // Якщо ворог втік за радіус атаки
            if (dist > interactionRange + 1.0f)
            {
                SetState(UnitState.MoveToInteract, currentTarget); 
                yield break;
            }

            // Повертаємось до ворога
            transform.LookAt(target.transform);

            // Логіка удару залежить від типу
            if (attackType == AttackType.Melee)
            {
                // БЛИЖНІЙ БІЙ (Як було раніше)
                yield return new WaitForSeconds(attackSpeed); // Час замаху
                if (target != null && target.Health > 0)
                {
                    target.TakeDamage(attackDamage, this);
                }
            }
            else
            {
                // ДАЛЬНІЙ БІЙ (Стрільба)
                yield return new WaitForSeconds(attackSpeed / 2); // Час на прицілювання
                
                if (target != null)
                {
                    FireProjectile(target);
                }
                
                yield return new WaitForSeconds(attackSpeed / 2); // Час перезарядки
            }

            if (currentState != UnitState.Attacking) yield break;
        }
        SetState(UnitState.Idle);
    }

    void FireProjectile(IDamageable target)
    {
        if (projectilePrefab == null) return;

        // Точка пострілу: якщо firePoint не заданий, стріляємо з центру юніта + трохи вперед
        Vector3 spawnPos = (firePoint != null) ? firePoint.position : transform.position + transform.forward;

        GameObject bulletObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        Projectile bulletScript = bulletObj.GetComponent<Projectile>();

        if (bulletScript != null)
        {
            // Рахуємо напрямок до ворога
            // Ціль трохи вище землі (target.transform.position + vector up), щоб стріляти в груди, а не в ноги
            Vector3 targetPos = target.transform.position + Vector3.up; 
            Vector3 direction = (targetPos - spawnPos).normalized;

            bulletScript.Setup(direction, projectileSpeed, attackDamage, this);
        }
    }

    // --- ОТРИМАННЯ ШКОДИ ---
    public void TakeDamage(float amount, Unit attacker)
    {
        currentHealth -= amount;
        if (healthBar != null)
        {healthBar.UpdateHealth(currentHealth, maxHealth);
        }
       
        
        // --- ЛОГІКА ВІДПОВІДІ (RETALIATION) ---
        // Якщо я живий І (я стою без діла АБО мене атакує ворог, а я просто йду)
        if (currentHealth > 0)
        {
            // Якщо у мене немає цілі АБО я просто стою
            if (currentState == UnitState.Idle || currentState == UnitState.Moving)
            {
                // Якщо нападник існує і він ворог
                if (attacker != null && attacker.TeamId != this.teamId)
                {
                    Debug.Log($"{name}: Мене вдарили! Атакую у відповідь!");
                    SetTarget(attacker);
                }
            }
        }
        // --------------------------------------

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }

    // --- ВЗАЄМОДІЯ (Інший юніт клікнув на нас) ---
    public void Interact(Unit otherUnit)
    {
        if (this.teamId != otherUnit.teamId)
        {
            otherUnit.SetTarget(this); // Ворог атакує мене
        }
    }

    // --- ЕКОНОМІКА І БУДІВНИЦТВО (Старий код) ---
    IEnumerator BuildRoutine()
    {
        currentState = UnitState.Building;
        Building buildingToConstruct = currentTarget as Building;
        if (buildingToConstruct == null) { SetState(UnitState.Idle); yield break; }

        while (!buildingToConstruct.isFinished)
        {
            yield return new WaitForSeconds(workSpeed);
            if (currentState != UnitState.Building) yield break;
            buildingToConstruct.Construct(buildPower);
        }
        SetState(UnitState.Idle);
    }

    IEnumerator GatherRoutine()
    {
        currentState = UnitState.Gathering;
        while (currentResourceAmount < carryCapacity)
        {
            yield return new WaitForSeconds(workSpeed);
            if (currentState != UnitState.Gathering) yield break;
            if (currentTarget == null) break;
            currentResourceAmount++;
        }
        FindNearestBase();
        SetState(UnitState.ReturningToBase);
    }

    void HandleReturnToBase()
    {
        if (nearestBase == null) { FindNearestBase(); return; }
        agent.SetDestination(nearestBase.transform.position);

        if (Vector3.Distance(transform.position, nearestBase.transform.position) <= interactionRange + 3f)
        {
            RTSController.Gold += currentResourceAmount;
            currentResourceAmount = 0;
            if (currentTarget is Resource) SetState(UnitState.MoveToInteract);
            else SetState(UnitState.Idle);
        }
    }

    void FindNearestBase()
    {
        TownHall closest = null;
        float minDist = Mathf.Infinity;
        foreach (TownHall hall in TownHall.AllBases)
        {
            float dist = Vector3.Distance(transform.position, hall.transform.position);
            if (dist < minDist) { minDist = dist; closest = hall; }
        }
        nearestBase = closest;
    }

    // --- ПУБЛІЧНІ МЕТОДИ ---
    public void MoveTo(Vector3 destination)
    {
        StopAllCoroutines();
        currentTarget = null;
        agent.SetDestination(destination);
        currentState = UnitState.Moving;
    }

    public void SetTarget(IInteractable newTarget)
    {
        SetState(UnitState.MoveToInteract, newTarget);
    }

    public void SetState(UnitState state, IInteractable target = null)
    {
        StopAllCoroutines();
        currentState = state;
        if (target != null) currentTarget = target;
    }

    public void Select() => myRenderer.material.color = selectedColor;
    public void Deselect() => myRenderer.material.color = (teamId == 1) ? Color.red : defaultColor;

    IEnumerator DetectionRoutine()
    {
        // Робимо це нескінченно, поки юніт живий
        while (true)
        {
            yield return new WaitForSeconds(0.5f); // Перевіряємо раз на 0.5 сек

            // Шукаємо ворогів ТІЛЬКИ якщо ми стоїмо без діла (Idle) або просто йдемо (Moving)
            // Якщо ми вже б'ємося або будуємо - не відволікаємось
            if (currentState == UnitState.Idle || currentState == UnitState.Moving)
            {
                DetectEnemies();
            }
        }
    }

    void DetectEnemies()
    {
        // 1. Знаходимо всі колайдери в радіусі
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRange, unitLayer);

        IDamageable closestEnemy = null;
        float closestDist = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            // Перевіряємо, чи це юніт/будівля
            IDamageable target = hit.GetComponent<IDamageable>();

            if (target != null)
            {
                // Головна перевірка: Це ВОРОГ? (Інша команда) і він ЖИВИЙ?
                if (target.TeamId != this.teamId && target.Health > 0)
                {
                    float dist = Vector3.Distance(transform.position, target.transform.position);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        closestEnemy = target;
                    }
                }
            }
        }

        // Якщо знайшли ворога - АТАКУЄМО!
        if (closestEnemy != null)
        {
            SetTarget((IInteractable)closestEnemy); // Приводимо тип, бо SetTarget хоче IInteractable
        }
    }

    // Для краси: малюємо радіус огляду в редакторі Unity
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}