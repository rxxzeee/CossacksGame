using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    public GameObject uiCanvas; // Сам канвас (щоб ховати, якщо повне HP, за бажанням)

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        
        // Опціонально: ховаємо бар на старті, якщо HP повне (як у багатьох RTS)
        // uiCanvas.SetActive(false); 
    }

    private void LateUpdate()
    {
        // Біллбординг: змушуємо бар завжди дивитися на камеру
        // Ми беремо поворот камери і присвоюємо його бару
        transform.LookAt(transform.position + mainCamera.transform.forward);
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        // Оновлюємо картинку
        if (fillImage != null)
        {
            fillImage.fillAmount = currentHealth / maxHealth;
        }

        // Логіка кольору (від зеленого до червоного)
        // fillImage.color = Color.Lerp(Color.red, Color.green, fillImage.fillAmount);
    }
}