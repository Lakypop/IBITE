using UnityEngine;

public class CircleColor : MonoBehaviour

{
    private SpriteRenderer circleRenderer;
    
    void Start()
    {
        // Получаем SpriteRenderer круга
        circleRenderer = GetComponent<SpriteRenderer>();
        
        // Подписываемся на сообщения в консоли
        Application.logMessageReceived += OnLogMessage;
    }
    
    void OnLogMessage(string message, string stackTrace, LogType type)
    {
        // Проверяем сообщения о смерти
        if (message.ToLower().Contains("персонаж мертв") || 
            message.ToLower().Contains("мертв") ||
            message.ToLower().Contains("dead") ||
            message.ToLower().Contains("died"))
        {
            // Меняем цвет круга на красный
            if (circleRenderer != null)
            {
                circleRenderer.color = Color.red;
                Debug.Log("Цвет круга изменен на красный!");
            }
        }
    }
    
    void OnDestroy()
    {
        // Отписываемся при уничтожении объекта
        Application.logMessageReceived -= OnLogMessage;
    }
}