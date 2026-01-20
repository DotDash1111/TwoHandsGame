using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerLifeController : MonoBehaviour
{
    public static PlayerLifeController Instance { get; private set; } 

    [Header("Configurações de Vida")]
    public int MaxHealth = 100;
    public int CurrentHealth;
    [Header("Visual")]
    [SerializeField] private Image HealthBar;


    [Header("Eventos")]
    public UnityEvent OnTakeDamage;
    public UnityEvent OnHeal;
    public UnityEvent OnDeath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        CurrentHealth = MaxHealth; // Inicializa a vida no começo
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        CurrentHealth -= damage;
        if(HealthBar != null){
            HealthBar.fillAmount = (float) CurrentHealth / MaxHealth;
        }

        OnTakeDamage?.Invoke();

        if (CurrentHealth <= 0)
            Die();
    }

        public void Heal(int amount)
        {
        if (amount <= 0) return;

        CurrentHealth += amount;
        if (CurrentHealth > MaxHealth)
            CurrentHealth = MaxHealth;
        if(HealthBar != null){
            HealthBar.fillAmount = (float)CurrentHealth / MaxHealth;
        }
        OnHeal?.Invoke();
    }

    private void Die()
    {
        string SceneName = SceneManager.GetActiveScene().name;
        OnDeath?.Invoke();
        SceneManager.LoadScene(SceneName);
    }
}