using UnityEngine;
using UnityEngine.InputSystem;

public class PipeController : MonoBehaviour
{
    [Tooltip("How fast the pipe rotates during drag.")]
    [SerializeField] private float rotationSpeed = 0.25f;

    [Tooltip("Assign the reference object here.")]
    [SerializeField] private GameObject highlightMarker;
    [Tooltip("How many pixels before a tap stops being a tap.")]
    [SerializeField] private float tapThreshold = 15f;

    //Needs a default value, so it should just be 0,0,0 for the disabled highlight sphere. This will need to be repurposed into our sensor array at some point.
    private Vector2 startPointerPosition;

    //isDragging is the cheapest way I could think of to let the pipe rotate. Goes true when drag is confirmed and taking place, is false otherwise.
    private bool isDragging = false;

    //Stuff is posted in Update() because it's listening for input
    void Update()
    {
        // Pointer.current handles mouse in editor, only under Simulator
        if (Pointer.current == null) return;

        var press = Pointer.current.press;

        // Equivalent to GetMouseButtonDown(0) with the new input system
        if (press.wasPressedThisFrame)
        {
            startPointerPosition = Pointer.current.position.ReadValue();
            isDragging = false;
        }
        // Equivalent to GetMouseButton(0) as well
        else if (press.isPressed)
        {
            Vector2 currentPosition = Pointer.current.position.ReadValue();

            // Check if the pointer moved past the tap limit
            if (!isDragging && Vector2.Distance(startPointerPosition, currentPosition) > tapThreshold)
            {
                isDragging = true;
            }

            if (isDragging)
            {
                Vector2 delta = Pointer.current.delta.ReadValue();
                RotatePipe(delta);
            }
        }
        // Equivalent to GetMouseButtonUp(0)
        else if (press.wasReleasedThisFrame)
        {
            // If lifted without drag, is tap
            if (!isDragging)
            {
                Vector2 releasePosition = Pointer.current.position.ReadValue();
                HandleTap(releasePosition);
            }
            isDragging = false;
        }
    }

    //This is the actual rotation. Reads delta x and y and rotates pipe based on the camera, which stays totally fixed.
    private void RotatePipe(Vector2 delta)
    {
        float rotX = delta.x * rotationSpeed;
        float rotY = delta.y * rotationSpeed;

        // Rotate relative to the camera
        transform.Rotate(Camera.main.transform.up, -rotX, Space.World);
        transform.Rotate(Camera.main.transform.right, rotY, Space.World);
    }


    //This is the part I don't fully understand. Uses raycasts to confirm where the user tapped. The tap functionality is proof of concept however.
    //In the future, this can be commented out and replaced by a simple 'lightswitch' mechanism, where spheres light up and appear when sensors on the pipe are being activated.
    private void HandleTap(Vector2 screenPosition)
    {
        //I had no idea how the raycast works and consulted a programmer friend. If this needs replacing, tear it out and throw it out. This is temporary anyways.
        //I will pursue better documentation...soon.
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                if (highlightMarker != null)
                {
                    highlightMarker.SetActive(true);
                    highlightMarker.transform.position = hit.point;
                    highlightMarker.transform.SetParent(hit.transform);
                }
            }
        }
    }
}