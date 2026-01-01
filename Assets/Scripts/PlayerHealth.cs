using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("UI")]
    [SerializeField] private UnityEngine.UI.Slider healthBar;  // Opcional: barra de vida UI

    private Renderer renderer;

    void Start()
    {
        currentHealth = maxHealth;
        renderer = GetComponentInChildren<Renderer>();
        
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Actualizar UI
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        // Efecto visual
        StartCoroutine(DamageFlash());

        // Verificar muerte
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("¡Has muerto!");
        // Aquí puedes añadir lógica de game over
        // Por ejemplo: recargar escena, mostrar menú, etc.
    }

    System.Collections.IEnumerator DamageFlash()
    {
        if (renderer != null)
        {
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = Color.white;
        }
    }
}