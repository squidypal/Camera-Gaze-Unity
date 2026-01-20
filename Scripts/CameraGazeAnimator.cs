using UnityEngine;

namespace Player.Interaction.Gaze
{
    public class CameraGazeAnimator : MonoBehaviour
    {
        public CameraGaze cameraGaze;
        public Transform target;

        public void OnDestroy() { ExitGaze(); } public void OnDisable() { BeginGaze(); }

        void BeginGaze()
        {
            cameraGaze.GazeAtTarget(target);
        }

        void ExitGaze()
        {
            cameraGaze.StopGazing();
        }
    }
}

