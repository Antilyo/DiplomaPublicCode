using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform mainCamera;

    private void Start()
    {
        if (Camera.main != null)
        {
            mainCamera = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;
        // «мушуЇмо текст обертатис€ так, щоб в≥н завжди був розвернутий до камери
        transform.LookAt(transform.position + mainCamera.rotation * Vector3.forward, mainCamera.rotation * Vector3.up);
    }
}
