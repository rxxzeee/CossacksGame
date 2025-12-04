using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Потрібно для роботи з UI
using UnityEngine.EventSystems;

public class RTSController : MonoBehaviour
{

    //глобальні ресурси
    public static int Gold = 1000;
    public static int Wood = 1000;

    
    [Header("Selection Settings")]
    public RectTransform selectionBox; // Перетягни сюди SelectionBox з Canvas
    public LayerMask unitLayer;
    public LayerMask groundLayer;
    public LayerMask interactableLayer;

    private List<Unit> selectedUnits = new List<Unit>();
    private Vector2 startMousePosition;

    void Update()
    {
        // Якщо ми будуємо, RTSController ігнорує кліки
        if (BuildingPlacer.instance != null && BuildingPlacer.instance.IsPlacing)
        {
             return; 
        }

        // 1. ПОЧАТОК ВИДІЛЕННЯ (Натиснули кнопку)
        if (Input.GetMouseButtonDown(0))
        {
            // --- НОВА ПЕРЕВІРКА ---
            // Якщо курсор над кнопкою/меню - виходимо. 
            // Не знімаємо виділення, не малюємо рамку.
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            // ---------------------

            // Очищаємо попередній вибір, якщо не затиснутий Shift
            if (!Input.GetKey(KeyCode.LeftShift))
            {
                DeselectAll();
            }
            
            startMousePosition = Input.mousePosition;
            selectionBox.gameObject.SetActive(true); // Вмикаємо рамку
        }

        // 2. ПРОЦЕС ВИДІЛЕННЯ (Тягнемо мишку)
        // Додав перевірку "&& selectionBox.gameObject.activeSelf", 
        // щоб рамка не малювалася, якщо ми клікнули на UI і потягнули мишку вбік
        if (Input.GetMouseButton(0) && selectionBox.gameObject.activeSelf)
        {
            UpdateSelectionBox(Input.mousePosition);
        }

        // 3. КІНЕЦЬ ВИДІЛЕННЯ (Відпустили кнопку)
        if (Input.GetMouseButtonUp(0))
        {
            // Обробляємо виділення тільки якщо рамка була активна
            if (selectionBox.gameObject.activeSelf)
            {
                selectionBox.gameObject.SetActive(false); // Ховаємо рамку
                SelectUnitsInBox();
            }
        }

        // 4. НАКАЗ (Правий клік)
        if (Input.GetMouseButtonDown(1))
        {
            TryInteractOrMove();
        }
    }

    void TryInteractOrMove()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Пріоритет 1: Чи клікнули ми на щось інтерактивне (Ворог, Ресурс)?
        if (Physics.Raycast(ray, out hit, 1000, interactableLayer))
        {
            // Перевіряємо, чи є на об'єкті компонент інтерфейсу
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                foreach (Unit unit in selectedUnits)
                {
                    // Наказуємо кожному юніту взаємодіяти
                    interactable.Interact(unit);
                }
                return; // Виходимо, щоб не спрацював рух по землі
            }
        }

        // Пріоритет 2: Якщо не влучили в інтерактивне, значить йдемо по землі
        if (Physics.Raycast(ray, out hit, 1000, groundLayer))
        {
            foreach (Unit unit in selectedUnits)
            {
                unit.MoveTo(hit.point);
            }
        }
    }
    void UpdateSelectionBox(Vector2 currentMousePosition)
    {
        // 1. Розраховуємо ширину і висоту
        float width = currentMousePosition.x - startMousePosition.x;
        float height = currentMousePosition.y - startMousePosition.y;

        // 2. Задаємо розмір (Абсолютне значення, бо ширина може бути від'ємною)
        // ВАЖЛИВО: Якщо у тебе Canvas Scaler масштабує інтерфейс, можливо доведеться 
        // ділити ці значення на canvas.scaleFactor. Але поки спробуй так.
        selectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));

        // 3. Розраховуємо центр прямокутника
        Vector2 center = startMousePosition + new Vector2(width / 2, height / 2);

        // 4. Присвоюємо ГЛОБАЛЬНУ позицію. 
        // Для Canvas Overlay це прямі координати екрану.
        selectionBox.position = center;
    }

    void SelectUnitsInBox()
    {
        // Створюємо Rect (прямокутник) на основі координат мишки
        Vector2 min = Vector2.Min(startMousePosition, Input.mousePosition);
        Vector2 max = Vector2.Max(startMousePosition, Input.mousePosition);
        Rect selectionRect = new Rect(min.x, min.y, max.x - min.x, max.y - min.y);

        // Якщо рамка дуже мала (просто клік), пробуємо виділити одного юніта Raycast-ом
        if (selectionRect.width < 5 && selectionRect.height < 5)
        {
            SingleClickSelect();
            return;
        }

        // Проходимо по ВСІХ юнітах гри і перевіряємо, чи вони в рамці
        foreach (Unit unit in Unit.AllUnits)
        {
            // Перетворюємо 3D позицію юніта в 2D точку на екрані
            Vector2 screenPos = Camera.main.WorldToScreenPoint(unit.transform.position);

            if (selectionRect.Contains(screenPos))
            {
                selectedUnits.Add(unit);
                unit.Select();
            }
        }
    }

    void SingleClickSelect()
    {
        // ... всередині SingleClickSelect або де ти обробляєш клік ...
        
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000))
        {
            // Спробуємо знайти будівлю
            Building building = hit.collider.GetComponentInParent<Building>(); // Parent, бо клікаємо по моделі
            
            if (building != null)
            {
                DeselectAll(); // Скидаємо вибір юнітів
                building.Select(); // Вибираємо будівлю
                return;
            }
        }
    }

    void MoveSelectedUnits()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000, groundLayer))
        {
            foreach (Unit unit in selectedUnits)
            {
                // Тут можна додати невеликий рандом (offset), щоб вони не зливалися в одну точку
                unit.MoveTo(hit.point);
            }
        }
    }

    void DeselectAll()
    {
        foreach (Unit unit in selectedUnits)
        {
            unit.Deselect();
        }
        selectedUnits.Clear();

        if (UIManager.instance != null)
        {
            UIManager.instance.HideBuildingMenu();
        }
    }
}