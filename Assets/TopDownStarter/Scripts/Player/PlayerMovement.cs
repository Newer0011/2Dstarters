// Moves a top-down character in eight directions with the Input System.
// The Rigidbody2D has Gravity Scale 0, so nothing pulls it down the screen, and its collider stops it
// at water, trees, rocks and the edges of the map.
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownStarter
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private InputActionReference moveAction;
        //[SerializeField] private InputActionReference pushAction;
        public float grabDistance = 1f;
        public LayerMask pushableLayer;
        public KeyCode grabKey = KeyCode.E;
        private FixedJoint2D crateJoint;
        private Rigidbody2D playerRb;
        private bool isWalled;
        private Rigidbody2D body;
        private Vector2 moveInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            //pushAction.action.Enable();
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
            //pushAction.action.Disable();
            // Stop when switched off, or the body would keep sliding.
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }
        void Start()
        {
            playerRb = GetComponent<Rigidbody2D>();
        }
        private void Update()
        {
            moveInput = moveAction.action.ReadValue<Vector2>();

            // Up + Right on a keyboard gives (1, 1), which is 1.41 long, so diagonals would be faster.
            // Normalising makes it 1 long. Only longer inputs are shortened, so a gamepad stick pushed
            // part of the way still walks slowly.
            if (moveInput.magnitude > 1f)
            {
                moveInput = moveInput.normalized;
            }
            // Press and hold the grab key to attach
            if (Input.GetKeyDown(grabKey))
            {
                // Cast a short ray in the direction the player is facing
                Vector2 direction = transform.localScale.x > 0 ? Vector2.right :
    Vector2.left;
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction,
    grabDistance, pushableLayer);
                if (hit.collider != null)
                {
                    crateJoint = hit.collider.GetComponent<FixedJoint2D>();
                    if (crateJoint != null)
                    {
                        crateJoint.enabled = true;
                        crateJoint.connectedBody = playerRb;
                    }
                }
            }
            // Release the key to detach
            if (Input.GetKeyUp(grabKey) && crateJoint != null)
            {
                crateJoint.connectedBody = null;
                crateJoint.enabled = false;
                crateJoint = null;
            }
        }

        // Physics happens in FixedUpdate, so the body is moved here.
        private void FixedUpdate()
        {
            body.linearVelocity = moveInput * moveSpeed;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                isWalled = true;
            }
            else
            {
                isWalled = false;
            }

            if (isWalled == true)
            {
                body.linearVelocity = Vector2.zero;
            }
        }
    }
}
