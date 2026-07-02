using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class CameraControler : MonoBehaviour
{
    [SerializeField] private GameObject cameraRig;
    [SerializeField] private GameObject cameraGameObject;
    private Vector3 _lastMousePosition;
    [SerializeField] private float dragSpeed = 0.03f;
    [SerializeField] private float scrollSpeed = 10f;
    [SerializeField] private float rotationSpeed = 0.1f;
    private void Update()
    {
        MouseDrag();
        MouseScroll();
        MouseRotation();
    }

    private void MouseDrag()
    {
        if (Input.GetMouseButtonDown(2))
        {
            _lastMousePosition = Input.mousePosition;        }

        if (Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - _lastMousePosition;
            
            Vector3 movement = cameraRig.transform.right * delta.x +cameraRig.transform.forward * delta.y;

            movement.y = 0f;
            cameraRig.transform.position += movement * dragSpeed;
            _lastMousePosition = Input.mousePosition;
        }   
    }

    private void MouseScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        Vector3 cameraForward = cameraGameObject.transform.forward;
        cameraForward *= scroll * scrollSpeed;
        cameraRig.transform.position +=  cameraForward;

    }

    private void MouseRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            _lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - _lastMousePosition;

            float deltaX = delta.x;
            
            cameraRig.transform.Rotate(cameraRig.transform.up, deltaX* rotationSpeed);
            _lastMousePosition = Input.mousePosition;

        }
    }
}
