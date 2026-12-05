using Clearance.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Clearance.Runtime
{
    public sealed class HouseBrownoutController : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Light2D[] electricLights = new Light2D[0];
        [SerializeField] private Light2D[] ambientLights = new Light2D[0];

        private readonly BrownoutFlickerState flicker = new BrownoutFlickerState();
        private float[] electricBaseIntensities = new float[0];
        private float[] ambientBaseIntensities = new float[0];
        private RunState subscribedState;

        public BrownoutFlickerState Flicker => flicker;
        public bool IsBrownoutActive => flicker.IsActive;
        public float CurrentElectricMultiplier => flicker.ElectricLightMultiplier;
        public float CurrentAmbientMultiplier => flicker.AmbientLightMultiplier;

        public void Configure(GameSession targetSession, Light2D[] targetElectricLights, Light2D[] targetAmbientLights)
        {
            Unsubscribe();
            session = targetSession;
            electricLights = targetElectricLights ?? new Light2D[0];
            ambientLights = targetAmbientLights ?? new Light2D[0];
            CaptureBaseIntensities();
            Subscribe();
        }

        private void Awake()
        {
            CaptureBaseIntensities();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void Start()
        {
            if (electricBaseIntensities.Length != electricLights.Length || ambientBaseIntensities.Length != ambientLights.Length)
            {
                CaptureBaseIntensities();
            }

            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            RestoreBaseIntensities();
        }

        private void Update()
        {
            if (!flicker.IsActive)
            {
                return;
            }

            flicker.Tick(Time.deltaTime);
            ApplyLightMultipliers();
        }

        public void TriggerBrownout()
        {
            flicker.Trigger();
            ApplyLightMultipliers();
        }

        private void CaptureBaseIntensities()
        {
            electricBaseIntensities = new float[electricLights.Length];
            for (int i = 0; i < electricLights.Length; i++)
            {
                electricBaseIntensities[i] = electricLights[i] != null ? electricLights[i].intensity : 0f;
            }

            ambientBaseIntensities = new float[ambientLights.Length];
            for (int i = 0; i < ambientLights.Length; i++)
            {
                ambientBaseIntensities[i] = ambientLights[i] != null ? ambientLights[i].intensity : 0f;
            }
        }

        private void Subscribe()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            if (ReferenceEquals(subscribedState, session.State))
            {
                return;
            }

            Unsubscribe();
            subscribedState = session.State;
            subscribedState.BriefBrownoutTriggered += TriggerBrownout;
        }

        private void Unsubscribe()
        {
            if (subscribedState == null)
            {
                return;
            }

            subscribedState.BriefBrownoutTriggered -= TriggerBrownout;
            subscribedState = null;
        }

        private void ApplyLightMultipliers()
        {
            for (int i = 0; i < electricLights.Length; i++)
            {
                if (electricLights[i] != null && i < electricBaseIntensities.Length)
                {
                    electricLights[i].intensity = electricBaseIntensities[i] * flicker.ElectricLightMultiplier;
                }
            }

            for (int i = 0; i < ambientLights.Length; i++)
            {
                if (ambientLights[i] != null && i < ambientBaseIntensities.Length)
                {
                    ambientLights[i].intensity = ambientBaseIntensities[i] * flicker.AmbientLightMultiplier;
                }
            }
        }

        private void RestoreBaseIntensities()
        {
            flicker.Reset();
            ApplyLightMultipliers();
        }
    }
}
