using System;
using DG.Tweening;
using UnityEngine;

public class BuildingDuringPlacement : MonoBehaviour
{
    [SerializeField] private LayerMask forbiddenColliders;
    private LayerMask _sideWalkMask;
    private LayerMask _roadMask;

    private Renderer[] _rends;
    private MaterialPropertyBlock _propBlock;
    
    private BoxCollider _boxCollider;

    [SerializeField] private BuildingSiteManager buildingSidePrefab;
    
    private BuildingData _buildingData;

    private float _targetRotation;

    [SerializeField] private BoxCollider entranceCollider;



    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider>();
        _rends = GetComponentsInChildren<Renderer>();
        _propBlock = new MaterialPropertyBlock();
        _sideWalkMask = LayerMask.GetMask("Sidewalk");
        _roadMask = LayerMask.GetMask("Road");
        
        _targetRotation = transform.rotation.eulerAngles.y;
    }

    public void Innit(BuildingData buildingData)
    {
        _buildingData = buildingData;
    }

    private void SetColor(Color color)
    {
        foreach (Renderer rend in _rends)
        {
            rend.GetPropertyBlock(_propBlock);
            _propBlock.SetColor("_BaseColor", color);
            rend.SetPropertyBlock(_propBlock);
        }

    }

    private bool IsConnectedToSidewalk()
    {
        Collider[] hits = Physics.OverlapBox(entranceCollider.bounds.center, entranceCollider.bounds.extents,
            entranceCollider.transform.rotation, _sideWalkMask);
        if (hits.Length > 0)
            return true;
        else
        {
            Debug.Log("Not connected to Sidewalk");
            return false;  
        } 
    }


    private bool CollisionWithForbiddenCheck()
    {
        Collider[] hits = Physics.OverlapBox(
    _boxCollider.bounds.center,
    _boxCollider.bounds.extents,
    transform.rotation, forbiddenColliders);

        foreach (Collider hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;
            Debug.Log("collided with forbidden");
            return false;
        }
        return true;
    }
    public bool CanPlaceBuilding()
    {
        if(IsConnectedToSidewalk() && CollisionWithForbiddenCheck())
        {
            SetColor(Color.green);
            return true;
        }
        else
        {
            SetColor(Color.red);
            return false;
        }
    }

    private void Update()
    {
        transform.position = MousePosition.Instance.MousePositionOnGround();


        CanPlaceBuilding();
        if (Input.GetKeyDown(KeyCode.Space) && CanPlaceBuilding() && (_buildingData != null)) //tutaj do refaktora
        {
            PlaceBuilding();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            _targetRotation += 90f;

            transform.DOKill();
            
            transform.DORotate(
                new Vector3(0, _targetRotation, 0), 0.2f);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            _targetRotation -= 90f;

            transform.DOKill();

            transform.DORotate(
                new Vector3(0, _targetRotation, 0), 0.2f);
        }
    }

    public void PlaceBuilding()
    {
        transform.SetParent(null);
        BuildingSiteManager buildingSite = Instantiate(buildingSidePrefab, transform.position, transform.rotation);
        buildingSite.Innit(_buildingData);
        
        PlacingBuildingsManager.OnBuildingPlaced?.Invoke();
        
        Destroy(gameObject);
    }
}
