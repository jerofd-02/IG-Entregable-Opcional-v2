using UnityEngine;

public class MovementScript : MonoBehaviour
{
    public float speed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogWarning("Animator no encontrado en el GameObject.");
        }
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(h, 0, v);

        bool isMoving = input.sqrMagnitude > 0.01f;

        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
        }

        if (isMoving)
        {
            Vector3 movement = input.normalized * speed * Time.deltaTime;
            transform.Translate(movement, Space.World);
        }
    }
}
