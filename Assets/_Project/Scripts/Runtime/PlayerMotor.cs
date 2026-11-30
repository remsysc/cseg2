using UnityEngine;
using UnityEngine.InputSystem;

namespace Clearance.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public const float WalkSpeed = 3f;
        public const float SprintSpeed = 5.5f;

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset inputActions;

        private Rigidbody2D body;
        private InputAction moveAction;
        private InputAction sprintAction;
        private bool hasInputOverride;
        private Vector2 overrideMove;
        private bool overrideSprint;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;
        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            BindActions();
        }

        private void Start()
        {
            Debug.Assert(session != null, "PlayerMotor requires a GameSession reference.");
        }

        private void OnEnable()
        {
            moveAction?.Enable();
            sprintAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
            sprintAction?.Disable();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }

        private void FixedUpdate()
        {
            Vector2 rawInput = hasInputOverride
                ? overrideMove
                : (moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero);

            Vector2 direction = rawInput.sqrMagnitude > 0.0001f ? rawInput.normalized : Vector2.zero;
            IsMoving = direction.sqrMagnitude > 0f;

            if (IsMoving)
            {
                FacingDirection = ToCardinalDirection(direction);
            }

            bool sprintHeld = hasInputOverride
                ? overrideSprint
                : (sprintAction != null && sprintAction.IsPressed());

            bool canSprint = session != null && session.State.IsSprintUnlocked;
            IsSprinting = IsMoving && sprintHeld && canSprint;

            float speed = IsSprinting ? SprintSpeed : WalkSpeed;
            body.linearVelocity = direction * speed;
        }

        public void Configure(GameSession targetSession, InputActionAsset actions)
        {
            session = targetSession;
            inputActions = actions;
            BindActions();
            if (isActiveAndEnabled)
            {
                moveAction?.Enable();
                sprintAction?.Enable();
            }
        }

        public void SetInputOverride(Vector2 move, bool sprint)
        {
            hasInputOverride = true;
            overrideMove = move;
            overrideSprint = sprint;
        }

        public void ClearInputOverride()
        {
            hasInputOverride = false;
            overrideMove = Vector2.zero;
            overrideSprint = false;
        }

        private void BindActions()
        {
            if (inputActions == null)
            {
                moveAction = null;
                sprintAction = null;
                return;
            }

            InputActionMap playerMap = inputActions.FindActionMap("Player", false);
            if (playerMap == null)
            {
                moveAction = null;
                sprintAction = null;
                return;
            }

            moveAction = playerMap.FindAction("Move", false);
            sprintAction = playerMap.FindAction("Sprint", false);
        }

        private static Vector2 ToCardinalDirection(Vector2 vector)
        {
            if (Mathf.Abs(vector.x) >= Mathf.Abs(vector.y))
            {
                return vector.x >= 0f ? Vector2.right : Vector2.left;
            }

            return vector.y >= 0f ? Vector2.up : Vector2.down;
        }
    }
}
