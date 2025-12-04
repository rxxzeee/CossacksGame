using System.Collections;
using System.Collections.Generic; // Потрібно для Queue
using UnityEngine;

public class UnitProducer : MonoBehaviour
{
    [Header("Settings")]
    public GameObject unitPrefab;   // Кого створюємо (наш Unit)
    public Transform spawnPoint;    // Де створюємо
    public float trainTime = 2.0f;  // Скільки часу робиться 1 юніт
    public int unitCost = 50;       // Скільки коштує

    [Header("State")]
    public List<GameObject> productionQueue = new List<GameObject>(); // Черга замовлень
    public bool isProducing = false;

    // Метод, який ми викличемо кнопкою
    public void QueueUnit()
    {
        // 1. Перевірка грошей
        if (RTSController.Gold >= unitCost)
        {
            RTSController.Gold -= unitCost;
            productionQueue.Add(unitPrefab);
            Debug.Log($"Юніт замовлений! В черзі: {productionQueue.Count}. Золото: {RTSController.Gold}");

            // Якщо завод стоїть - запускаємо конвеєр
            if (!isProducing)
            {
                StartCoroutine(ProductionRoutine());
            }
        }
        else
        {
            Debug.Log("Не вистачає золота!");
        }
    }

    IEnumerator ProductionRoutine()
    {
        isProducing = true;

        while (productionQueue.Count > 0)
        {
            // Беремо першого в черзі, але не видаляємо поки не зробимо
            GameObject unitToBuild = productionQueue[0];

            // Чекаємо час тренування
            yield return new WaitForSeconds(trainTime);

            // Створюємо юніта
            SpawnUnit(unitToBuild);

            // Видаляємо з черги
            productionQueue.RemoveAt(0);
        }

        isProducing = false;
        Debug.Log("Черга пуста.");
    }

    void SpawnUnit(GameObject prefab)
    {
        // Створюємо юніта в точці SpawnPoint
        GameObject newUnit = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        // Даємо йому наказ відійти трохи вперед, щоб не блокувати вихід наступним
        Unit unitScript = newUnit.GetComponent<Unit>();
        if (unitScript != null)
        {
            // Йти на 3 метри вперед від точки спавну
            Vector3 rallyPoint = spawnPoint.position + spawnPoint.forward * 3.0f;
            unitScript.MoveTo(rallyPoint);
        }
    }
}