using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;

        private void Start()
        {
            Debug.Assert(target != null, "CameraFollow2D requires a target Transform.");
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 current = transform.position;
            Vector3 desired = target.position;
            transform.position = new Vector3(desired.x, desired.y, current.z);
        }

        public void Configure(Transform followTarget)
        {
            target = followTarget;
        }
    }
}
