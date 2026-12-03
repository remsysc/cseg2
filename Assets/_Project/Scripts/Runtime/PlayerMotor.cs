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

        private Rigidbody2D _body;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private bool _hasInputOverride;
        private Vector2 _overrideMove;
        private bool _overrideSprint;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;
        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Dynamic;
            _body.gravityScale = 0f;
            _body.constraints = RigidbodyConstraints2D.FreezeRotation;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            BindActions();
        }

        private void Start()
        {
            Debug.Assert(session != null, "PlayerMotor requires a GameSession reference.");

        }

        private void OnEnable()
        {
            _moveAction?.Enable();
            _sprintAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _sprintAction?.Disable();
            if (_body != null)
            {
                _body.linearVelocity = Vector2.zero;
            }
        }

        private void FixedUpdate()
        {
            Vector2 rawInput = _hasInputOverride
                ? _overrideMove
                : (_moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero);

            Vector2 direction = rawInput.sqrMagnitude > 0.0001f ? rawInput.normalized : Vector2.zero;
            IsMoving = direction.sqrMagnitude > 0f;

            if (IsMoving)
            {
                FacingDirection = ToCardinalDirection(direction);
            }

            bool sprintHeld = _hasInputOverride
                ? _overrideSprint
                : (_sprintAction != null && _sprintAction.IsPressed());

            bool canSprint = session != null && session.State.IsSprintUnlocked;
            IsSprinting = IsMoving && sprintHeld && canSprint;

            float speed = IsSprinting ? SprintSpeed : WalkSpeed;
            _body.linearVelocity = direction * speed;
        }

        public void Configure(GameSession targetSession, InputActionAsset actions)
        {
            session = targetSession;
            inputActions = actions;
            BindActions();
            if (isActiveAndEnabled)
            {
                _moveAction?.Enable();
                _sprintAction?.Enable();
            }
        }


        public void SetInputOverride(Vector2 move, bool sprint)
        {
            _hasInputOverride = true;
            _overrideMove = move;
            _overrideSprint = sprint;
        }

        public void ClearInputOverride()
        {
            _hasInputOverride = false;
            _overrideMove = Vector2.zero;
            _overrideSprint = false;
        }

        private void BindActions()
        {
            if (inputActions == null)
            {
                _moveAction = null;
                _sprintAction = null;
                return;
            }

            InputActionMap playerMap = inputActions.FindActionMap("Player", false);
            if (playerMap == null)
            {
                _moveAction = null;
                _sprintAction = null;
                return;
            }

            _moveAction = playerMap.FindAction("Move", false);
            _sprintAction = playerMap.FindAction("Sprint", false);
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
