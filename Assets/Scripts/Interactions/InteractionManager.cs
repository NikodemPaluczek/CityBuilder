using System;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    private IInteractable _currentInteractable;
    private IInteractable _newInteractable;

    private void Update()
    {
        ManageHighlight();
        ManageInteraction();
    }

    public void ManageHighlight()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            _newInteractable = hit.collider.GetComponent<IInteractable>();

            if (_newInteractable != _currentInteractable || _newInteractable == null)
            {
                _currentInteractable?.Highlight(false);
                _currentInteractable = _newInteractable;
                _currentInteractable?.Highlight(true);
            }
        }
    }

    public void ManageInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            _currentInteractable?.Interact();
        }
    }
}
