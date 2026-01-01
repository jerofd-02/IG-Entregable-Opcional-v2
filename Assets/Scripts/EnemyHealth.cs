using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 50;
    private int currentHealth;

    [Header("Efectos")]
    [SerializeField] private GameObject deathEffect;  // Opcional: partículas de muerte
    [SerializeField] private float knockbackForce = 5f;
    
    private Rigidbody rb;
    private Renderer renderer;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        renderer = GetComponentInChildren<Renderer>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Efecto visual de daño (parpadeo)
        StartCoroutine(DamageFlash());

        // Knockback si tiene Rigidbody
        if (rb != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Vector3 knockbackDirection = (transform.position - player.transform.position).normalized;
                knockbackDirection.y = 0; // Mantener knockback horizontal
                rb.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);
            }
        }

        // Verificar si murió
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " ha muerto!");

        // Instanciar efecto de muerte si existe
        if (deathEffect != null)
        {
            GameObject effect = Instantiate(
                deathEffect,
                transform.position + Vector3.down * 0.2f,
                Quaternion.identity
            );
            // Destruir efecto
            Destroy(effect, 1.5f);
        }
        // Destruir el enemigo
        Destroy(gameObject);
    }

    System.Collections.IEnumerator DamageFlash()
    {
        if (renderer != null)
        {
            // Guardar material original
            Material originalMaterial = renderer.material;
            
            // Cambiar a rojo
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            
            // Restaurar color
            renderer.material.color = Color.white;
        }
    }

    // Mostrar barra de vida en el editor (opcional)
    void OnGUI()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.25f);        
        if (screenPos.z > 0)
        {
            float healthPercentage = (float)currentHealth / maxHealth;
            float barWidth = 50f;
            float barHeight = 2f;

            float posX = screenPos.x - (barWidth / 2);
            float posY = Screen.height - screenPos.y - (barHeight / 2);

            // Fondo de la barra
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(posX, posY, barWidth, barHeight), Texture2D.whiteTexture);            
            // Barra de vida
            GUI.color = Color.green;
            GUI.DrawTexture(new Rect(posX, posY, barWidth * healthPercentage, barHeight), Texture2D.whiteTexture);

            GUI.color = Color.white;
        }
    }
}