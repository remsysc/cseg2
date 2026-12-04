using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Clearance.Runtime
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private float sensorOffset = 0.65f;

        private readonly List<Collider2D> overlappingColliders = new List<Collider2D>(8);
        private CircleCollider2D sensorCollider;
        private InputAction interactAction;
        private Action<string> feedbackSink;

        public IInteractable CurrentTarget { get; private set; }
        public string LastFeedback { get; private set; }

        public event Action<IInteractable> TargetChanged;
        public event Action<string> FeedbackReported;

        private void Awake()
        {
            sensorCollider = GetComponent<CircleCollider2D>();
            sensorCollider.isTrigger = true;
            feedbackSink = ReportFeedback;
            BindAction();
        }

        private void Start()
        {
            Debug.Assert(session != null, "PlayerInteractor requires a GameSession reference.");
            Debug.Assert(motor != null, "PlayerInteractor requires a PlayerMotor reference.");
        }

        private void OnEnable()
        {
            if (interactAction != null)
            {
                interactAction.performed += OnInteractPerformed;
                interactAction.Enable();
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }
        }

        private void OnDestroy()
        {
            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }
        }

        private void FixedUpdate()
        {
            if (motor != null)
            {
                transform.localPosition = (Vector3)(motor.IsometricFacing * sensorOffset);
            }

            RefreshTarget();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IInteractable>(out _) && !overlappingColliders.Contains(other))
            {
                overlappingColliders.Add(other);
                RefreshTarget();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (overlappingColliders.Remove(other))
            {
                RefreshTarget();
            }
        }

        public void Configure(GameSession targetSession, PlayerMotor targetMotor, InputActionAsset actions)
        {
            session = targetSession;
            motor = targetMotor;
            inputActions = actions;

            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }

            BindAction();

            if (Application.isPlaying && isActiveAndEnabled && interactAction != null)
            {
                interactAction.performed += OnInteractPerformed;
                interactAction.Enable();
            }
        }

        public bool TryInteract()
        {
            RefreshTarget();
            if (CurrentTarget == null || session == null)
            {
                return false;
            }

            var context = new InteractionContext(session, motor, feedbackSink);
            if (!CurrentTarget.CanInteract(context))
            {
                return false;
            }

            CurrentTarget.Interact(context);
            RefreshTarget();
            return true;
        }

        private void BindAction()
        {
            if (inputActions == null)
            {
                interactAction = null;
                return;
            }

            InputActionMap playerMap = inputActions.FindActionMap("Player", false);
            interactAction = playerMap != null ? playerMap.FindAction("Interact", false) : null;
        }

        private void OnInteractPerformed(InputAction.CallbackContext _)
        {
            TryInteract();
        }

        private void RefreshTarget()
        {
            IInteractable bestTarget = null;
            float bestDistanceSqr = float.MaxValue;
            Vector3 origin = transform.position;
            var context = new InteractionContext(session, motor, feedbackSink);

            for (int i = overlappingColliders.Count - 1; i >= 0; i--)
            {
                Collider2D candidate = overlappingColliders[i];
                if (candidate == null || !candidate.enabled || !candidate.gameObject.activeInHierarchy)
                {
                    overlappingColliders.RemoveAt(i);
                    continue;
                }

                if (!candidate.TryGetComponent(out IInteractable interactable) || !interactable.CanInteract(context))
                {
                    continue;
                }

                float distanceSqr = (candidate.bounds.ClosestPoint(origin) - origin).sqrMagnitude;
                if (distanceSqr < bestDistanceSqr)
                {
                    bestDistanceSqr = distanceSqr;
                    bestTarget = interactable;
                }
            }

            if (!ReferenceEquals(CurrentTarget, bestTarget))
            {
                CurrentTarget = bestTarget;
                TargetChanged?.Invoke(CurrentTarget);
            }
        }

        private void ReportFeedback(string message)
        {
            LastFeedback = message;
            FeedbackReported?.Invoke(message);
        }
    }
}
