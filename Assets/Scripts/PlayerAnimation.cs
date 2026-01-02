using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public float speed = 5f;
    public float attackDuration = 0.5f;
    public AudioClip attackSound;

    private Animator animator;
    private AudioSource audioSource;
    private bool isAttacking = false;
    private float attackTimer = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        if (animator == null)
        {
            Debug.LogWarning("Animator no encontrado en el GameObject.");
            return;
        }

        animator.SetFloat("LastX", 0f);
        animator.SetFloat("LastZ", 1f);
    }

    void Update()
    {
        if (!isAttacking && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)))
        {
            Attack();
        }

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
            }
        }

        if (!isAttacking)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            Vector3 input = new Vector3(h, 0f, v);
            bool isMoving = input.sqrMagnitude > 0.01f;

            animator.SetBool("isMoving", isMoving);

            if (isMoving)
            {
                animator.SetFloat("MoveX", h);
                animator.SetFloat("MoveZ", v);

                animator.SetFloat("LastX", h);
                animator.SetFloat("LastZ", v);

                Vector3 movement = input.normalized * speed * Time.deltaTime;
                transform.position += movement;
            }
            else
            {
                animator.SetFloat("MoveX", 0f);
                animator.SetFloat("MoveZ", 0f);
            }
        }
        else
        {
            animator.SetBool("isMoving", false);
            animator.SetFloat("MoveX", 0f);
            animator.SetFloat("MoveZ", 0f);
        }
    }

    void Attack()
    {
        isAttacking = true;
        attackTimer = attackDuration;
        animator.SetTrigger("Attack");

        if (attackSound != null && audioSource != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(attackSound);
        }
    }
}