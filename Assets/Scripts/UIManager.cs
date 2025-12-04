using UnityEngine;
using UnityEngine.UI; // Для роботи з Button

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("Panels")]
    public GameObject buildingMenuPanel; // Перетягни сюди BuildingMenu
    public Button trainButton;           // Перетягни сюди кнопку всередині панелі

    private Building currentSelectedBuilding;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // Ховаємо меню на старті
        buildingMenuPanel.SetActive(false);
        
        // Підписуємо кнопку на метод
        trainButton.onClick.AddListener(OnTrainButtonClick);
    }

    public void ShowBuildingMenu(Building building)
    {
        currentSelectedBuilding = building;

        Debug.Log($"Відкриваю меню для: {building.name}. IsFinished: {building.isFinished}");
        // --- ДОДАЙ ЦЮ ПЕРЕВІРКУ ---
        // Якщо будівля ще будується (фундамент), меню не показуємо
        if (!building.isFinished)
        {
            buildingMenuPanel.SetActive(false);
            return;
        }
        // ---------------------------
        
        if (building.GetComponent<UnitProducer>())
        {
            buildingMenuPanel.SetActive(true);
        }
        else
        {
            buildingMenuPanel.SetActive(false);
        }
    }

    public void HideBuildingMenu()
    {
        currentSelectedBuilding = null;
        buildingMenuPanel.SetActive(false);
    }

    void OnTrainButtonClick()
    {
        Debug.Log("Кнопку натиснуто!"); // <--- ПЕРЕВІРКА 1
        if (currentSelectedBuilding != null)
        {
            UnitProducer producer = currentSelectedBuilding.GetComponent<UnitProducer>();
            if (producer != null)
            {
                Debug.Log("Знайдено продюсера, відправляю запит..."); // <--- ПЕРЕВІРКА 2
                producer.QueueUnit();
            }
            else Debug.LogError("На цій будівлі немає UnitProducer!");
        }
        else Debug.LogError("Немає вибраної будівлі!");
    }
}