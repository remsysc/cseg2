using System;

namespace Clearance.Core
{
    public sealed class BrownoutFlickerState
    {
        public const float TotalDurationSeconds = 2.6f;

        public bool IsActive { get; private set; }
        public bool HasTriggered { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float ElectricLightMultiplier { get; private set; } = 1f;
        public float AmbientLightMultiplier { get; private set; } = 1f;

        public void Trigger()
        {
            IsActive = true;
            HasTriggered = true;
            ElapsedSeconds = 0f;
            EvaluateMultipliers(0f);
        }

        public void Tick(float deltaSeconds)
        {
            if (!IsActive || deltaSeconds < 0f)
            {
                return;
            }

            ElapsedSeconds += deltaSeconds;
            if (ElapsedSeconds >= TotalDurationSeconds)
            {
                ElapsedSeconds = TotalDurationSeconds;
                IsActive = false;
                ElectricLightMultiplier = 1f;
                AmbientLightMultiplier = 1f;
                return;
            }

            EvaluateMultipliers(ElapsedSeconds);
        }

        public void Reset()
        {
            IsActive = false;
            HasTriggered = false;
            ElapsedSeconds = 0f;
            ElectricLightMultiplier = 1f;
            AmbientLightMultiplier = 1f;
        }

        private void EvaluateMultipliers(float elapsed)
        {
            if (elapsed < 0.12f)
            {
                ElectricLightMultiplier = 0.15f;
                AmbientLightMultiplier = 0.78f;
                return;
            }

            if (elapsed < 0.22f)
            {
                ElectricLightMultiplier = 0.78f;
                AmbientLightMultiplier = 0.94f;
                return;
            }

            if (elapsed < 0.36f)
            {
                ElectricLightMultiplier = 0.08f;
                AmbientLightMultiplier = 0.70f;
                return;
            }

            if (elapsed < 0.48f)
            {
                ElectricLightMultiplier = 0.42f;
                AmbientLightMultiplier = 0.85f;
                return;
            }

            if (elapsed < 1.45f)
            {
                ElectricLightMultiplier = 0.02f;
                AmbientLightMultiplier = 0.48f;
                return;
            }

            if (elapsed < 1.60f)
            {
                ElectricLightMultiplier = 0.65f;
                AmbientLightMultiplier = 0.88f;
                return;
            }

            if (elapsed < 1.72f)
            {
                ElectricLightMultiplier = 0.22f;
                AmbientLightMultiplier = 0.74f;
                return;
            }

            float t = Math.Clamp((elapsed - 1.72f) / (TotalDurationSeconds - 1.72f), 0f, 1f);
            ElectricLightMultiplier = 0.22f + (1f - 0.22f) * t;
            AmbientLightMultiplier = 0.74f + (1f - 0.74f) * t;
        }
    }
}
