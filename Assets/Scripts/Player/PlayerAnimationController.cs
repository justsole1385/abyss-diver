using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D capsuleCollider;

    [Header("Configuración de Collider Vertical")]
    [SerializeField] private Vector2 verticalSize = new Vector2(0.15f, 0.31f);
    [SerializeField] private Vector2 verticalOffset = Vector2.zero;

    [Header("Configuración de Collider Horizontal")]
    [SerializeField] private Vector2 horizontalSize = new Vector2(0.31f, 0.15f);
    [SerializeField] private Vector2 horizontalOffset = Vector2.zero;

    private static readonly int IsMovingParam = Animator.StringToHash("IsMoving");
    private static readonly int HorizontalParam = Animator.StringToHash("Horizontal");
    private static readonly int VerticalParam = Animator.StringToHash("Vertical");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        Vector2 input = playerController.MovementInput;
        bool isMoving = input.sqrMagnitude > 0.01f;

        animator.SetBool(IsMovingParam, isMoving);

        if (isMoving)
        {
            animator.SetFloat(HorizontalParam, input.x);
            animator.SetFloat(VerticalParam, input.y);

            if (input.x != 0)
            {
                spriteRenderer.flipX = input.x > 0;
            }

            if (capsuleCollider != null)
            {
                if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                {
                    capsuleCollider.direction = CapsuleDirection2D.Horizontal;
                    capsuleCollider.size = horizontalSize;
                    capsuleCollider.offset = horizontalOffset;
                }
                else if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
                {
                    capsuleCollider.direction = CapsuleDirection2D.Vertical;
                    capsuleCollider.size = verticalSize;
                    capsuleCollider.offset = verticalOffset;
                }
            }
        }
    }
}