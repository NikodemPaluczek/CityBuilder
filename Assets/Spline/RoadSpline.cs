using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.Splines.ExtrusionShapes;

public class RoadSplineBuilder : MonoBehaviour
{
    private SplineContainer _roadSpline;
    private Spline _spline;
    [SerializeField] private Transform finalPosition;

    private BezierKnot _knot;

    private Vector3 _targetLocal;

    private int _lastKnotIndex;
    

    [SerializeField] private ColliderAdjustment[] collidersForAdjustment;
    private void Awake()
    {
        _roadSpline = GetComponent<SplineContainer>();
        
        RoadBuildManager.OnRoadBuilt += AdjustColliders;
    }

    private void Start()
    {
        _spline = _roadSpline.Splines[0];
        _lastKnotIndex = _spline.Count - 1;

        _knot = _spline[0];

        _targetLocal = _roadSpline.transform.InverseTransformPoint(finalPosition.position);
    }
    public void StartDoTween()
    {

        DOTween.To(() => _spline[1].Position, x =>
        {
            _knot.Position = x;
            _spline[1] = _knot;
        }, _targetLocal, 3f).SetEase(Ease.Linear).OnComplete(() =>
        {
            RoadBuildManager.OnRoadBuilt?.Invoke();
        });
    }

    private void AdjustColliders()
    {
        _knot = _spline[0];
        Vector3 firstKnotPosition = _knot.Position;

        _knot = _spline[_lastKnotIndex];
        Vector3 lastKnotPosition = _knot.Position;


        float roadLenght;
        roadLenght = Vector3.Distance(firstKnotPosition, lastKnotPosition);
        
        Vector3 middlePoint = (firstKnotPosition + lastKnotPosition) / 2;


        for (int i = 0; i < collidersForAdjustment.Length; i++)
        {
            collidersForAdjustment[i].AdjustCollider(middlePoint, roadLenght);
        }
    }
}