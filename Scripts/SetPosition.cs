using UnityEngine;

public class SetPosition : MonoBehaviour
{   
    public Transform target;
    public Vector3 rotationalOffset;
    public float lerpSpeed = 5f;
    
    [Header("Rotation Axis Control")]
    public bool rotateX = true;
    public bool rotateY = true;
    public bool rotateZ = true;
    
    [Header("Invert Rotations")]
    public bool invertX = false;
    public bool invertY = false;
    public bool invertZ = false;

    void LateUpdate()
    {
      //  transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * lerpSpeed);
      transform.position = target.position;
        Quaternion targetRotation = target.rotation * Quaternion.Euler(rotationalOffset);
        Vector3 currentEuler = transform.rotation.eulerAngles;
        Vector3 targetEuler = targetRotation.eulerAngles;
        Vector3 newEuler = new Vector3(
            rotateX ? (invertX ? -targetEuler.x : targetEuler.x) : currentEuler.x,
            rotateY ? (invertY ? -targetEuler.y : targetEuler.y) : currentEuler.y,
            rotateZ ? (invertZ ? -targetEuler.z : targetEuler.z) : currentEuler.z
        );
      //  transform.rotation = Quaternion.Euler(newEuler);
      transform.rotation = target.rotation;
    }
}