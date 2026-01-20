using UnityEngine;

namespace Player.Interaction.Gaze
{
    public class CameraGaze : MonoBehaviour
    {
        private Transform gazeTarget;
        public bool activelyGazing = false;
        public Vector3 gazeOffset = Vector3.zero;
    
        [Header("Rotation")]
        public float rotationSpeed = 5f;
        public float resetRotationSpeed = 3f;
        private Vector3 smoothedDirection;
        private bool hasReachedTarget = false;
        private bool isResetting = false;

        [Header("Movement")]
        public float movementSpeed = 5f;
        private Vector3 targetPosition;
        public bool activelyMoving = false;
        private bool hasReachedPosition = false;
        private bool isResetingPosition = false;
    
        [Header("Smoothing")]
        public float smoothTime = 0.2f;
        public float stopThreshold = 0.99995f;
        public float positionStopThreshold = 0.01f;
    
        private Vector3 currentVelocity = Vector3.zero;
        private Vector3 currentPositionVelocity = Vector3.zero;
        private Quaternion defaultLocalRotation;
        private Vector3 defaultLocalPosition;

        private void Start()
        {
            defaultLocalRotation = Quaternion.Euler(0, 0, 0);
            defaultLocalPosition = transform.localPosition;
        }

        public void GazeAtTarget(Transform target)
        {
            gazeTarget = target;
            activelyGazing = true;
            hasReachedTarget = false;
            isResetting = false;
        }

        public void GazeToTargetPosition(Vector3 worldPosition)
        {
            // Convert world position to local position
            Vector3 localTargetPosition = transform.parent != null ? 
                transform.parent.InverseTransformPoint(worldPosition) : 
                worldPosition;
            
            targetPosition = localTargetPosition;
            activelyMoving = true;
            hasReachedPosition = false;
            isResetingPosition = false;
        }

        public void GazeToTargetPosition(Transform target)
        {
            if (target != null)
            {
                GazeToTargetPosition(target.position + gazeOffset);
            }
        }

        public void StopGazing()
        {
            gazeTarget = null;
            activelyGazing = false;
            hasReachedTarget = false;
            isResetting = true;
        }

        public void StopMoving()
        {
            activelyMoving = false;
            hasReachedPosition = false;
            isResetingPosition = true;
        }

        public void StopAll()
        {
            StopGazing();
            StopMoving();
        }

        void LateUpdate()
        {
            HandleRotationReset();
            HandlePositionReset();
            HandleGazing();
            HandleMovement();
        }

        private void HandleRotationReset()
        {
            if (isResetting)
            {
                transform.localRotation = Quaternion.Slerp(
                    transform.localRotation,
                    defaultLocalRotation,
                    resetRotationSpeed * Time.deltaTime
                );

                if (Quaternion.Angle(transform.localRotation, defaultLocalRotation) < 0.1f)
                {
                    transform.localRotation = defaultLocalRotation;
                    isResetting = false;
                }
            }
        }

        private void HandlePositionReset()
        {
            if (isResetingPosition)
            {
                transform.localPosition = Vector3.SmoothDamp(
                    transform.localPosition,
                    defaultLocalPosition,
                    ref currentPositionVelocity,
                    smoothTime
                );

                if (Vector3.Distance(transform.localPosition, defaultLocalPosition) < positionStopThreshold)
                {
                    transform.localPosition = defaultLocalPosition;
                    isResetingPosition = false;
                    currentPositionVelocity = Vector3.zero;
                }
            }
        }

        private void HandleGazing()
        {
            if (isResetting || !activelyGazing || gazeTarget == null)
                return;
        
            Vector3 targetWorldPosition = gazeTarget.position + gazeOffset;
            Vector3 targetLocalPosition = transform.parent != null ? 
                transform.parent.InverseTransformPoint(targetWorldPosition) : 
                targetWorldPosition;
        
            Vector3 myLocalPosition = transform.parent != null ? 
                transform.parent.InverseTransformPoint(transform.position) : 
                transform.position;
            
            Vector3 directionToTarget = targetLocalPosition - myLocalPosition;
        
            if (directionToTarget.sqrMagnitude < 0.0001f)
                return;
            
            directionToTarget.Normalize();

            Vector3 localForward;
            if (hasReachedTarget)
            {
                localForward = transform.localRotation * Vector3.forward;
                float currentAlignment = Vector3.Dot(localForward, directionToTarget);
                if (currentAlignment > stopThreshold)
                    return;

                hasReachedTarget = false;
            }

            smoothedDirection = Vector3.SmoothDamp(
                smoothedDirection, 
                directionToTarget, 
                ref currentVelocity, 
                smoothTime
            );
        
            localForward = transform.localRotation * Vector3.forward;
            if (Vector3.Dot(localForward, smoothedDirection) < stopThreshold)
            {
                Quaternion targetLocalRotation = Quaternion.LookRotation(smoothedDirection);
                transform.localRotation = Quaternion.Slerp(
                    transform.localRotation,
                    targetLocalRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
            else
            {
                hasReachedTarget = true;
            }
        }

        private void HandleMovement()
        {
            if (isResetingPosition || !activelyMoving)
                return;

            if (hasReachedPosition)
            {
                float currentDistance = Vector3.Distance(transform.localPosition, targetPosition);
                if (currentDistance < positionStopThreshold)
                    return;

                hasReachedPosition = false;
            }

            transform.localPosition = Vector3.SmoothDamp(
                transform.localPosition,
                targetPosition,
                ref currentPositionVelocity,
                smoothTime,
                movementSpeed
            );

            float distanceToTarget = Vector3.Distance(transform.localPosition, targetPosition);
            if (distanceToTarget < positionStopThreshold)
            {
                hasReachedPosition = true;
                transform.localPosition = targetPosition;
                currentPositionVelocity = Vector3.zero;
            }
        }
    }
}