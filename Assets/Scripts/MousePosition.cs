
using UnityEngine;


public class MousePosition : MonoBehaviour
{
    public static MousePosition Instance;
    
    [SerializeField] private Camera mainCamera;
    
    [SerializeField] private LayerMask groundLayer;
    
    private readonly Vector3 _groundOffset = new Vector3(0,0.01f,0);
    private Vector3 _lastValidMousePosition;
    

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);
    }
    public Vector3 MousePositionOnGround()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask:  groundLayer))
        {
            _lastValidMousePosition = (hit.point + _groundOffset);
            _lastValidMousePosition.y = 0; //makes sure that it stays perferctly on the ground
        }
        return _lastValidMousePosition;
    }

    public Vector3 GeneralMousePosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
        {
            _lastValidMousePosition = hit.point;
        }

        return _lastValidMousePosition;
    }

    
}
