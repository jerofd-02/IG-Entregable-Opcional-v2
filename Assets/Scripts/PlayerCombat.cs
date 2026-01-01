using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    [SerializeField] private Transform attackPoint;  // Punto desde donde sale el ataque
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private LayerMask enemyLayers;
    
    [Header("Tiempos")]
    [SerializeField] private float attackCooldown = 0.5f;
    
    [Header("Referencias")]
        
    private float lastAttackTime = 0f;
    private bool canAttack = true;

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        // Ataque con click izquierdo o tecla J
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)) && canAttack)
        {
            Attack();
        }
    }

    void Attack()
    {
        // Verificar cooldown
        if (Time.time < lastAttackTime + attackCooldown)
            return;

        lastAttackTime = Time.time;

        // Detectar enemigos en el rango de ataque (3D)
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        // Aplicar daño a cada enemigo golpeado
        foreach (Collider enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("Golpeaste a: " + enemy.name);
            }
        }
    }

    // Visualizar el rango de ataque en el editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
