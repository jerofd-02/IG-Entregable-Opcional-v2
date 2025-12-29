using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public float speed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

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
            transform.Translate(movement, Space.World);
        }
        else
        {
            animator.SetFloat("MoveX", 0f);
            animator.SetFloat("MoveZ", 0f);
        }
    }
}
