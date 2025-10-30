using UnityEngine;
using UnityEngine.UI;
using System;

public class CharacterControls : MonoBehaviour
{
    public event Action<float> OnHealthChanged;
    public event Action<float> OnHungerChanged; 
    public event Action<float> OnFatigueChanged;
    public event Action OnDeath;
    public event Action OnGameStart;

    [SerializeField] private float health = 100f;
    [SerializeField] private float hunger = 100f;
    [SerializeField] private float fatigue = 100f;

    [Header("Game Start Settings")]
    [SerializeField] private Button startButton;
    [SerializeField] private SpriteRenderer circleRenderer;

    private bool isDead = false;
    private bool gameStarted = false;

    void Start()
    {
        // Настраиваем кнопку старта
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartGame);
        }
        
        // Останавливаем игру в начале
        Time.timeScale = 0f;
        
        // Сбрасываем состояние персонажа
        ResetCharacter();
    }

    void Update()
    {
        // Если игра не началась или персонаж мертв - не обновляем логику
        if (!gameStarted || isDead) return;

        // Автоматическое ПОНИЖЕНИЕ показателей
        ModifyHunger(-5f * Time.deltaTime); // Голод уменьшается
        ModifyFatigue(-3f * Time.deltaTime); // Усталость уменьшается
        
        // Если голод И усталость достигли нуля, тогда понижаем здоровье
        if (hunger <= 0 && fatigue <= 0)
        {
            ModifyHealth(-10f * Time.deltaTime);
        }
    }

    public void StartGame()
    {
        Debug.Log("Игра началась!");
        
        gameStarted = true;
        
        // Скрываем кнопку старта
        if (startButton != null)
        {
            startButton.gameObject.SetActive(false);
        }
        
        // Сбрасываем состояние персонажа
        ResetCharacter();
        
        // Запускаем игровое время
        Time.timeScale = 1f;
        
        // Вызываем событие начала игры
        OnGameStart?.Invoke();
    }

    void ResetCharacter()
    {
        isDead = false;
        health = 100f;
        hunger = 100f;
        fatigue = 100f;
        
        // Обновляем визуал
        if (circleRenderer != null)
        {
            circleRenderer.color = Color.white;
        }
        
        // Вызываем события обновления
        OnHealthChanged?.Invoke(health);
        OnHungerChanged?.Invoke(hunger);
        OnFatigueChanged?.Invoke(fatigue);
    }

    public void ModifyHealth(float amount)
    {
        if (!gameStarted || isDead) return;

        health = Mathf.Clamp(health + amount, 0, 100);
        OnHealthChanged?.Invoke(health);
        
        if (health <= 0 && !isDead)
        {
            Die();
        }
    }

    public void ModifyHunger(float amount)
    {
        if (!gameStarted || isDead) return;

        hunger = Mathf.Clamp(hunger + amount, 0, 100);
        OnHungerChanged?.Invoke(hunger);
    }

    public void ModifyFatigue(float amount)
    {
        if (!gameStarted || isDead) return;

        fatigue = Mathf.Clamp(fatigue + amount, 0, 100);
        OnFatigueChanged?.Invoke(fatigue);
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Персонаж мертв");
        
        // Меняем цвет круга на красный
        if (circleRenderer != null)
        {
            circleRenderer.color = Color.red;
        }
        
        // Показываем кнопку старта снова
        if (startButton != null)
        {
            startButton.gameObject.SetActive(true);
            if (startButton.GetComponentInChildren<Text>() != null)
            {
                startButton.GetComponentInChildren<Text>().text = "Рестарт";
            }
        }
        
        // Останавливаем игру
        Time.timeScale = 0f;
        
        // Вызываем событие смерти
        OnDeath?.Invoke();
    }

    // Методы для получения состояния
    public bool IsDead() => isDead;
    public bool IsGameStarted() => gameStarted;
    public float GetHealth() => health;
    public float GetHunger() => hunger;
    public float GetFatigue() => fatigue;

    void OnDestroy()
    {
        // Отписываемся от кнопки
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(StartGame);
        }
    }
}