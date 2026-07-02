using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class CarsManager : MonoBehaviour
{
    [SerializeField] private Car[] carPrefabs;

    [SerializeField] private CarRoute[] routes;

    [SerializeField] private float minTimeBetweenCarSpawns = 1f;
    [SerializeField] private float maxTimeBetweenCarSpawns = 5f;

    private Coroutine _spawnCoroutine;

    private void OnEnable()
    {
        RoadBuildManager.OnRoadBuilt += StartSpawningCars;
    }

    private void OnDisable()
    {
        RoadBuildManager.OnRoadBuilt -= StartSpawningCars;
    }

    public void StartSpawningCars()
    {
        if (_spawnCoroutine != null) return;

        _spawnCoroutine = StartCoroutine(ConstantlySpawnCars());
    }

    public void StopSpawningCars()
    {
        if (_spawnCoroutine == null) return;

        StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = null;
    }

    private IEnumerator ConstantlySpawnCars()
    {
        while (true)
        {
            SpawnCar();

            float delay = Random.Range(minTimeBetweenCarSpawns, maxTimeBetweenCarSpawns);
            yield return new WaitForSeconds(delay);
        }
    }

    private void SpawnCar()
    {
        CarRoute route = GetRandomRoute();
        Car carPrefab = GetRandomCarPrefab();

        if (route == null) return;
        if (carPrefab == null) return;

        Transform startPoint = route.StartPoint;

        Car car = Instantiate(carPrefab, startPoint.position, startPoint.rotation);
        car.Init(route);
    }

    private CarRoute GetRandomRoute()
    {
        if (routes == null || routes.Length == 0) return null;

        for (int i = 0; i < 30; i++)
        {
            CarRoute route = routes[Random.Range(0, routes.Length)];

            if (route != null && route.IsValid)
                return route;
        }

        return null;
    }

    private Car GetRandomCarPrefab()
    {
        if (carPrefabs == null || carPrefabs.Length == 0) return null;

        for (int i = 0; i < 30; i++)
        {
            Car carPrefab = carPrefabs[Random.Range(0, carPrefabs.Length)];

            if (carPrefab != null)
                return carPrefab;
        }

        return null;
    }
}