
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Transform cameraTransform;
    [Range(0f, 1f)]
    public float parallaxMultiplier = 0.2f;

    private Vector3 previousCameraPosition;

    void Start()
    {
        if (cameraTransform != null)
        {
            previousCameraPosition = cameraTransform.position;
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 cameraMovement =
            cameraTransform.position - previousCameraPosition;

        transform.position += new Vector3(
            cameraMovement.x * parallaxMultiplier,
            cameraMovement.y * parallaxMultiplier,
            0f
        );

        previousCameraPosition = cameraTransform.position;
    }
}
