using UnityEngine;

public class BuildingPlacer : MonoBehaviour
{
    public static BuildingPlacer instance;

    [Header("Settings")]
    public LayerMask groundLayer;
    
    // --- ОСЬ ЦЕЙ РЯДОК ТИ ЗАБУВ ДОДАТИ ---
    [Header("Debug / Testing")]
    public GameObject debugBuildingPrefab; 
    // -------------------------------------

    private GameObject pendingBuilding; 
    private GameObject realBuildingPrefab;
    public bool IsPlacing => pendingBuilding != null; 

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        // Тепер ця змінна існує, і помилки не буде
        if (Input.GetKeyDown(KeyCode.B)) 
        {
            if (debugBuildingPrefab != null)
            {
                SelectBuilding(debugBuildingPrefab);
            }
            else
            {
                Debug.LogError("Ти забув перетягнути префаб у поле Debug Building Prefab в інспекторі!");
            }
        }
        
        if (pendingBuilding == null) return;

        // 1. Рухаємо будівлю
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000, groundLayer))
        {
            float x = Mathf.Round(hit.point.x);
            float z = Mathf.Round(hit.point.z);
            pendingBuilding.transform.position = new Vector3(x, hit.point.y + 0.5f, z);
        }

        // 2. Перевірка: чи можна будувати? (Зелене/Червоне)
        BuildingGhost ghostScript = pendingBuilding.GetComponent<BuildingGhost>();

        // Якщо скрипт є і він каже "Можна" - дозволяємо клік
        if (Input.GetMouseButtonDown(0))
        {
            if (ghostScript != null && ghostScript.CanBuild)
            {
                PlaceBuilding();
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            CancelBuilding();
        }
    }

    public void SelectBuilding(GameObject buildingPrefab)
    {
        if (pendingBuilding != null) Destroy(pendingBuilding);
        realBuildingPrefab = buildingPrefab;

        pendingBuilding = Instantiate(buildingPrefab);
        
        // Додаємо логіку перевірки місця (Ghost)
        pendingBuilding.AddComponent<BuildingGhost>();

        // Налаштовуємо коллайдери привида як тригери
        foreach (var c in pendingBuilding.GetComponentsInChildren<Collider>()) 
        {
            c.enabled = true;
            c.isTrigger = true;
        }

        // Додаємо Rigidbody для коректної роботи тригерів
        Rigidbody rb = pendingBuilding.AddComponent<Rigidbody>();
        rb.isKinematic = true; 
        rb.useGravity = false;

        // Вимикаємо NavMeshObstacle, щоб привид не заважав ходити, поки ми обираємо місце
        if(pendingBuilding.GetComponent<UnityEngine.AI.NavMeshObstacle>()) 
            pendingBuilding.GetComponent<UnityEngine.AI.NavMeshObstacle>().enabled = false;
    }

    void PlaceBuilding()
    {
        // Ставимо реальну будівлю
        Instantiate(realBuildingPrefab, pendingBuilding.transform.position, pendingBuilding.transform.rotation);
        Destroy(pendingBuilding);
        pendingBuilding = null;
        realBuildingPrefab = null;
    }

    void CancelBuilding()
    {
        Destroy(pendingBuilding);
        pendingBuilding = null;
        realBuildingPrefab = null;
    }
}