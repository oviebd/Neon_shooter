using UnityEngine;

namespace NeonSurvivor
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private string targetTag = "Player";

        [Header("Follow")]
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

        private void Awake()
        {
            if (target == null && !string.IsNullOrEmpty(targetTag))
            {
                GameObject taggedObject = GameObject.FindGameObjectWithTag(targetTag);
                if (taggedObject != null)
                {
                    target = taggedObject.transform;
                }
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;

            if (ScreenShake.Instance != null)
            {
                desiredPosition += ScreenShake.Instance.Offset;
            }

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                followSpeed * Time.deltaTime);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
