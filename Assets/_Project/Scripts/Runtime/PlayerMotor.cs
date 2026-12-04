using UnityEngine;
using UnityEngine.InputSystem;

namespace Clearance.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public const float WalkSpeed = 3f;
        public const float SprintSpeed = 5.5f;
        public const float IsometricYScale = 0.5f;

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private SpriteRenderer visualRenderer;

        private Rigidbody2D _body;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private bool _hasInputOverride;
        private Vector2 _overrideMove;
        private bool _overrideSprint;
        private bool _movementBlocked;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;
        public Vector2 IsometricFacing => new Vector2(FacingDirection.x, FacingDirection.y * IsometricYScale);
        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsMovementBlocked => _movementBlocked;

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
            if (_movementBlocked)
            {
                IsMoving = false;
                IsSprinting = false;
                _body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 rawInput = _hasInputOverride
                ? _overrideMove
                : (_moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero);

            Vector2 direction = rawInput.sqrMagnitude > 0.0001f ? rawInput.normalized : Vector2.zero;
            IsMoving = direction.sqrMagnitude > 0f;

            if (IsMoving)
            {
                FacingDirection = SnapEightWay(direction);
                if (visualRenderer != null && Mathf.Abs(direction.x) > 0.01f)
                {
                    visualRenderer.flipX = direction.x < 0f;
                }
            }

            bool sprintHeld = _hasInputOverride
                ? _overrideSprint
                : (_sprintAction != null && _sprintAction.IsPressed());

            bool canSprint = session != null && session.State.IsSprintUnlocked;
            IsSprinting = IsMoving && sprintHeld && canSprint;

            float speed = IsSprinting ? SprintSpeed : WalkSpeed;
            _body.linearVelocity = new Vector2(direction.x, direction.y * IsometricYScale) * speed;
        }

        public void SetMovementBlocked(bool blocked)
        {
            _movementBlocked = blocked;
            if (blocked)
            {
                IsMoving = false;
                IsSprinting = false;
                if (_body != null)
                {
                    _body.linearVelocity = Vector2.zero;
                }
            }
        }

        public void Configure(GameSession targetSession, InputActionAsset actions, SpriteRenderer visual = null)
        {
            session = targetSession;
            inputActions = actions;
            if (visual != null)
            {
                visualRenderer = visual;
            }

            BindActions();
            if (Application.isPlaying && isActiveAndEnabled)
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

        private static Vector2 SnapEightWay(Vector2 vector)
        {
            float angle = Mathf.Atan2(vector.y, vector.x);
            float octant = Mathf.Round(angle / (Mathf.PI * 0.25f)) * (Mathf.PI * 0.25f);
            return new Vector2(Mathf.Cos(octant), Mathf.Sin(octant)).normalized;
        }
    }
}
