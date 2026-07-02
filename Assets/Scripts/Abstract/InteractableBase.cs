using UnityEngine;

public abstract class InteractableBase : MonoBehaviour, IInteractable
{
    private Renderer[] _targetRenderers;

    private readonly uint _defaultMask = 1u << 0;
    private readonly uint _outlineMask = 1u << 1;

    protected virtual void Awake()
    {
        _targetRenderers = GetComponentsInChildren<Renderer>();
    }

    public virtual void Highlight(bool state)
    {
        foreach (Renderer renderer in _targetRenderers)
        {
            renderer.renderingLayerMask = state?
                (_defaultMask | _outlineMask):
                 _defaultMask;
        }
    }

    public abstract void Interact();
}